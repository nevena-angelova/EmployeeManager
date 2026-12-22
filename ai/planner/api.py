"""
Web API for the AI Resource Planner, called by the EmployeeManager .NET API (which handles sign-in and roles).
Run from the repository root: .venv/bin/uvicorn planner.api:app --app-dir ai --port 8000
"""

from typing import Literal

from fastapi import FastAPI, HTTPException
from langgraph.types import Command
from pydantic import BaseModel

from planner.agents import graph

app = FastAPI(title="AI Resource Planner")


class MessageRequest(BaseModel):
    message: str


class ReviewRequest(BaseModel):
    action: Literal["approve", "revise", "reject"]
    feedback: str = ""


def config(thread_id: str) -> dict:
    return { "configurable": { "thread_id": thread_id } }


def thread_view(thread_id: str) -> dict:
    """The conversation, and the proposed plan while the graph waits for the manager's review."""
    state = graph.get_state(config(thread_id))
    messages = [
        { "role": "user" if m.type == "human" else "assistant", "content": m.content }
        for m in state.values.get("messages", [])
    ]
    return { "messages": messages, "pendingPlan": state.values["plan"] if state.next else None }


# Plain def, not async: FastAPI runs them in a thread pool, so a long planning run doesn't block other requests.

@app.get("/threads/{thread_id}")
def get_thread(thread_id: str):
    return thread_view(thread_id)


@app.post("/threads/{thread_id}/messages")
def send_message(thread_id: str, request: MessageRequest):
    if graph.get_state(config(thread_id)).next:
        raise HTTPException(409, "A plan is waiting for your review.")
    graph.invoke({ "request": request.message }, config(thread_id))
    return thread_view(thread_id)


@app.post("/threads/{thread_id}/review")
def review_plan(thread_id: str, request: ReviewRequest):
    if not graph.get_state(config(thread_id)).next:
        raise HTTPException(409, "No plan is waiting for review.")
    graph.invoke(Command(resume={ "action": request.action, "feedback": request.feedback }), config(thread_id))
    return thread_view(thread_id)
