---
slide: "01-05"
topic: 01-mcp-servers
title: "Long-running tool calls with MCP Tasks"
subtitle: "A task handle at once, then tasks/get until completed"
layout: diagram
visual-weight: 1/2
visual-type: svg
media-source: opus-svg
media-file: demos/02-mcp/pptx/images/01-05-mcp-tasks.svg
order: 7
source: demos/02-mcp/01-mcp-servers/demo-mcp-servers.md
gamma_prompt: >
  Slide titled "Long-running tool calls with MCP Tasks", subtitle "A task handle at once, then
  tasks/get until completed". Left half holds four short bullets on opting in, the handle, polling
  and the task store. Right half shows the supplied sequence diagram uncropped: lifelines for
  task_client.py and the C# HR MCP server with HrTaskStore; a tools/call for run_profile_audit with
  the Tasks extension in _meta returns "task working" at once, then tasks/get calls answer "checked 1
  of 4" to "checked 4 of 4" in amber, and the last one returns completed with the result in green.
  A small grey note beside it shows the Inspector without the extension waiting for the plain result.
  White background, clean sans-serif font, code in a monospace font.
---

# Long-running tool calls with MCP Tasks

## Content

- The client opts in with `io.modelcontextprotocol/tasks`
- `run_profile_audit` returns a **task handle** at once and keeps working
- The client polls `tasks/get` until `completed`, `failed` or `cancelled`
- A client that never opted in gets the **normal result** from the same tool

## Speaker Notes

A tool call is built to answer within seconds. An audit that runs for minutes hits client and proxy timeouts, and a start tool plus a status tool costs the model a turn for every check. MCP Tasks replace that pair: the server returns a task handle at once, finishes the work in the background, and the client polls with `tasks/get`.

Opt-in on both sides: the client declares the Tasks extension, and the server decides per call. In C#, `WithTasks` registers `HrTaskStore`, and `TaskMode` returns `Optional` only for `run_profile_audit`. Inside the tool, `taskStore.SetStatusMessage` reports the progress; the tool body does not change for a task.

The demo run: the Inspector does not declare the extension, so its call waits and returns the list. `task_client.py` sends the extension in the request `_meta`, receives `task working` at once, and polls through `checked 1 of 4 employees` to `completed` with the result. The client holds a claim ticket, not an open connection.

Limits: `HrTaskStore` keeps tasks in memory, so a restart loses every task; a production server implements `IMcpTaskStore` over a database. The feature is C#-only, because the Python `mcp` 2.3.0 SDK has no Tasks implementation, so `task_client.py` is plain `httpx` against the C# server. Claude Code in the terminal and Foundry agents in background mode poll tasks.
