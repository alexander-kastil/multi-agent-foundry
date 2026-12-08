# MCP Servers: Tools, Resources & Prompts

An agent that only knows what the model learned in training cannot read your HR directory, file a ticket, or check a policy. The Model Context Protocol (MCP) closes that gap with one contract: a server describes what it can do, and any MCP client can discover and call it. You write the server once and every host (an agent in Microsoft Foundry, Agent Framework, an IDE, the MCP Inspector) can use it.

This topic builds one HR directory server twice, in C# on the official `ModelContextProtocol` 2.4.1 SDK and in Python on the official `mcp` 2.3.0 SDK. Both servers expose the same three primitives, and you will see how a model, an application and a user each get a different kind of control. The last sections add three extensions on top: an interactive view in the chat (MCP Apps), a question to the user in the middle of a tool call (elicitation) and a long-running tool call that returns a task (MCP Tasks) and a playbook the server hands to the model (Skills over MCP).

## What an MCP Server Exposes

A server offers three kinds of capability. They differ in who decides when they are used, and that decision shapes how you design each one.

| Primitive | Controlled by | Purpose | Discovery and use |
| --- | --- | --- | --- |
| Tools | The model | Actions and queries with side effects or computed results | `tools/list`, `tools/call` |
| Resources | The application | Read-only context identified by a URI | `resources/list`, `resources/templates/list`, `resources/read` |
| Prompts | The user | Reusable, parameterized instruction templates | `prompts/list`, `prompts/get` |

A client never hard-codes this surface. It asks the server what exists, receives names, descriptions and JSON Schemas, and presents those to the model or the user.

```mermaid
flowchart LR
    Host["AI app (host)<br/>Foundry agent, IDE, Inspector"] --> Client["MCP client<br/>one per server"]
    Client -->|"JSON-RPC over a transport"| Server["HR MCP server"]
    Server --> Tools["Tools<br/>model-controlled"]
    Server --> Resources["Resources<br/>application-controlled"]
    Server --> Prompts["Prompts<br/>user-controlled"]
```

## Tools on the Wire

A tool call is a JSON-RPC request. The server answers with content blocks, and `isError` tells the model whether the call failed.

```json
{
  "jsonrpc": "2.0",
  "id": 3,
  "method": "tools/call",
  "params": {
    "name": "search_employees",
    "arguments": { "searchTerm": "baking" }
  }
}
```

The `inputSchema` the client received from `tools/list` is generated from your method signature. The description you write is the only thing the model sees when it decides which tool to call, so it is part of your API surface.

## Tools in C#

The C# SDK discovers tools through attributes. A class marked `[McpServerToolType]` is scanned, and every method marked `[McpServerTool]` becomes a tool. Dependency injection works through the constructor.

```csharp
[McpServerToolType]
public class HrTools(EmployeeStore store)
{
    [McpServerTool(Name = "search_employees", ReadOnly = true)]
    [Description("Finds employees whose name, email, role or skills contain the search term.")]
    public IReadOnlyList<Employee> SearchEmployees(
        [Description("Text to look for, for example a skill such as baking")] string searchTerm) => store.Search(searchTerm);

    [McpServerTool(Name = "remove_employee", Destructive = true)]
    [Description("Removes the employee with the given email.")]
    public string RemoveEmployee([Description("Email of the employee to remove")] string email) =>
        store.Remove(email) ? $"Removed {email}" : $"Employee {email} not found";
}
```

`ReadOnly` and `Destructive` become the `readOnlyHint` and `destructiveHint` annotations. Hosts use them to decide which calls need a confirmation. Every parameter carries a `[Description]`, and tools that sit close together tell the model how they differ in their own descriptions.

## Resources and Prompts in C#

A resource is addressed by a URI. A fixed URI is a resource, and a URI with a placeholder is a resource template that the client fills in.

```csharp
[McpServerResourceType]
public class HrResources(EmployeeStore store)
{
    [McpServerResource(UriTemplate = "hr://policy/remote-work", Name = "remote_work_policy", MimeType = "text/markdown")]
    [Description("The company remote work policy.")]
    public string RemoteWorkPolicy() => "# Remote work policy\n\n- Up to 3 remote days per week.";

    [McpServerResource(UriTemplate = "hr://employees/{email}", Name = "employee_profile", MimeType = "application/json")]
    [Description("The profile of one employee, addressed by email.")]
    public string EmployeeProfile(string email) =>
        JsonSerializer.Serialize(store.Find(email) ?? throw new McpException($"Employee {email} not found"));
}
```

