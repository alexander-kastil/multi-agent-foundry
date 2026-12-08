# Changelog

## 2026-12-08

### Added

- Critic pattern on the orchestration patterns topic, with its slide: several read-only reviewers check a draft in parallel.
- Judged cascade on the performance and cost topic, with its slide: a cheap model drafts, a judge decides, and the request escalates when needed.
- Module 2 topics with their slides: MCP Apps for a rich UI, Elicitation, MCP Tasks, and Skills over MCP.

### Changed

- The Magentic demo is updated to the current Microsoft Learn guidance.
- The MCP servers topic links the MCP Apps interactive data visualization article on integrations.at.
- Module 2 in `demos/readme.md` lists the MCP topics, including the new ones.

## 2026-12-06

### Added

- Class Builder footer at the end of `readme.md`: banner, the four facts in one 2x2 panel, Learning and Solutions links and a Send a request button, with its images in `_images/`.

### Changed

- The class description in `demos/readme.md` is rewritten as one story: a four-day hands-on masterclass of 56 topics in depth, each a runnable demo in Python and C#, answering the questions the Microsoft exam AI-500 does not ask, then the path through the modules from the first model call to a governed production service. The integrations.at class page carries the same text.

## 2026-12-05

### Added

- Agenda update proposal (`assets/agenda-update/proposal.md`) and the update plan at the top of `tasks/todo.md`.

### Changed

- All 27 Python projects move to Agent Framework 1.26; the four projects that pinned `mcp==1.30.0`, which blocks Agent Framework 1.23 and later, move to mcp 2.3.0, and the version lines in the guides follow.
- The C# projects move to the C# MCP SDK 2.4.1 (ModelContextProtocol 2.4.1).
- The portal workflow migration file is reworded, because portal workflows retired on 2026-12-01.

### Fixed

- The Enterprise A2A title matches between `demos/readme.md` and the topic, including its demo guide link.

## 2026-10-30

- The module plan and the Agent Framework module readme name `microsoft-agents:foundry-expert`, `microsoft-agents:maf-expert` and the `maf-agents` and `foundry-agents` slash commands.
