# EmployeeManager

A full-stack web app for running a small company's people and workload. Employees see where they sit in
the organisation and log their daily hours. Managers run projects, plan their team's monthly hours against
capacity and compare planned with logged time. Admins manage employees and their accounts.

Alongside the app, an **AI Resource Planner** turns a client's requirements into a staffing plan: who works
on what, and for how many hours per month. Several AI agents build the plan from the company's staffing
rules and the employees' skills, and a manager approves it.

**Back end:** ASP.NET Core Web API (.NET 10), EF Core 10 and PostgreSQL 18, built with Clean Architecture.
**Front end:** Angular 22 (standalone, zoneless, signals).
**AI:** a multi-agent system in LangGraph and LangChain, with RAG over a PDF and a human-in-the-loop review.
**Quality:** unit, integration and front-end tests run in GitHub Actions CI.

## Features

**Everyone**
- **Org chart:** the company hierarchy drawn top-down as a "transit map". Each team has its own line
  colour, and every card can collapse or expand its team.
- **Daily hours:** log the hours spent on each project per day, with a Monday–Sunday week strip.
  Weekdays with nothing logged are flagged.
- **My hours:** the hours your managers planned for you this month, next to what you actually logged.

**Managers**
- **Projects:** create projects, choose members from your direct reports, and edit or delete them.
- **Team hours:** a month grid of direct reports × projects for planning hours. Rails show each
  person's planned and logged hours against capacity (8 h × weekdays), including hours on other
  managers' projects. Past months are read-only.
- **Statistics:** a year of planned vs. logged hours against team capacity, as a bar chart and broken down
  by month, project and team member.
- **AI planner:** chat with the AI Resource Planner: ask about the team and the staffing rules, or paste
  client requirements and approve, revise or reject the staffing plan it proposes.

**Admins**
- **Employee management:** add, edit and delete employees together with their sign-in accounts and roles,
  and view each employee's profile with their manager and direct reports. Each employee also has a
  seniority, a billable flag, skills and planned leave per month, which the AI Resource Planner staffs by.

