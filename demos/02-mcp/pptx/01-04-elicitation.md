---
slide: "01-04"
topic: 01-mcp-servers
title: "Human in the loop with elicitation"
subtitle: "submit_time_off asks for an approval above five days"
layout: diagram
visual-weight: 1/2
visual-type: svg
media-source: opus-svg
media-file: demos/02-mcp/pptx/images/01-04-elicitation.svg
order: 6
source: demos/02-mcp/01-mcp-servers/demo-mcp-servers.md
gamma_prompt: >
  Slide titled "Human in the loop with elicitation", subtitle "submit_time_off asks for an approval
  above five days". Left half holds four short bullets on the form, the three answers and the
  fallback. Right half shows the supplied sequence diagram uncropped: lifelines for the user, the
  client feature_client.py and the HR MCP server's submit_time_off; three runs from the demo, 3 days
  booked at once as T-0001, 8 days with an amber elicitation form with the fields reason and approve
  answered accept and booked as T-0002 in green, and 8 days answered decline ending in "Nothing
  booked". White background, clean sans-serif font, code in a monospace font.
---

# Human in the loop with elicitation

## Content

- More than **five days** pause the call for a manager approval
- The form is a flat JSON Schema: `reason` and `approve`
- Only `accept` with the box ticked books; `decline` and `cancel` book nothing
- A client without form elicitation **never receives** the question

## Speaker Notes

Some calls should not finish without a person. Elicitation lets a tool pause, send a small form to the client and continue with the answer. The form is a flat JSON Schema of strings, numbers, booleans and enums, and the user answers with `accept`, `decline` or `cancel`. Never ask for passwords or keys in a form.

The demo run: `feature_client.py` books 3 days, which never asks and returns T-0001. Then 8 days with an approval, which shows the form with `reason` and `approve` and books T-0002. Then 8 days with a decline, which returns "Nothing booked: the manager did not approve the request." Both servers print the same lines, so the two SDKs send the same form.

Two protocol eras: a client on `2026-07-28` receives an input request as the tool result and calls the same tool again with the answer attached; an older client keeps a session open and the server sends the request on it. The C# helper in `TimeOffTools.cs` handles both, and Python hides the choice behind the `approval_for` resolver.

Fallback and hosts: the client's `elicitation_callback` is what advertises form elicitation; without it the 8-day request books without a question. Claude and Claude Code support elicitation, while Microsoft 365 Copilot and Copilot Studio render MCP Apps but do not yet document it, so a tool must work when the client cannot ask. `open_time_off_form` is the same request as an MCP App form, and it calls `submit_time_off`, so the approval question still appears.
