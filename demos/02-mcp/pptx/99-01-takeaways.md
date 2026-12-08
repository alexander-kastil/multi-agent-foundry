---
slide: "99-01"
topic: 02-mcp
title: "Takeaways"
subtitle: "What makes a tool server ready for agents"
layout: content
visual-weight: 1/3
visual-type: photo
media-source: nano-banana
media-file: demos/02-mcp/pptx/images/99-01-takeaways.jpg
visual-prompt: >
  ONE single continuous photograph taken with one camera in one moment: no split screen, no diptych, no collage. Three software engineers, two women and a man in their late twenties to mid thirties, modern work-casual, sit in a row at a long light-oak shared bench in a bright engineering studio, each in front of an open laptop, seen from the near end of the bench and slightly to the side so the three line up one behind another with their faces and screens in view. All three laptops show the same softly blurred list of pastel tool rows, because their three agents share one toolbox: the woman at the far end has just released the new version and lifts her hand from the keyboard, and the man and the woman nearer the camera look at the same new mint row that has appeared in the list on their own screens and smile. The laptops show only colour fields and soft rows, with no letters, words or numbers anywhere. Modern, light, bright and friendly: high-key natural daylight, white and light-oak contemporary interior, soft pastel accents in light blue, mint and lavender, green plants, 2020s design. Screens show only soft blurred shapes and colours, never readable UI. 2:3 portrait, people centred in the frame, contemporary editorial photography. Avoid: readable text, logos, watermarks, extra people, dark or moody lighting, vintage or retro decor, grime, clutter.
order: 19
source: demos/02-mcp/readme.md
gamma_prompt: >
  Closing slide titled "Takeaways" with subtitle "What makes a tool server ready for agents" and six
  short bullets. Text on the left half on plain white, the provided photograph of three engineers at a
  long bench whose laptops show the same shared tool list as a side accent on the right half, no text
  over it. Use exactly the
  one image given for this card; do not generate or add any other images, icons or logos.
---

# Takeaways

## Content

- Give each tool **one job**, a verb-and-noun name and described parameters
- Keep a **fallback** for MCP Apps, elicitation, tasks and skills
- Use **Streamable HTTP** for any server a Foundry agent must reach
- Accept only tokens issued for your server, and keep keys in a **project connection**
- Return a **structured fallback** when the backend fails, and tell the agent what it means
- Publish shared tools once in a **toolbox** and promote new versions

## Speaker Notes

This closing slide turns the module into six habits for a tool server that agents depend on.

One job per tool: keep the set small, name tools with a verb and a noun, and describe every parameter. A model chooses worse as the list gets longer.

Fallback: an MCP App view is never the only way to a feature and its text block carries the same facts, a client that cannot ask never receives the elicitation form, and a client that never opted in to tasks gets the normal result from the same tool. A skill's playbook stays reachable another way, such as a prompt.

Streamable HTTP for agents: Foundry Agent Service accepts only a remote MCP endpoint. A stdio server built for a local IDE has to be hosted over HTTP first.

Tokens and keys: a server must accept only tokens issued for it, and a key an agent needs lives in a project connection, never in its code. Prefer Microsoft Entra authentication for production.

Structured fallback: when the backend fails, the tool returns a status and a fallback, and the agent instructions say what the agent may conclude. The tool and the instructions have to agree, or the model fills the gap.

Publish once: a toolbox gives every agent one endpoint, and promoting a new default version changes the tools without a redeployment.
