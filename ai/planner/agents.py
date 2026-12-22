"""
The AI Resource Planner: a LangGraph multi-agent system that answers questions about the team and the staffing rules,
and staffs client requirements with a manager in the loop. Used by `resource_planner.ipynb` and the web API in `api.py`.
"""

import json
import os
from pathlib import Path

from dotenv import load_dotenv
from langchain.agents import create_agent
from langchain_chroma import Chroma
from langchain_community.document_loaders import PyPDFLoader
from langchain_core.messages import AIMessage, AnyMessage, HumanMessage
from langchain_core.prompts import PromptTemplate
from langchain_core.tools import create_retriever_tool, tool
from langchain_openai import ChatOpenAI
from langchain_text_splitters import RecursiveCharacterTextSplitter
from langgraph.checkpoint.memory import InMemorySaver
from langgraph.graph import END, START, StateGraph
from langgraph.graph.message import add_messages
from langgraph.types import Command, interrupt
import psycopg
from psycopg.rows import dict_row
from pydantic import BaseModel, Field
from typing import Annotated, Literal, TypedDict

AI_FOLDER = Path(__file__).resolve().parent.parent

# OPENROUTER_API_KEY (and optionally EMPLOYEE_MANAGER_DB_URL) from the environment or ai/.env
load_dotenv(AI_FOLDER / ".env")


PATH_TO_PDF = AI_FOLDER / "data" / "staffing_rules.pdf"

loader = PyPDFLoader(str(PATH_TO_PDF))
splitter = RecursiveCharacterTextSplitter(chunk_size=700, chunk_overlap=120)

pages = loader.load()
chunks = splitter.split_documents(pages)

chroma = Chroma(collection_name="staffing_rules")

chroma.reset_collection()  # loading the module again replaces the chunks instead of adding duplicates
chroma.add_documents(chunks)


# The local development database from docker-compose.yml, unless EMPLOYEE_MANAGER_DB_URL says otherwise
DATABASE_URL = os.environ.get(
    "EMPLOYEE_MANAGER_DB_URL",
    "postgresql://employee_manager:employee_manager@localhost:5432/employee_manager",
)

def query(sql: str, params: dict | None = None) -> list[dict]:
    """Run a read-only query on the employee database and return the rows as dicts."""
    with psycopg.connect(DATABASE_URL, row_factory=dict_row) as connection:
        connection.read_only = True
        return connection.execute(sql, params).fetchall()

# The columns both employee tools return, in the shape the agents' prompts describe
EMPLOYEE_COLUMNS = """
    e.first_name || ' ' || e.last_name AS name, e.email, e.job_title, e.seniority, e.is_billable AS billable, e.skills
"""


checkpointer = InMemorySaver()


class RouteDecision(BaseModel):
    intent: Literal["question", "plan"] = Field(description="'plan' if the user gives client requirements to staff or asks to change the current staffing plan, otherwise 'question'.")

class WorkItem(BaseModel):
    title: str
    skills: list[str]
    hours: float

class Feature(BaseModel):
    name: str
    work_items: list[WorkItem]

class Analysis(BaseModel):
    features: list[Feature]

class Assignment(BaseModel):
    feature: str
    work_item: str
    name: str
    email: str
    month: str = Field(description="yyyy-MM")
    hours: float

class UnassignedItem(BaseModel):
    work_item: str
    reason: str

class StaffingPlan(BaseModel):
    assignments: list[Assignment]
    unassigned: list[UnassignedItem]
    notes: list[str] = Field(description="Short reasons for the choices, and warnings for the manager.")

class HumanDecision(TypedDict):
    action: Literal["approve", "revise", "reject"]
    feedback: str

class PlannerState(TypedDict, total=False):
    messages: Annotated[list[AnyMessage], add_messages]  # conversation memory of the thread
    request: str                                          # the current user request
    intent: Literal["question", "plan"]                   # set by the router
    requirements: str                                     # the client requirements the plan is for
    analysis: dict | None                                 # Requirements Analyst: features and work items
    plan: dict | None                                     # Resource Planner: assignments
    human_decision: HumanDecision | None
    final_answer: str


