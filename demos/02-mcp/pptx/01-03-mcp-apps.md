---
slide: "01-03"
topic: 01-mcp-servers
title: "Providing Rich UI using MCP Apps"
subtitle: "A tool, a ui:// resource and one MIME type that must agree"
layout: diagram
visual-weight: 1/2
visual-type: svg
media-source: opus-svg
media-file: demos/02-mcp/pptx/images/01-03-mcp-apps.svg
order: 5
source: demos/02-mcp/01-mcp-servers/readme.md
gamma_prompt: >
  Slide titled "Providing Rich UI using MCP Apps", subtitle "A tool, a ui:// resource and one MIME
  type that must agree". Left half holds four short bullets on the three parts of an MCP App and the
  text fallback. Right half shows the supplied diagram uncropped: an amber HR MCP server on the left
  with the tool show_employee_directory carrying _meta.ui.resourceUri and the resource
  ui://hr/employee-directory.html with text/html;profile=mcp-app, linked to a blue host on the right
  whose sandboxed frame holds the employee table; the tool result arrives as a text block and as
  structuredContent, and the view talks to the host with ui/initialize,
  ui/notifications/tool-result and tools/call. White background, clean sans-serif font, code in a
  monospace font.
---

# Providing Rich UI using MCP Apps

## Content

- The tool declares its view in `_meta.ui.resourceUri`
- A `ui://` resource returns the HTML as `text/html;profile=mcp-app`
- The result carries a **text block** and `structuredContent` for the view
- A view is never the only way to a feature: `submit_time_off` has no `ui`

## Speaker Notes

A tool normally answers with text. An MCP App lets the same tool bring its own view: the host renders a small HTML page in a sandboxed frame inside the conversation, next to the tool result, and the page can sort, filter and call the server's tools itself.

Three parts that must agree: a tool that declares the view in `_meta.ui.resourceUri`, a resource with a `ui://` address that returns the HTML, and the MIME type `text/html;profile=mcp-app`, which tells the host the resource is a view. In C# that is `[McpAppUi]` from `ModelContextProtocol.Extensions.Apps` plus `.WithMcpApps()`; in Python an `Apps` object passed to `MCPServer(..., extensions=[apps])`.

Data twice: `show_employee_directory` returns a short text block for hosts without a view and `structuredContent` for the view. The view sends `ui/initialize`, waits for `ui/notifications/tool-result` and calls `tools/call` to reach the server.

Design rules: a view is never the only way to reach a feature, and the text block carries the same facts as the view. Claude, Microsoft 365 Copilot and VS Code with GitHub Copilot render these views; Claude Code shows only the text. In the demo, `feature_client.py` prints `4 employees: Marie Dubois, Carlos Gomez, Anna Huber, Luca Rossi.` and the `structuredContent` keys against both servers.
