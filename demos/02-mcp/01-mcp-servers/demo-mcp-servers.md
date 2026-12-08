# Build and Test an HR MCP Server in C# and Python

An HR directory is useful to an agent only if the agent can discover and call it. You will run the same server in C# and in Python, inspect its tools, resources and prompts without a model, and then let a Foundry-hosted model call it through Agent Framework.

## Prerequisites

- .NET 10 SDK, Python 3.12, Node.js 20 or later (for `npx`).
- `az login` on a subscription that can reach your Foundry project, and a `gpt-5.4` deployment.
- Ports 47002 (C# server) and 47003 (Python server) free.

## Run it

```powershell
cd demos/02-mcp/01-mcp-servers/hr-mcp-server-cs
dotnet run --urls http://localhost:47002
```

In a second terminal:

```powershell
cd demos/02-mcp/01-mcp-servers/hr-mcp-server-py
python -m venv .venv
.venv\Scripts\Activate.ps1
pip install -r requirements.txt
python server.py --http
```

The Python server listens on `http://127.0.0.1:47003/mcp` and the C# server on `http://localhost:47002/mcp`.

## Step 1: List what the C# server exposes

The MCP Inspector CLI is a generic client. It connects, asks the server for its tools and prints the JSON the server returned, so you see exactly what a model would see.

```powershell
npx @modelcontextprotocol/inspector --cli http://localhost:47002/mcp --transport http --method tools/list
```

Each tool carries a description, an `inputSchema` and annotations. The annotations come from the `ReadOnly` and `Destructive` flags in the C# attributes.

Expected result (names and annotations only, the order can differ):

```text
run_profile_audit {'readOnlyHint': True}
show_employee_directory {'readOnlyHint': True}
list_employees {'readOnlyHint': True}
search_employees {'readOnlyHint': True}
add_employee {'destructiveHint': False}
remove_employee {'destructiveHint': True}
open_time_off_form
submit_time_off
```

`run_profile_audit`, `show_employee_directory`, `open_time_off_form` and `submit_time_off` belong to steps 7 to 9.

## Step 2: Read the tool definitions

Open `hr-mcp-server-cs/Tools/HrTools.cs`. A class marked `[McpServerToolType]` is scanned, and each `[McpServerTool]` method becomes a tool.

```csharp
[McpServerToolType]
public class HrTools(EmployeeStore store)
{
    [McpServerTool(Name = "search_employees", ReadOnly = true)]
    [Description("Finds employees whose name, email, role or skills contain the search term.")]
    public IReadOnlyList<Employee> SearchEmployees(
        [Description("Text to look for, for example a skill such as baking")] string searchTerm) => store.Search(searchTerm);
}
```

`EmployeeStore` arrives through the constructor because `Program.cs` registers it as a singleton. Call the tool with the Inspector to confirm the argument name `searchTerm` comes from the C# parameter.

```powershell
npx @modelcontextprotocol/inspector --cli http://localhost:47002/mcp --transport http --method tools/call --tool-name search_employees --tool-arg searchTerm=baking
```

Expected result:

```text
{
  "content": [
    {
      "type": "text",
      "text": "[{\"firstName\":\"Marie\",\"lastName\":\"Dubois\",\"email\":\"marie.dubois@restaurant.com\",\"currentRole\":\"Pastry Chef\",\"skills\":[\"Dessert Creation\",\"Baking\"],\"spokenLanguages\":[\"French\",\"English\",\"Italian\"]}]"
    }
  ]
}
```

## Step 3: Add resources and prompts

Tools are for the model. Resources and prompts give the application and the user their own entry points. `Resources/HrResources.cs` publishes a fixed policy document and a URI template, and `Prompts/HrPrompts.cs` publishes a prompt.

```csharp
[McpServerResource(UriTemplate = "hr://employees/{email}", Name = "employee_profile", MimeType = "application/json")]
[Description("The profile of one employee, addressed by email.")]
public string EmployeeProfile(string email) =>
    JsonSerializer.Serialize(store.Find(email) ?? throw new McpException($"Employee {email} not found"));
```

`Program.cs` turns them on with `WithResourcesFromAssembly()` and `WithPromptsFromAssembly()`. Ask the server for the template and render the prompt.

```powershell
npx @modelcontextprotocol/inspector --cli http://localhost:47002/mcp --transport http --method resources/templates/list
npx @modelcontextprotocol/inspector --cli http://localhost:47002/mcp --transport http --method prompts/get --prompt-name onboarding_plan --prompt-args role="Line Cook" buddy=Carlos
```

Expected result:

```text
{
  "resourceTemplates": [
    {
      "name": "employee_profile",
      "uriTemplate": "hr://employees/{email}",
      "description": "The profile of one employee, addressed by email.",
      "mimeType": "application/json"
    }
  ]
}
{
  "description": "Drafts a first-week onboarding plan for a new employee.",
  "messages": [
    {
      "role": "user",
      "content": {
        "type": "text",
        "text": "Draft a first-week onboarding plan for a new Line Cook. Pair them with Carlos. Use list_employees to find colleagues they should meet and read hr://policy/remote-work for scheduling rules."
      }
    }
  ]
}
```

## Step 4: Run the same server in Python

`hr-mcp-server-py/server.py` declares the same surface with decorators. `mcp` 2.x renamed `FastMCP` to `MCPServer`.

```python
from mcp.server.mcpserver import MCPServer

mcp = MCPServer("hr-mcp-server-py", instructions="HR directory for a restaurant team.")


@mcp.tool(name="search_employees", annotations=ToolAnnotations(read_only_hint=True))
def search_employees(search_term: str) -> list[dict]:
    """Finds employees whose name, email, role or skills contain the search term."""
    return [e.to_dict() for e in store.search(search_term)]
```

`client.py` uses the SDK client to list every primitive, call a tool, read a resource and render the prompt. Run it against the HTTP server you started.

```powershell
python client.py http://127.0.0.1:47003/mcp
```

Expected result (trimmed):

```text
tools: ['show_employee_directory', 'open_time_off_form', 'list_employees', 'search_employees', 'add_employee', 'remove_employee', 'submit_time_off']
resources: ['ui://hr/employee-directory.html', 'ui://hr/time-off-form.html', 'hr://policy/remote-work']
templates: ['hr://employees/{email}']
prompts: ['onboarding_plan']
search_employees: {
  "first_name": "Marie",
  "last_name": "Dubois",
  "email": "marie.dubois@restaurant.com",
  ...
policy: # Remote work policy
profile: {
  "first_name": "Luca",
  ...
prompt: Draft a first-week onboarding plan for a new Line Cook. Pair them with Carlos. Use list_employees to find colleagues they should meet and read hr://policy/remote-work for scheduling rules.
```

The Python tool takes `search_term` where the C# tool takes `searchTerm`. Each SDK follows its language convention, so a generic client always reads the schema.

![The search_employees tool in C# and Python mapped line by line to its tools/list entry, with the argument names searchTerm and search_term highlighted](../pptx/images/01-01-tool-schemas.svg)

## Step 5: Switch between stdio and HTTP

Both servers start in a different transport depending on the arguments. The C# `Program.cs` branches on `--stdio`, and the Python `server.py` branches on `--http`.

```csharp
if (args.Contains("--stdio"))
{
    var host = Host.CreateApplicationBuilder(args);
    host.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
    host.Services.AddSingleton<EmployeeStore>();
    host.Services.AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly().WithResourcesFromAssembly().WithPromptsFromAssembly();
    await host.Build().RunAsync();
    return;
}
```

With stdio the client launches the server itself. Run the Python client without a URL and it starts `server.py` as a child process, and let the Inspector start the C# server the same way. The logging goes to standard error because standard output carries the protocol.

```powershell
python client.py
npx @modelcontextprotocol/inspector --cli dotnet run --project ../hr-mcp-server-cs --no-build -- --stdio --method prompts/list
```

Expected result: the Python client prints the same lines as in step 4. The Inspector prints the `onboarding_plan` prompt with its two required arguments, `role` and `buddy`, and the server log lines go to standard error.

## Step 6: Let a Foundry model call the server

`hr-agent-py` connects Agent Framework to the Python server. It has its own environment and pins `agent-framework-core` 1.26.0 together with `mcp==2.3.0`, the same `mcp` release as the server.

```powershell
cd ../hr-agent-py
python -m venv .venv
.venv\Scripts\Activate.ps1
pip install -r requirements.txt
copy .env.example .env
python agent.py
```

Set `PROJECT_ENDPOINT` and `MODEL_DEPLOYMENT_NAME` in `.env` first. The script connects `MCPStreamableHTTPTool` to the Python server and asks a question that needs the directory.

![agent.py lists the HR server's tools, passes their schemas to the Foundry model, runs the search_employees call the model asks for, and returns the answer about Marie Dubois](../pptx/images/01-02-agent-tool-call.svg)

```python
hr = MCPStreamableHTTPTool(name="hr", url=SERVER_URL, approval_mode="never_require")
async with Agent(client=client, instructions="You are an HR assistant. Use the hr tools for every question about staff.", tools=[hr]) as agent:
    result = await agent.run("Who on the team has baking skills, and which languages do they speak?")
    print(result.text)
```

Expected result (the wording of a model answer varies):

```text
Marie Dubois has baking skills. She speaks French, English, and Italian.
```

To use the C# server instead, set `MCP_SERVER_URL=http://127.0.0.1:47002/mcp` and run `python agent.py` again. The model reads the C# schema and sends `searchTerm`.

## Step 7: Show the team as an MCP App

An MCP App is a tool plus a `ui://` resource that returns HTML. Open `hr-mcp-server-cs/Tools/DirectoryTools.cs` and find `[McpAppUi]`, which writes `_meta.ui.resourceUri` and the visibility into the tool. `Resources/AppViews.cs` serves the page under the same address with the MIME type `text/html;profile=mcp-app`.

```csharp
[McpAppUi(ResourceUri = AppViews.DirectoryUri, Visibility = [McpUiToolVisibility.Model, McpUiToolVisibility.App])]
```

List the tools again and read the `ui` entry in each tool's `_meta`. The Python server declares the same pairing with `@apps.tool(resource_uri=...)` in `server.py`, and its page lives in `hr-mcp-server-py/views`.

`feature_client.py` lists the tools that carry a view, reads the resource list, calls the tool and prints the text block and the keys of the `structuredContent` that the view receives.  Run it against either server.

```powershell
cd ../hr-mcp-server-py
python feature_client.py http://localhost:47002/mcp
python feature_client.py http://127.0.0.1:47003/mcp
```

Expected result (the first lines are identical for both servers):

```text
app tool: show_employee_directory ui://hr/employee-directory.html ['model', 'app']
app tool: open_time_off_form ui://hr/time-off-form.html ['model', 'app']
views: [('ui://hr/employee-directory.html', 'text/html;profile=mcp-app'), ('ui://hr/time-off-form.html', 'text/html;profile=mcp-app')]
show_employee_directory: 4 employees: Marie Dubois, Carlos Gomez, Anna Huber, Luca Rossi.
structuredContent keys: ['name', 'email', 'role', 'skills', 'languages']
```

A host without MCP Apps support shows only the text line. A host with support renders the table from `structuredContent`. The view runs in Claude, Microsoft 365 Copilot and VS Code with GitHub Copilot, and you can open the same HTML in the MCP Apps `basic-host` from the ext-apps repository to see the table sort and open rows.

## Step 8: Ask the user before a long absence is booked

`submit_time_off` books time off. Up to five days it books at once, and more than five days ask for an approval. Open `hr-mcp-server-cs/Tools/TimeOffTools.cs` and find `BuildApprovalForm`, which describes the form as two typed fields, and `AskAsync`, which sends it. In `server.py` the same question is the `approval_for` resolver.

`feature_client.py` answers the question as a user would: it books 3 days, then 8 days with an approval, then 8 days with a decline. The client registers an `elicitation_callback`, and that callback is what makes the SDK advertise form elicitation to the server.

Expected result (same for both servers, which means the two SDKs send the same form):

```text
3 days: Time off T-0001 booked for anna.huber@restaurant.com: 3 days from 2026-12-21.
elicitation: anna.huber@restaurant.com asks for 8 days off, which needs a manager approval.
fields: ['reason', 'approve']
8 days, accepted: Time off T-0002 booked for anna.huber@restaurant.com: 8 days from 2026-12-21.
elicitation: anna.huber@restaurant.com asks for 8 days off, which needs a manager approval.
fields: ['reason', 'approve']
8 days, declined: Nothing booked: the manager did not approve the request.
```

The 3-day request never asks. Remove the `elicitation_callback` from `feature_client.py` and run it again: the 8-day request books without a question, because a client that cannot ask never receives one. That fallback is deliberate. Where a host shows MCP Apps, `open_time_off_form` is the same request as a form you designed: its page calls `submit_time_off`, so the approval question still appears.

## Step 9: Run a long audit as an MCP task

`run_profile_audit` checks every profile and takes about six seconds, which stands in for work that takes minutes. In `Program.cs`, `WithTasks` registers `HrTaskStore`, and `TaskMode` offers a task only for this tool. Inside the tool, `taskStore.SetStatusMessage` reports the progress.

Call it with the Inspector first. The Inspector does not declare the Tasks extension, so the call waits and returns the list.

```powershell
npx @modelcontextprotocol/inspector --cli http://localhost:47002/mcp --transport http --method tools/call --tool-name run_profile_audit
```

Expected result:

```text
{
  "content": [
    {
      "type": "text",
      "text": "[{\"email\":\"anna.huber@restaurant.com\",\"missing\":\"languages\"}]"
    }
  ]
}
```

Now call the same tool as a client that opted in. `task_client.py` sends the extension in the request `_meta`, receives a task handle at once, and polls `tasks/get` until the task completes. The Python SDK has no Tasks support, so the script posts the JSON-RPC messages with `httpx` and talks to the C# server.

```powershell
python task_client.py http://localhost:47002/mcp
```

Expected result (the task id differs on every run):

```text
tools/call: task working 9c33db94fc1c4a628c4ad5991c34f485
tasks/get: working checked 1 of 4 employees
tasks/get: working checked 2 of 4 employees
tasks/get: working checked 3 of 4 employees
tasks/get: working checked 4 of 4 employees
tasks/get: completed checked 4 of 4 employees
result: [{"email":"anna.huber@restaurant.com","missing":"languages"}]
```

The first line returns while the audit is still running, which is the point: the client holds a claim ticket, not an open connection. `HrTaskStore` keeps tasks in memory, so a restart of the server loses every task. A production server implements `IMcpTaskStore` over a database.

## Step 10: Serve a playbook as a skill

A skill is a folder with a `SKILL.md` file. Open `hr-mcp-server-cs/Skills/onboarding-plan/SKILL.md`: the frontmatter holds the `name` and the `description` that the model sees, and the body is the playbook. `Program.cs` reads the folder at startup with `McpServerSkillPackage.CreateFromSubdirectories` and registers it with `WithSkillPackages`.

The Python SDK has no Skills support, so `skills_client.py` posts the JSON-RPC messages with `httpx`. It lists the skills, gets the first one and reads every file in its manifest, then compares the size and the SHA-256 digest of each file with the manifest.

```powershell
python skills_client.py http://localhost:47002/mcp
```

Expected result:

```text
skill: skill://onboarding-plan/SKILL.md | onboarding-plan
description: Plan the first week of a new restaurant employee. Use when a manager asks for an onboarding plan, a buddy or a first-week schedule.
file: skill://onboarding-plan/SKILL.md 515 bytes verified
file: skill://onboarding-plan/references/first-week-checklist.md 306 bytes verified
```

The byte sizes depend on the line endings of your checkout. Add a line to `SKILL.md` and restart the server: the size and the digest change, and the client verifies the new content. A host that approved the old skill asks the user again, because a changed file revokes the approval.

## Verify

You are done when all of these hold:

- `tools/list` returns the four directory tools on both servers, with `readOnlyHint` on the two query tools, plus the tools of steps 7 to 9.
- The Python client prints tools, resources, the template and the prompt.
- The agent names Marie Dubois and her three languages, which proves the model called a tool, because the data exists only in the server.
- `feature_client.py` prints the same lines for both servers, and the 8-day request books only after the approval.
- `task_client.py` shows a task handle first and the audit result after `completed`.
- `skills_client.py` lists `onboarding-plan` and verifies both of its files.

## Cleanup

Stop both servers with Ctrl+C. Nothing was created in Azure.

```powershell
Get-NetTCPConnection -LocalPort 47002,47003 -State Listen -ErrorAction SilentlyContinue
```

The command prints nothing once both ports are free.