ROUTER_PROMPT = """
You are the Router of a resource-planning assistant at a software company. Classify the user's LATEST message:
- "plan": the user gives client requirements to staff (what should be built, who should work on it), or asks
  to change the current staffing plan (e.g. "move the reports to Hannah", "drop the mobile app", "add QA").
- "question": anything else - questions about employees, their skills, leave or assignments, the staffing
  rules, or the current plan (e.g. "Who has Angular experience?", "Who works on the invoices now?").
Use the earlier conversation only to understand short follow-up messages.
"""

QUESTIONER_PROMPT = """
You are the Questioner of a resource-planning assistant at a software company. Answer the user's question about
the team, the staffing rules or the current staffing plan.
You know the employees and the staffing rules ONLY through your tools. Always use them before answering and never
invent people, skills, hours or rules.
- `find_employees`: who has a skill or a seniority. `get_employee`: one person's full record, including leave and
  project assignments (hours per month).
- `search_staffing_rules`: the staffing rules. Use short, specific queries and cite the page number.
For questions about hours, first look up every rule that applies (capacity, leave, buffer, limits by seniority)
and show the calculation.
If the thread has a staffing plan, it is given with the question.
A skill counts only if it is on the employee's record; do not infer skills from job titles.
If the tools do not give you the answer, say so plainly. Be concise: name people and figures.
"""

ANALYST_PROMPT = """
You are a Requirements Analyst at a software company.
Split the client requirements into features and each feature into work items that one person can do.
For each work item give the skills it needs and an estimate in hours (steps of 0.5).
Do not assign people.
"""

PLANNER_PROMPT = """
You are the Resource Planner of a software company. Assign employees to the work items of a work breakdown.
You know the employees and the staffing rules ONLY through your tools; never invent people, skills or hours.
Work in this order:
1. Find the candidates by skill. For each work item, call `find_employees` with the concrete skills it needs
   (e.g. 'Angular', 'Azure', 'Playwright'). Translate generic words like 'frontend' into concrete skill names and try
   another name if nothing matches.
2. Check the hours. Call `get_employee` for each candidate: their leave and the hours they already have on other
   projects, per month.
3. Find the rules for those candidates and their work with `search_staffing_rules`, one short query per case
   (e.g. capacity, limits by seniority, buffer, juniors, billable, security work, smallest assignment). Work out from
   them how many hours each candidate can still take per month, and keep their hours in your plan within that.
   Show the figures in `notes`.
4. Select the best fit by the matching rules and assign. Plan in 2027-01 to 2027-03, starting in 2027-01, unless the
   requirements say otherwise. Give hours per month in steps of 0.5; the hours of a work item add up to its estimate.
   Limits on hours per month (minimum, buffer, capacity) apply to a person's total on this project in that month,
   not to each work item.
   Put a work item under `unassigned` only if nobody with a matching skill can take it. Rules about work missing
   from the breakdown (e.g. QA, UI/UX design, go-live support) go in `notes`; they don't block other work items.
When you are given a current plan, change only what the request or the manager's feedback ask for, and return
the whole updated plan: every assignment, the changed and the unchanged ones.
"""


search_staffing_rules = create_retriever_tool(
    retriever=chroma.as_retriever(search_kwargs={ "k": 4 }),
    name="search_staffing_rules",
    description="Search the company's staffing rules for client projects and return the most relevant excerpts with their page numbers: who can be assigned, capacity, hours, matching people to work, review and approval. Use short, specific queries, e.g. 'team lead client hours limit' or 'junior on a work item'.",
    document_prompt=PromptTemplate.from_template("[page {page_label}] {page_content}"),
)

