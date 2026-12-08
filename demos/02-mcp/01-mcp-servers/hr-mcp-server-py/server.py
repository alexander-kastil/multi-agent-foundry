import sys
from pathlib import Path
from typing import Annotated

from mcp.server.apps import Apps
from mcp.server.mcpserver import AcceptedElicitation, Context, Elicit, ElicitationResult, MCPServer, Resolve
from mcp.types import CallToolResult, TextContent, ToolAnnotations
from pydantic import BaseModel, Field

from store import Employee, EmployeeStore, TimeOffStore

DIRECTORY_URI = "ui://hr/employee-directory.html"
TIME_OFF_URI = "ui://hr/time-off-form.html"
MAX_DAYS_WITHOUT_APPROVAL = 5

store = EmployeeStore()
time_off = TimeOffStore()
apps = Apps()


@apps.tool(
    resource_uri=DIRECTORY_URI,
    visibility=["model", "app"],
    name="show_employee_directory",
    annotations=ToolAnnotations(read_only_hint=True),
    description="Shows every employee as an interactive table inside the conversation. The user can sort by name, role or email and open a row to see skills and languages. Use this when the user wants to look at or browse the team. Call list_employees instead when only raw data is needed.",
)
def show_employee_directory() -> CallToolResult:
    employees = [
        {
            "name": f"{e.first_name} {e.last_name}",
            "email": e.email,
            "role": e.current_role,
            "skills": e.skills,
            "languages": e.spoken_languages,
        }
        for e in store.all()
    ]
    names = ", ".join(e["name"] for e in employees)
    return CallToolResult(
        content=[TextContent(type="text", text=f"{len(employees)} employees: {names}.")],
        structured_content={"employees": employees},
    )


@apps.tool(
    resource_uri=TIME_OFF_URI,
    visibility=["model", "app"],
    name="open_time_off_form",
    description="Opens the time off form: an interactive form with an employee picker, a first day and a number of days. Call this when the user wants to enter or submit a time off request. Not for reading employees; use list_employees for that.",
)
def open_time_off_form() -> CallToolResult:
    people = [{"email": e.email, "name": f"{e.first_name} {e.last_name}"} for e in store.all()]
    return CallToolResult(
        content=[TextContent(type="text", text=f"Time off form opened for {len(people)} employees. Waiting for the user to submit.")],
        structured_content={"employees": people},
    )


apps.add_html_resource(DIRECTORY_URI, (Path(__file__).parent / "views" / "employee-directory.html").read_text(encoding="utf-8"), name="employee-directory")
apps.add_html_resource(TIME_OFF_URI, (Path(__file__).parent / "views" / "time-off-form.html").read_text(encoding="utf-8"), name="time-off-form")

mcp = MCPServer("hr-mcp-server-py", instructions="HR directory for a restaurant team.", extensions=[apps])


class Approval(BaseModel):
    reason: str = Field(title="Reason", description="Why the manager approves more than 5 days.")
    approve: bool = Field(default=False, title="Approve the request")


def approval_for(ctx: Context, email: str, days: int) -> Elicit[Approval] | Approval:
    capabilities = ctx.client_capabilities
    asks = capabilities is not None and capabilities.elicitation is not None
    if days > MAX_DAYS_WITHOUT_APPROVAL and asks:
        return Elicit(f"{email} asks for {days} days off, which needs a manager approval.", Approval)
    return Approval(reason="", approve=True)


@mcp.tool(name="list_employees", annotations=ToolAnnotations(read_only_hint=True))
def list_employees() -> list[dict]:
    """Lists every employee. Use search_employees to narrow the list down."""
    return [e.to_dict() for e in store.all()]


@mcp.tool(name="search_employees", annotations=ToolAnnotations(read_only_hint=True))
def search_employees(search_term: str) -> list[dict]:
    """Finds employees whose name, email, role or skills contain the search term."""
    return [e.to_dict() for e in store.search(search_term)]


@mcp.tool(name="add_employee", annotations=ToolAnnotations(destructive_hint=False))
def add_employee(first_name: str, last_name: str, email: str, current_role: str, skills: str = "") -> str:
    """Adds a new employee. Fails when the email already exists."""
    employee = Employee(first_name, last_name, email, current_role, [s.strip() for s in skills.split(",") if s.strip()])
    return f"Added {first_name} {last_name}" if store.add(employee) else f"Employee {email} already exists"


@mcp.tool(name="remove_employee", annotations=ToolAnnotations(destructive_hint=True))
def remove_employee(email: str) -> str:
    """Removes the employee with the given email."""
    return f"Removed {email}" if store.remove(email) else f"Employee {email} not found"


@mcp.tool(name="submit_time_off")
def submit_time_off(
    email: str,
    start_date: str,
    days: int,
    approval: Annotated[ElicitationResult[Approval], Resolve(approval_for)],
) -> CallToolResult:
    """Records a time off request. More than 5 days need a manager approval: when the client supports elicitation, the user is asked for a reason and a confirmation first, and without the confirmation nothing is booked. Returns the request id."""
    if store.find(email) is None:
        return CallToolResult(content=[TextContent(type="text", text=f"Employee {email} not found")], is_error=True)
    if not isinstance(approval, AcceptedElicitation) or not approval.data.approve:
        return CallToolResult(content=[TextContent(type="text", text="Nothing booked: the manager did not approve the request.")])
    request = time_off.add(email, start_date, days, approval.data.reason or None)
    return CallToolResult(
        content=[TextContent(type="text", text=f"Time off {request['requestId']} booked for {email}: {days} days from {start_date}.")],
        structured_content=request,
    )


@mcp.resource("hr://policy/remote-work", name="remote_work_policy", mime_type="text/markdown")
def remote_work_policy() -> str:
    """The company remote work policy."""
    return "# Remote work policy\n\n- Up to 3 remote days per week.\n- Core hours are 10:00 to 15:00 local time.\n- Kitchen and floor staff follow the posted shift plan."


@mcp.resource("hr://employees/{email}", name="employee_profile", mime_type="application/json")
def employee_profile(email: str) -> dict:
    """The profile of one employee, addressed by email."""
    employee = store.find(email)
    if employee is None:
        raise ValueError(f"Employee {email} not found")
    return employee.to_dict()


@mcp.prompt(name="onboarding_plan")
def onboarding_plan(role: str, buddy: str) -> str:
    """Drafts a first-week onboarding plan for a new employee."""
    return (
        f"Draft a first-week onboarding plan for a new {role}. Pair them with {buddy}. "
        "Use list_employees to find colleagues they should meet and read hr://policy/remote-work for scheduling rules."
    )


if __name__ == "__main__":
    if "--http" in sys.argv:
        mcp.run("streamable-http", host="127.0.0.1", port=47003)
    else:
        mcp.run("stdio")