A prompt returns the text a user would otherwise have to type. It can point at tools and resources by name, which keeps the instruction and the data source in one place.

```csharp
[McpServerPromptType]
public class HrPrompts
{
    [McpServerPrompt(Name = "onboarding_plan")]
    [Description("Drafts a first-week onboarding plan for a new employee.")]
    public static string OnboardingPlan(string role, string buddy) =>
        $"Draft a first-week onboarding plan for a new {role}. Pair them with {buddy}. Use list_employees and read hr://policy/remote-work.";
}
```

The registration is three calls on the builder, and `Program.cs` picks the transport at startup.

```csharp
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithPromptsFromAssembly();

app.MapMcp("/mcp");
```

## The Same Server in Python

The Python SDK uses decorators on plain functions. In `mcp` 2.x the high-level class `FastMCP` was renamed to `MCPServer`, and importing `mcp.server.fastmcp` now raises `ModuleNotFoundError`. Code written for `mcp` 1.x needs the new import.

```python
from mcp.server.mcpserver import MCPServer
from mcp.types import ToolAnnotations

mcp = MCPServer("hr-mcp-server-py", instructions="HR directory for a restaurant team.")


@mcp.tool(name="search_employees", annotations=ToolAnnotations(read_only_hint=True))
def search_employees(search_term: str) -> list[dict]:
    """Finds employees whose name, email, role or skills contain the search term."""
    return [e.to_dict() for e in store.search(search_term)]


@mcp.resource("hr://employees/{email}", name="employee_profile", mime_type="application/json")
def employee_profile(email: str) -> dict:
    """The profile of one employee, addressed by email."""
    return store.find(email).to_dict()


@mcp.prompt(name="onboarding_plan")
def onboarding_plan(role: str, buddy: str) -> str:
    """Drafts a first-week onboarding plan for a new employee."""
    return f"Draft a first-week onboarding plan for a new {role}. Pair them with {buddy}."
```

The docstring becomes the description and the type hints become the JSON Schema. A parameter named `search_term` in Python is `searchTerm` in the C# server, because each SDK follows its own naming convention. A client must read the schema from `tools/list` instead of guessing the argument names.