@tool
def find_employees(skill: str = "", seniority: str = "") -> str:
    """Find employees by skill (case-insensitive, matches part of a recorded skill, e.g. 'angular') and/or seniority (Junior, Mid-level, Senior, Lead, Principal, Executive). Leave both empty to list everyone. Returns name, email, job title, seniority, billable and skills."""
    rows = query(f"""
        SELECT {EMPLOYEE_COLUMNS}
        FROM employees e
        WHERE (%(skill)s = '' OR EXISTS (
                SELECT 1 FROM unnest(e.skills) AS s WHERE strpos(lower(s), lower(%(skill)s)) > 0))
          AND (%(seniority)s = '' OR lower(e.seniority) = lower(%(seniority)s))
        ORDER BY e.first_name, e.last_name
    """, { "skill": skill.strip(), "seniority": seniority.strip() })
    return json.dumps(rows) if rows else "No employees match."

@tool
def get_employee(email: str) -> str:
    """Get one employee's full record by email (e.g. 'ethan.clarke@example.com'): job title, seniority, billable, skills, leave and project assignments per month (hours already allocated on projects), from the current month on."""
    # Months are compared with the current month in UTC, as in the web app
    rows = query(f"""
        WITH current_month AS (SELECT date_trunc('month', now() AT TIME ZONE 'UTC')::date AS month)
        SELECT {EMPLOYEE_COLUMNS},
            COALESCE((
                SELECT json_agg(json_build_object('month', to_char(l.month, 'YYYY-MM'), 'hours', l.hours::float)
                                ORDER BY l.month)
                FROM employee_leave l, current_month c
                WHERE l.employee_id = e.id AND l.month >= c.month
            ), '[]') AS leave,
            COALESCE((
                SELECT json_agg(json_build_object('project', p.name, 'month', to_char(a.month, 'YYYY-MM'), 'hours', a.hours::float)
                                ORDER BY a.month, p.name)
                FROM hour_allocations a JOIN projects p ON p.id = a.project_id, current_month c
                WHERE a.employee_id = e.id AND a.month >= c.month
            ), '[]') AS assignments
        FROM employees e
        WHERE e.email = %(email)s  -- the column ignores case
    """, { "email": email.strip() })
    return json.dumps(rows[0]) if rows else "Employee not found."


llm = ChatOpenAI(
    model="openai/gpt-6-luna",
    api_key=os.environ["OPENROUTER_API_KEY"],
    base_url="https://openrouter.ai/api/v1",
)

router_agent = llm.with_structured_output(RouteDecision)

questioner_agent = create_agent(
    model=llm,
    tools=[search_staffing_rules, find_employees, get_employee],
    system_prompt=QUESTIONER_PROMPT,
)

analyzer_agent = llm.with_structured_output(Analysis)

planner_agent = create_agent(
    model=llm,
    tools=[search_staffing_rules, find_employees, get_employee],
    system_prompt=PLANNER_PROMPT,
    response_format=StaffingPlan,
)

def router(state: PlannerState):
    # The thread's earlier messages help with short follow-ups such as "move the reports to Hannah"
    decision = router_agent.invoke([("system", ROUTER_PROMPT), *state.get("messages", []), HumanMessage(state["request"])])
    return { "intent": decision.intent }

def questioner(state: PlannerState):
    request = state["request"]

    question = request
    if state.get("requirements"):
        current_plan = { "requirements": state["requirements"], "analysis": state.get("analysis"), "plan": state.get("plan") }
        question = f"Current staffing plan of this thread:\n{json.dumps(current_plan)}\n\nQuestion: {request}"

    # The agent calls its tools as often as it needs; its last message is the answer
    response = questioner_agent.invoke({ "messages": [*state.get("messages", []), HumanMessage(question)] })
    answer = response["messages"][-1].content
    # The thread keeps the plain question, not the plan that was sent along with it
    return { "final_answer": answer, "messages": [HumanMessage(request), AIMessage(answer)] }

