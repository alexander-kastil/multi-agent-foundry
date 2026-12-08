---
slide: "00-01"
topic: 02-mcp
title: "MCP servers for Foundry agents"
subtitle: "From the first line of code to a hosted, secured and shared endpoint"
layout: title-only
visual-weight: 1/2
visual-type: photo
media-source: nano-banana
media-file: demos/02-mcp/pptx/images/00-01-mcp-for-agents.jpg
visual-prompt: >
  ONE single continuous photograph taken with one camera in one moment: no split screen, no diptych, no collage. Two software engineers, a woman and a man around thirty, modern work-casual, sit side by side at a wide light-oak pair-programming desk in a bright modern engineering studio, each with a keyboard, facing one large plain white monitor with no logo on it that is turned three-quarters toward the camera. She has just asked their agent about a member of the restaurant team, and the answer has come back from the HR directory server they are building: the monitor shows a softly blurred chat whose newest answer is a staff profile card with a small round avatar and a few faint grey lines. He leans back in his chair and smiles while she keeps one hand on her keyboard and turns to him, pleased. The monitor shows only colour fields, soft shapes and faint grey lines, with no letters, words or numbers anywhere. Modern, light, bright and friendly: high-key natural daylight, white and light-oak contemporary interior, soft pastel accents in light blue, mint and lavender, green plants, 2020s design. Screens show only soft blurred shapes and colours, never readable UI. 2:3 portrait, people centred in the frame, contemporary editorial photography. Avoid: readable text, logos, watermarks, extra people, dark or moody lighting, vintage or retro decor, grime, clutter.
order: 1
source: demos/02-mcp/readme.md
gamma_prompt: >
  Title slide "MCP servers for Foundry agents" with subtitle "From the first line of code to a hosted,
  secured and shared endpoint" and three short bullets about building and debugging servers,
  protecting and hosting them, and hardening and publishing them. Text on the left half on plain white,
  the provided photograph of two engineers at a pair-programming desk reading the HR server's answer
  on one large monitor as a side accent on the right half, no text over it. Use exactly the one image given for this card; do not
  generate or add any other images, icons or logos.
---

# MCP servers for Foundry agents

## Content

- **Build and debug** servers in C# and Python with the MCP Inspector
- **Protect** them with Microsoft Entra ID and **host** them on Azure Functions
- **Harden** them against backend failures and **publish** them once through a Foundry toolbox

## Speaker Notes

This module takes a tool server from the first line of code to a hosted, secured and shared endpoint that Microsoft Foundry agents consume. Every demo is a finished, run-verified project in its topic folder.

Build and debug: the servers are written in C# on `ModelContextProtocol` 2.4.1 and in Python on `mcp` 2.3.0. The MCP Inspector shows what they send and receive.

Protect and host: Microsoft Entra ID protects the servers, and Azure Functions hosts them at an endpoint a Foundry agent can reach.

Harden and publish: retry, a circuit breaker and a fallback keep a tool honest during an outage. A Foundry toolbox then publishes the tools once for every agent.