![The search_employees tool in C# and Python mapped line by line to its tools/list entry, with the argument names searchTerm and search_term highlighted](../pptx/images/01-01-tool-schemas.svg)

## Choosing the Transport at Startup

One server project can speak two transports. Standard input and output suit a server that a host launches as a child process, and HTTP suits a server that runs on its own and serves many clients. The next topic compares them in detail.

```python
if "--http" in sys.argv:
    mcp.run("streamable-http", host="127.0.0.1", port=47003)
else:
    mcp.run("stdio")
```

## Designing Tools a Model Can Use

Tool design is prompt design. A few rules keep a server usable as it grows.

- Keep the set small and give each tool one job. A model chooses worse as the list gets longer.
- Name tools with a verb and a noun, and make near neighbors differ in their descriptions, for example "Lists every employee. Use search_employees to narrow the list down."
- Describe every parameter, including example values.
- Mark read-only and destructive tools with annotations so hosts can gate them.
- Return data the model can reason over, and return a short, readable error message instead of a stack trace.

## Using the Server from an Agent

Microsoft Agent Framework connects to a Streamable HTTP server with `MCPStreamableHTTPTool`. The agent lists the tools, passes their schemas to the model, and runs the calls the model requests.

![agent.py lists the HR server's tools, passes their schemas to the Foundry model, runs the search_employees call the model asks for, and returns the answer about Marie Dubois](../pptx/images/01-02-agent-tool-call.svg)

```python
hr = MCPStreamableHTTPTool(name="hr", url="http://127.0.0.1:47003/mcp", approval_mode="never_require")
async with Agent(client=client, instructions="Use the hr tools for every question about staff.", tools=[hr]) as agent:
    result = await agent.run("Who on the team has baking skills, and which languages do they speak?")
```

`agent-framework-core` 1.22 and earlier cannot read the initialize result of `mcp` 2.x. From 1.23 on, Agent Framework uses the `mcp` 2.x client, so the agent project pins `agent-framework-core` 1.26.0 and `mcp==2.3.0`, like the server project, each in its own virtual environment.

## MCP Apps: Interactive Views in the Chat

A tool normally answers with text. An MCP App lets the same tool bring its own view: the host renders a small HTML page in a sandboxed frame inside the conversation, next to the tool result. The page can sort, filter and call the server's tools itself, so a team directory becomes a table the user works with instead of a list the model recites.

An MCP App is three parts that must agree.

- A tool that declares the view in `_meta.ui.resourceUri`.
- A resource with a `ui://` address that returns the HTML.
- The MIME type `text/html;profile=mcp-app`, which tells the host the resource is a view.

The C# server adds the `ModelContextProtocol.Extensions.Apps` package. The tool carries `[McpAppUi]` and returns the data twice: as a short text block for hosts without a view, and as `StructuredContent` for the view.

```csharp
[McpServerTool(Name = "show_employee_directory", ReadOnly = true)]
[McpAppUi(ResourceUri = AppViews.DirectoryUri, Visibility = [McpUiToolVisibility.Model, McpUiToolVisibility.App])]
[Description("Shows every employee as an interactive table inside the conversation. ...")]
public CallToolResult ShowEmployeeDirectory()
{
    var employees = store.All().Select(e => new { name = $"{e.FirstName} {e.LastName}", email = e.Email, role = e.CurrentRole, skills = e.Skills, languages = e.SpokenLanguages }).ToList();
    return new CallToolResult
    {
        Content = [new TextContentBlock { Text = $"{employees.Count} employees: {string.Join(", ", employees.Select(e => e.name))}." }],
        StructuredContent = JsonSerializer.SerializeToElement(new { employees }, new JsonSerializerOptions(JsonSerializerDefaults.Web))
    };
}

[McpServerResource(UriTemplate = DirectoryUri, Name = "employee-directory", MimeType = McpApps.HtmlMimeType)]
public static string Directory() => Read("employee-directory.html");
```

`Program.cs` turns the extension on with `.WithMcpApps()`. The HTML files are embedded resources, so the view travels inside the assembly.

The Python SDK has the extension built in. An `Apps` object collects the UI tools and resources, and the server receives it at construction, so the app tools are declared before `MCPServer(...)` is created.

```python
apps = Apps()


@apps.tool(resource_uri=DIRECTORY_URI, visibility=["model", "app"], name="show_employee_directory")
def show_employee_directory() -> CallToolResult:
    ...
    return CallToolResult(content=[TextContent(type="text", text=f"{len(employees)} employees: {names}.")], structured_content={"employees": employees})


apps.add_html_resource(DIRECTORY_URI, html, name="employee-directory")
mcp = MCPServer("hr-mcp-server-py", extensions=[apps])
```

The view speaks a small JSON-RPC dialect to the host over `postMessage`. It sends `ui/initialize`, waits for `ui/notifications/tool-result` to receive the `structuredContent`, and calls `tools/call` to reach the server's tools. The time off form uses that last message to submit a request.

Two design rules keep a view from becoming a trap.

- A view is never the only way to reach a feature. `submit_time_off` has no `ui` metadata, so a host without MCP Apps support still lists it and the model can call it directly.
- The text block carries the same facts as the view. The user and the model can check the figures without opening the frame.

Claude, Microsoft 365 Copilot and VS Code with GitHub Copilot render these views. Claude Code shows only the text. A host reopens an old conversation from the HTML alone, so state that must survive belongs on the server.

## Human in the Loop with Elicitation

Some calls should not finish without a person. Elicitation lets a tool pause, send a small form to the client, and continue with the answer. The form is a flat JSON Schema of strings, numbers, booleans and enums, and the user answers with `accept`, `decline` or `cancel`. Never ask for passwords or keys in a form.

The `submit_time_off` tool books time off. Up to five days it books at once. More than five days need a manager, so the tool asks for a reason and an approval first.

```csharp
if (days > MaxDaysWithoutApproval && server.ClientCapabilities?.Elicitation?.Form is not null)
{
    var answer = await AskAsync(server, context, BuildApprovalForm(email, days));
    var approved = answer.Action == "accept"
        && answer.Content is not null
        && answer.Content.TryGetValue("approve", out var approve)
        && approve.ValueKind == JsonValueKind.True;
    if (!approved)
        return new CallToolResult { Content = [new TextContentBlock { Text = "Nothing booked: the manager did not approve the request." }] };
}
```

Only `accept` with the approval ticked books anything. `decline`, `cancel` and an unticked box book nothing and say so in the result, so the model can tell the user. A client without form elicitation skips the question and keeps the old behavior.

How the question travels depends on the protocol. A client on `2026-07-28` receives an input request as the tool result, asks the user and calls the same tool again with the answer attached. An older client keeps a session open, and the server sends the request on it. The helper in `TimeOffTools.cs` handles both.

```csharp
if (context.Params?.InputResponses is { } responses && responses.TryGetValue(ApprovalKey, out var response))
    return response.Deserialize(InputResponse.ElicitResultJsonTypeInfo)!;
if (server.IsMrtrSupported)
    throw new InputRequiredException(new Dictionary<string, InputRequest> { [ApprovalKey] = InputRequest.ForElicitation(form) }, ApprovalKey);
return await server.ElicitAsync(form);
```

The Python SDK hides the same choice behind a resolver. The tool parameter is filled by `approval_for`, which returns an `Elicit` request when the call needs a manager and a ready answer when it does not. The SDK picks the transport.

```python
def approval_for(ctx: Context, email: str, days: int) -> Elicit[Approval] | Approval:
    asks = ctx.client_capabilities is not None and ctx.client_capabilities.elicitation is not None
    if days > MAX_DAYS_WITHOUT_APPROVAL and asks:
        return Elicit(f"{email} asks for {days} days off, which needs a manager approval.", Approval)
    return Approval(reason="", approve=True)


@mcp.tool(name="submit_time_off")
def submit_time_off(email: str, start_date: str, days: int, approval: Annotated[ElicitationResult[Approval], Resolve(approval_for)]) -> CallToolResult:
    if not isinstance(approval, AcceptedElicitation) or not approval.data.approve:
        return CallToolResult(content=[TextContent(type="text", text="Nothing booked: the manager did not approve the request.")])
    ...
```

Elicitation and MCP Apps solve the same problem with different tools. An elicitation form is plain and drawn by the host, which suits one question in the middle of a call. An MCP App is a form you design, which suits a request with many fields, such as `open_time_off_form`. The form view calls `submit_time_off`, so the approval question still appears for a long absence.

Claude and Claude Code support elicitation. Microsoft 365 Copilot and Copilot Studio render MCP Apps but do not yet document elicitation, so a tool must work when the client cannot ask.

## Long-Running Tool Calls with MCP Tasks

A tool call is built to answer within seconds. A render, an import or an audit that runs for minutes hits client and proxy timeouts, and the workaround of a start tool plus a status tool costs the model a turn for every check. MCP Tasks replace that pair. The server returns a task handle at once, finishes the work in the background, and the client polls with `tasks/get` until the task is `completed`, `failed` or `cancelled`.

Tasks are opt-in on both sides. The client declares `io.modelcontextprotocol/tasks` in its capabilities, and the server decides per call whether to return a task. A client without the extension gets the normal result from the same tool, so you can migrate tools one at a time.

The C# server adds the `ModelContextProtocol.Extensions.Tasks` package and registers a task store. `run_profile_audit` checks every employee profile and reports the ones with gaps. While it runs inside a task, it reports its progress through the store.

```csharp
.WithTasks(taskStore, tasks => tasks.ExecutionModeSelector = TaskMode);

static McpTaskExecutionMode TaskMode(RequestContext<CallToolRequestParams> context) =>
    context.MatchedPrimitive is McpServerTool tool && tool.ProtocolTool.Name == "run_profile_audit"
        ? McpTaskExecutionMode.Optional
        : McpTaskExecutionMode.Synchronous;
```

```csharp
for (var i = 0; i < employees.Count; i++)
{
    ...
    if (taskStore.CurrentTaskId is not null)
    {
        taskStore.SetStatusMessage($"checked {i + 1} of {employees.Count} employees");
        await Task.Delay(1500, cancellationToken);
    }
}
```

The tool body does not change for a task. `HrTaskStore` keeps the state in memory, which is enough for a demo and loses every task when the process restarts. A server that users wait on stores tasks in a database through the same `IMcpTaskStore` interface.

This feature is C#-only. The Python `mcp` 2.3.0 SDK has no Tasks implementation, and adding a third-party package would change the pinned versions of this topic, so the Python server does not offer `run_profile_audit`. The polling client in `hr-mcp-server-py/task_client.py` is plain `httpx` and drives the C# server.

Claude Code in the terminal and Foundry agents in background mode poll tasks. The Claude Code VS Code extension, the desktop app and `claude -p` do not, so a task tool must still return its result to a client that never opted in.

## Skills over MCP: Playbooks Served with the Tools

Tools say what a server can do; they do not say how to do a job well. A skill is a folder with a `SKILL.md` file and optional supporting files that carries that know-how: which tools to call in which order, which policy to read, what the result should look like. Skills over MCP lets the server publish those folders, so a playbook ships with the tools it describes and stays current after every server update.

A skill is discovered and loaded in three steps.

- `skills/list` returns every skill with its frontmatter (`name` and `description`) and a manifest of its files.
- The host shows the model only the name and description, and reads `SKILL.md` through `resources/read` when a task needs it.
- Every file is addressed as `skill://<name>/...`, and the host checks its size and SHA-256 digest against the manifest before it uses the content.

The HR server ships one skill, `onboarding-plan`. The folder name must equal the `name` in the frontmatter.

```text
Skills/onboarding-plan/SKILL.md
Skills/onboarding-plan/references/first-week-checklist.md
```

```markdown
---
name: onboarding-plan
description: Plan the first week of a new restaurant employee. Use when a manager asks for an onboarding plan, a buddy or a first-week schedule.
---

# Onboarding plan

1. Call `list_employees` and pick a buddy whose role matches the new hire's team.
2. Read `hr://policy/remote-work` and keep the schedule inside its core hours.
3. Follow `references/first-week-checklist.md` for the day-by-day structure.
```

The `onboarding_plan` prompt from the first sections and this skill cover the same job. The prompt is one text a user picks; the skill is loaded by the model on its own when the task matches the description, and it can pull in the checklist file only when it needs it.

The C# server adds the experimental `ModelContextProtocol.Extensions.Skills` package. `McpServerSkillPackage.CreateFromSubdirectories` reads the folders at startup, parses the frontmatter and computes the manifest, and `WithSkillPackages` turns on `skills/list` and `skills/get`. The files are copied to the output folder, so a changed skill needs a restart of the server.

```csharp
#pragma warning disable MCPEXP005

var skillPackages = McpServerSkillPackage.CreateFromSubdirectories(Path.Combine(AppContext.BaseDirectory, "Skills"));

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithSkillPackages(skillPackages);
```

This feature is C#-only. The Python `mcp` 2.3.0 SDK has no Skills support, so the Python server does not serve the skill. The client in `hr-mcp-server-py/skills_client.py` is plain `httpx`: it lists the skills, gets one and verifies every file against the manifest, the same check a host makes.

Claude and Claude Code load these skills as a public beta. Both sides must support the extension, so a server that wants to reach other clients also keeps its playbook text reachable some other way, such as the prompt above.

## Hands-On Demo

- [Build and Test an HR MCP Server in C# and Python](./demo-mcp-servers.md)

## Key Topics

- [Get started with .NET AI and the Model Context Protocol](https://learn.microsoft.com/dotnet/ai/get-started-mcp)
- [Using MCP tools with agents (Agent Framework)](https://learn.microsoft.com/agent-framework/agents/tools/local-mcp-tools)
- [Use the Model Context Protocol tool in Foundry Agent Service](https://learn.microsoft.com/azure/foundry/agents/how-to/tools/model-context-protocol)
- [Choose an Azure service for your MCP server](https://learn.microsoft.com/azure/container-apps/mcp-choosing-azure-service)
- [MCP Apps: Interactive Data Visualization in AI Chats](https://integrations.at/ai-trends/mcp-apps-interactive-data-visualization-ai-chats/)
- [Agentic AI with Human in the Loop: MCP Elicitation & Skills over MCP](https://integrations.at/ai-trends/human-in-the-loop-with-mcp-elicitation-and-mcp-apps/)
- [MCP Tasks for Long-Running Tool Calls](https://integrations.at/ai-trends/long-running-tool-calls-with-mcp-tasks/)