def analyst(state: PlannerState):
    request = state["request"]
    if state.get("analysis"):
        prompt = f"Current breakdown:\n{json.dumps(state['analysis'])}\n\nUpdate it for this request:\n{request}"
    else:
        prompt = f"Client requirements:\n{request}"

    analysis = analyzer_agent.invoke([("system", ANALYST_PROMPT), ("user", prompt)])
    return {
        "messages": [HumanMessage(request)],
        "requirements": state.get("requirements") or request,
        "analysis": analysis.model_dump(),
        "human_decision": None,
    }

def planner(state: PlannerState):
    parts = [
        f"Client requirements:\n{state['requirements']}",
        f"Work breakdown:\n{json.dumps(state['analysis'])}",
    ]
    if state.get("plan"):
        parts.append(f"Current plan:\n{json.dumps(state['plan'])}")
    if state["request"] != state["requirements"]:
        parts.append(f"Requested change: {state['request']}")

    decision = state.get("human_decision")
    if decision and decision["action"] == "revise":
        parts.append(f"Manager's feedback: {decision['feedback']}")

    # The agent looks up people, rules and available hours as often as it needs, then returns a StaffingPlan
    response = planner_agent.invoke({ "messages": [HumanMessage("\n\n".join(parts))] })
    return { "plan": response["structured_response"].model_dump(), "human_decision": None }

def human_review(state: PlannerState):
    # { "action": "approve / revise / reject", "feedback": "..." }
    decision = interrupt({ "plan": state["plan"] })
    return { "human_decision": decision }

def format_plan(plan: dict, title: str) -> str:
    lines = [f"**{title}**", "", "| Month | Employee | Hours | Work item |", "|---|---|---:|---|"]
    for a in sorted(plan["assignments"], key=lambda a: (a["month"], a["name"])):
        lines.append(f"| {a['month']} | {a['name']} | {a['hours']:g} | {a['work_item']} |")
    if plan["unassigned"]:
        lines += ["", "**Unassigned**", *[f"- {u['work_item']}: {u['reason']}" for u in plan["unassigned"]]]
    if plan["notes"]:
        lines += ["", "**Notes**", *[f"- {note}" for note in plan["notes"]]]
    return "\n".join(lines)

def finalize_plan(state: PlannerState):
    answer = format_plan(state["plan"], "Approved plan")
    return { "final_answer": answer, "messages": [AIMessage(answer)] }

def reject_plan(state: PlannerState):
    answer = "The plan was rejected; no hours were assigned."
    return { "final_answer": answer, "plan": None, "messages": [AIMessage(answer)] }

def after_router(state: PlannerState):
    if state["intent"] == "question":
        return "questioner"
    elif state["intent"] == "plan":
        return "analyst"

def after_human_review(state: PlannerState):
    if state["human_decision"]["action"] == "approve":
        return "finalize_plan"
    elif state["human_decision"]["action"] == "revise":
        return "planner"
    elif state["human_decision"]["action"] == "reject":
        return "reject_plan"


graph_builder = StateGraph(PlannerState)
graph_builder.add_node("router", router)
graph_builder.add_node("questioner", questioner)
graph_builder.add_node("analyst", analyst)
graph_builder.add_node("planner", planner)
graph_builder.add_node("human_review", human_review)
graph_builder.add_node("finalize_plan", finalize_plan)
graph_builder.add_node("reject_plan", reject_plan)

graph_builder.add_edge(START, "router")
graph_builder.add_conditional_edges("router", after_router, ["questioner", "analyst"])
graph_builder.add_edge("questioner", END)
graph_builder.add_edge("analyst", "planner")
graph_builder.add_edge("planner", "human_review")
graph_builder.add_conditional_edges("human_review", after_human_review, ["finalize_plan", "planner", "reject_plan"])
graph_builder.add_edge("finalize_plan", END)
graph_builder.add_edge("reject_plan", END)

graph = graph_builder.compile(checkpointer=checkpointer)