**AI Resource Planner** (Python service behind the AI planner page, and a Jupyter notebook; [details below](#ai-resource-planner))
- **Staffing plans from client requirements:** the requirements are split into work items with hour
  estimates, then matched to employees by skill, free hours and the company's staffing rules.
- **Questions about the team and the rules,** answered from the app's PostgreSQL database and the
  staffing-rules PDF.
- **Manager in the loop:** every plan waits for approval. The manager can approve it, ask for changes or
  reject it.

## Screenshots

**Org chart:** each team has its own line colour.

![Org chart](docs/screenshots/org-chart.png)

| Team hours (Manager) | Statistics (Manager) |
|----------------------|----------------------|
| ![Team hours grid with planned and logged hours against capacity](docs/screenshots/team-hours.png) | ![Yearly planned vs. logged hours chart](docs/screenshots/statistics.png) |
| **Daily hours (Employee)** | **Employees (Admin)** |
| ![Daily hours with the week strip](docs/screenshots/daily-hours.png) | ![Employees table](docs/screenshots/employees.png) |
| **AI planner (Manager)** | **Staffing plan review (Manager)** |
| ![AI planner answering a question about the team](docs/screenshots/planner-question.png) | ![Proposed staffing plan waiting for approval](docs/screenshots/planner-plan.png) |

## Tech stack

| Layer     | Technology                                                                 |
|-----------|----------------------------------------------------------------------------|
| Back end  | ASP.NET Core Web API (.NET 10), ASP.NET Core Identity, JWT bearer auth     |
| ORM       | Entity Framework Core 10 (Npgsql), code-first migrations                   |
| Database  | PostgreSQL 18                                                              |
| Front end | Angular 22: standalone components, zoneless, signals, `rxResource`, reactive forms |
| Testing   | xUnit (unit and integration tests against real PostgreSQL), Vitest (Angular)   |
| CI        | GitHub Actions (build and tests for both apps, Postgres service container) |
| AI        | LangGraph, LangChain, Chroma (vector store), PyPDF; LLM through OpenRouter; Jupyter |

## Architecture and design highlights

```
EmployeeManager/
├── backend/
│   ├── src/
│   │   ├── EmployeeManager.Domain/          # Entities only, no dependencies
│   │   ├── EmployeeManager.Application/     # Use cases by feature, DTOs, pure rule classes
│   │   ├── EmployeeManager.Infrastructure/  # EF Core DbContext, Identity, migrations, seeding
│   │   └── EmployeeManager.Api/             # Thin controllers, auth, configuration
│   └── tests/
│       ├── EmployeeManager.UnitTests/         # Business rules, no database
│       └── EmployeeManager.IntegrationTests/  # Services against a throwaway PostgreSQL database
├── frontend/employee-manager-client/        # Angular app: core/, shared/, features/
└── ai/
    ├── planner/
    │   ├── agents.py                        # AI Resource Planner (LangGraph multi-agent system)
    │   └── api.py                           # FastAPI service used by the web app's AI planner page
    ├── resource_planner.ipynb               # Explains the planner and runs the test scenarios
    ├── requirements.txt
    └── data/
        └── staffing_rules.pdf               # The company's staffing rules, searched with RAG
```

- **Clean Architecture:** dependencies point inward (`Api → Application, Infrastructure → Application → Domain`).
  The application layer depends on an `IApplicationDbContext` interface, not on EF Core's concrete context.
- **Business rules as pure functions:** manager assignment, project membership, hour allocation, time entry
  and statistics rules live in static classes. They are unit-tested without a database.
- **Role-based security:** JWT sign-in on top of ASP.NET Core Identity, with three roles (Employee,
  Manager, Admin). Every endpoint requires authentication by default, role policies guard the rest, and
  repeated failed logins lock the account.
- **Data integrity:** unique constraints, check constraints and restricted deletes in PostgreSQL, plus
  guards against manager cycles (A → B → A) wherever the hierarchy is walked. Saves that lose a race
  with a concurrent request return `409 Conflict` instead of corrupting data.
- **Consistent API errors:** validation failures come back as `ValidationProblemDetails`, keyed by
  camelCase field so the Angular forms show them under the right input.
- **Testable time:** "current month" and "today" come from an injected `TimeProvider`, so tests can fix the
  date.
- **Modern Angular:** lazy-loaded feature routes, route guards per role, an HTTP interceptor for the
  token, and state in signals instead of Zone.js change detection.

## Database schema

- **`employees`** form the hierarchy through a self-referencing `manager_id`, and carry the staffing
  profile: `seniority`, `is_billable` and `skills` (a `text[]`). **`employee_leave`** holds their hours of
  leave per month. Each has one sign-in account
  in **`users`**, an ASP.NET Core Identity table (along with `roles`, `user_roles` and the other `user_*` /
  `role_*` tables).
- **`projects`** are owned by a manager (`owner_id`). **`project_members`** links them to employees.
- **`hour_allocations`** hold a manager's monthly plan per employee and project. **`time_entries`** hold
  the hours employees actually log per day.

![Database schema](docs/database-schema.webp)

## Getting started

Prerequisites: .NET 10 SDK, Node.js 22.22+ / 24.15+ / 26+, and PostgreSQL 18 (local or via Docker).

### 1. Database

With Docker:

```bash
docker compose up -d
```

Or with a local PostgreSQL, create the role and database once:

```bash
sudo -u postgres psql -c "CREATE ROLE employee_manager LOGIN CREATEDB PASSWORD 'employee_manager';" -c "CREATE DATABASE employee_manager OWNER employee_manager;"
```

Then apply the migrations:

```bash
dotnet tool restore
dotnet ef database update --project backend/src/EmployeeManager.Infrastructure --startup-project backend/src/EmployeeManager.Api
```

### 2. Run

```bash
dotnet run --project backend/src/EmployeeManager.Api
```

```bash
cd frontend/employee-manager-client && npm install && npm start
```

The API runs on http://localhost:5062 and the UI on http://localhost:4200. In Development the API seeds
sample data on startup: 16 employees with their skills and seniority, projects, planned hours and a week
of logged time.

### 3. Sign in

Every seeded account uses the password `Passw0rd!`.

| Role     | Email                        |
|----------|------------------------------|
| Admin    | `grace.turner@example.com`   |
| Manager  | `margaret.hayes@example.com` |
| Employee | `ethan.clarke@example.com`   |

## Tests

```bash
dotnet test backend/EmployeeManager.slnx   # unit + integration (needs the PostgreSQL above)
cd frontend/employee-manager-client && npm test
```

The integration tests create and drop their own `employee_manager_test_*` databases, so they never touch
the development data.

## API overview

| Endpoint                                     | Access   | Purpose                                     |
|----------------------------------------------|----------|---------------------------------------------|
| `POST /api/auth/login`, `GET /api/auth/me`   | Public / signed in | Sign in and get the current user  |
| `GET /api/employees/org-chart`               | Everyone | Hierarchy as a nested tree                  |
| `GET/POST/PUT/DELETE /api/employees`         | Admin    | Employee and account management             |
| `GET /api/projects/mine`, `/managed`, `/{id}` | Everyone / Manager | Projects you're on or own        |
| `POST/PUT/DELETE /api/projects`              | Manager  | Manage your own projects                    |
| `GET /api/allocations/mine`                  | Everyone | Your planned and logged hours for a month   |
| `GET/PUT /api/allocations/team`              | Manager  | Plan your team's monthly hours              |
| `GET /api/allocations/team/statistics`       | Manager  | A year of planned vs. logged hours          |
| `GET/PUT /api/time-entries/mine`             | Everyone | Log your hours for a day                    |
| `GET/POST /api/planner/threads/{id}`        | Manager  | AI planner conversation and plan review     |
| `GET /api/health`                            | Public   | Health check, including the database        |

In Development the OpenAPI document is served at `/openapi/v1.json`.

## AI Resource Planner

A software company gets a client's requirements as text and has to decide **who works on what, and for how
many hours per month**. The [`ai/resource_planner.ipynb`](ai/resource_planner.ipynb) notebook answers that
with a team of AI agents built in **LangGraph** and **LangChain**. A manager stays in control: no plan is
final until they approve it.

### What it can do

| You ask | The system answers |
|---|---|
| *"Who has Angular experience?"* | The employees with that skill, from their records |
| *"How many hours can a team lead spend on client projects?"* | The rule from the staffing-rules PDF, with its page |
| *"Build a customer portal on Azure where clients ..."* | A staffing plan: person, work item, month and hours, plus notes on capacity and rules |
| *"Give the invoices to Hannah"* (manager feedback) | The same plan, revised |
| *"Who works on the invoices now?"* (follow-up) | An answer about the plan agreed earlier in the conversation |

### How it works

![AI Resource Planner graph](docs/ai-planner-graph.png)

| Agent | Role | Tools |
|---|---|---|
| **Router** | Decides whether a request is a question or something to plan, using the conversation so far for short follow-ups | – |
| **Questioner** | Answers questions about the team, the staffing rules and the current plan | all three |
| **Requirements Analyst** | Splits the client's requirements into features and work items, each with the skills it needs and an hour estimate | – |
| **Resource Planner** | Finds candidates by skill, checks their leave and existing hours, looks up the rules that apply, and assigns people | all three |

| Tool | What it does |
|---|---|
| `search_staffing_rules` | **RAG**: searches the staffing-rules PDF in a Chroma vector store and returns the matching passages with their page numbers |
| `find_employees` | Finds employees by skill and/or seniority, with SQL on the app's PostgreSQL database |
| `get_employee` | Returns one employee's record from the database: skills, leave and the hours already allocated on projects per month |

- **The rules come from the document, not the code.** Capacity, the 60% limit for team leads, the 90%
  buffer, pairing juniors with a colleague: the planner reads all of these from the PDF and applies them
  itself.
- **Live employee data:** the employee tools query the web app's PostgreSQL database (read-only) on every
  call, so the planner sees the skills, leave and allocated hours as they are in the app right now.
- **Memory:** a LangGraph checkpointer keeps each conversation (thread) with its requirements, work
  breakdown and plan, so follow-up questions and changes build on what came before.
- **Human in the loop:** the graph pauses with `interrupt()` and shows the proposed plan to the manager.
  *Approve* finishes it, *revise* sends the feedback back to the planner, and *reject* stops the planning.

### Running it

The code is in `ai/planner/agents.py`. The web app reaches it through a small FastAPI service, and the
notebook imports it to explain it and run the test scenarios.

1. Start the database and run the API once (see [Getting started](#getting-started)), so the migrations
   and the development data are applied.
2. Create the Python environment and put an OpenRouter API key in `ai/.env` as `OPENROUTER_API_KEY=...`:

   ```bash
   python3 -m venv .venv && .venv/bin/pip install -r ai/requirements.txt
   ```

3. Start the planner service (it listens on localhost only; the API calls it at `Planner:BaseUrl`):

   ```bash
   .venv/bin/uvicorn planner.api:app --app-dir ai --port 8000
   ```

4. Sign in as a Manager (e.g. `margaret.hayes@example.com`) and open **Planner** in the header. Or open
   `ai/resource_planner.ipynb` and run all cells.

The planner reads the local development database. For another one, set `EMPLOYEE_MANAGER_DB_URL`
(e.g. `postgresql://user:password@host:5432/employee_manager`) in the environment or in `ai/.env`.
Conversations are kept in memory, so restarting the service clears them.
