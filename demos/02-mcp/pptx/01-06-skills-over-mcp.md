---
slide: "01-06"
topic: 01-mcp-servers
title: "Skills over MCP"
subtitle: "Playbooks served with the tools they describe"
layout: diagram
visual-weight: 1/2
visual-type: svg
media-source: opus-svg
media-file: demos/02-mcp/pptx/images/01-06-skills-over-mcp.svg
order: 8
source: demos/02-mcp/01-mcp-servers/readme.md
gamma_prompt: >
  Slide titled "Skills over MCP", subtitle "Playbooks served with the tools they describe". Left
  half holds four short bullets on the skill folder, discovery, loading and verification. Right half
  shows the supplied diagram uncropped: on the left the amber C# HR MCP server with the folder
  Skills/onboarding-plan holding SKILL.md and references/first-week-checklist.md; on the right a
  blue host with the model; three numbered steps between them, skills/list returning name,
  description and a file manifest, resources/read of skill://onboarding-plan/SKILL.md when a task
  matches, and a green check of size and SHA-256 against the manifest. White background, clean
  sans-serif font, code in a monospace font.
---

# Skills over MCP

## Content

- A skill is a folder with a `SKILL.md` that says how to do a job well
- `skills/list` returns `name`, `description` and a **file manifest**
- The host reads `skill://<name>/SKILL.md` only when a task matches
- Every file is checked against its **size and SHA-256 digest**

## Speaker Notes

Tools say what a server can do; they do not say how to do a job well. A skill is a folder with a `SKILL.md` file and optional supporting files: which tools to call in which order, which policy to read, what the result should look like. Skills over MCP lets the server publish those folders, so a playbook ships with the tools it describes and stays current after every server update.

Three steps: `skills/list` returns every skill with its frontmatter and a manifest of its files. The host shows the model only the name and description, and reads `SKILL.md` through `resources/read` when a task needs it. Every file is addressed as `skill://<name>/...`, and the host checks its size and SHA-256 digest before it uses the content.

The HR server ships `onboarding-plan`: call `list_employees` for a buddy, read `hr://policy/remote-work` and follow `references/first-week-checklist.md`. The `onboarding_plan` prompt covers the same job, but a user picks the prompt, while the model loads the skill on its own when the task matches the description.

In C#: the experimental `ModelContextProtocol.Extensions.Skills` package. `McpServerSkillPackage.CreateFromSubdirectories` reads the folders at startup and `WithSkillPackages` turns on `skills/list` and `skills/get`, so a changed skill needs a restart. The Python `mcp` 2.3.0 SDK has no Skills support, so `skills_client.py` is plain `httpx`: it lists the skill, reads both files and prints `verified` for each.

Hosts: Claude and Claude Code load these skills as a public beta. A changed file revokes an approval, so the host asks the user again. Both sides must support the extension, so keep the playbook reachable another way, such as the prompt.
