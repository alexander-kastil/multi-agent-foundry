# Agenda update proposal: MCP gaps, Work IQ, toolboxes and routines

Date 2026-12-05. Basis: the owner's request (AI-500 left unanswered, three integrations.at MCP articles, dreso MCP and Work IQ patterns, toolboxes, routines) and the fact and news files under `D:\claude-scratch\mcp-agenda-update\`. Nothing under `demos/` or `labs/` is changed by this proposal.

Fixed inputs: topic numbers are not reorganized (CLAUDE.md), so new topics are appended. Work IQ is in scope by the owner's request; Copilot Studio, Teams and the M365 Agents SDK stay out (tasks/lessons.md), so the dreso Copilot Studio wizard, catalog and connection-manager patterns are not ported. The old name "Azure AI Foundry" is measured only as a rival wording and is never written in content.

## 1. Search validation

DataForSEO Ads volume, run 2026-12-05: 5 requests, 67 phrases, 335 rows, USD 0.45 (the approved ceiling), 0 failed. Markets DE/de, AT/de, CH/de decide; US/en and GB/en are secondary. Figures are monthly searches; 10 is the lowest bucket Google reports, blank means no data. Raw answer: `D:\claude-scratch\mcp-agenda-update\seo\vol.json`.

| Phrase | DE | AT | CH | US | GB | Delta |
| --- | --- | --- | --- | --- | --- | --- |
| work iq | 590 | 90 | 140 | 2,400 | 590 | N4 |
| microsoft work iq | 110 | 20 | 20 | 480 | 110 | N4 |
| work iq mcp | 40 | 10 | 10 | 140 | 30 | N4 |
| mcp apps | 720 | 70 | 110 | 3,600 | 720 | N5 |
| mcp ui | 320 | 30 | 50 | 1,300 | 260 | N5 |
| mcp elicitation | 90 | 10 | 20 | 480 | 70 | N1 |
| mcp tasks | 30 | 10 | 10 | 210 | 30 | N2 |
| azure api management mcp, apim mcp server, logic apps mcp server, azure functions mcp server | 10 | 10 | 10 | 10 to 20 | 10 | N3 |
| foundry toolbox | 10 | 10 | 10 | 30 | 10 | E1 |
| foundry routines | 10 | 10 | 10 | 10 | 10 | E4 |
| foundry tool search, foundry toolbox mcp, foundry agent routines | none | none | none | none | none | E1, E4 |
| ai-500 | 40 | 10 | 10 | 110 | 70 | context |
| mcp security | 70 | 10 | 20 | 480 | 70 | context |
| microsoft agent framework | 1,000 | 170 | 210 | 4,400 | 880 | context |
| microsoft foundry | 1,900 | 260 | 480 | 8,100 | 1,900 | context |
| azure ai foundry (old name) | 1,600 | 210 | 320 | 8,100 | 1,300 | never used |
| model context protocol | 2,400 | 260 | 390 | 12,100 | 2,400 | context |
| mcp server erstellen | 110 | 10 | 10 | 10 | 10 | context |

Reading: "mcp apps" has two meanings (apps that use MCP, and the `ui://` extension), so its figure overstates the extension. "mcp ui" is the narrower phrase. Everything about toolboxes, routines, APIM and Logic Apps hosting sits at the floor bucket: the offer is not searched by name, which is no verdict on demand (dataforseo leaf, "An offer nobody searches by name"), so those topics are kept on the AI-500 bullet and the owner's request, not on volume. Phrases with "no data" are reported as not measured as a phrase.

## 2. Verdicts

| ID | Topic | Verdict | Why |
| --- | --- | --- | --- |
| N4 | Work IQ: Microsoft 365 Context for Agents | keep, standard | Highest measured demand of the new topics in DACH and the US ("work iq" 590 DE, 140 CH, 2,400 US); owner's request; MCP path GA |
| N5 | MCP Apps: Interactive UI Views (retitled from "Interactive Tool Views" so the title carries both searched phrases) | keep, optional | Demand is the highest of the MCP trio (3,600 US, 720 DE) but every documented rendering host (M365 Copilot, Copilot Studio, Claude) is outside the class stack; promote to standard only if phase B of the build verifies a render host in VS Code or MCP Inspector |
| N1 | MCP Elicitation: Human Input Mid-Call | keep, standard | 480 US, 90 DE, 20 CH; AI-500 human-in-the-loop bullet; Agent Framework has no elicitation surface, taught as a stated limit |
| N2 | MCP Tasks: Long-Running Tool Calls | keep, standard | 210 US, 30 DE is small; kept for the AI-500 bullets on scaling, batching and task duration and for Foundry's 100 s call limit |
| N3 | MCP on API Management & Logic Apps | keep, standard | No measured volume under any phrase; kept because it is a named AI-500 bullet; no other topic covers it |
| N6 | Human Review: Annotate Traces & Build Datasets | keep, standard, volume not measured | AI-500 Evaluate bullet "Design and implement a human review process to evaluate solutions in Foundry"; four Foundry features documented on Learn (all preview); no phrase was in the approved 67-term run and a second round needs a new go |
| E1 | Foundry Toolbox (extended) | keep | Owner's "toolboxes are missing"; title unchanged |
| E2 | Function Tools, MCP & Approvals (extended) | keep | Approval policy surface; "mcp tool approval" has no data; AI-500 approval bullet |
| E3 | Checkpointing & Human-in-the-Loop Requests (extended) | keep | Ties N1 to existing HITL; "human in the loop mcp" at floor |
| E4 | Foundry Routines (extended) | keep | Owner's "routines"; topic exists; title unchanged |

Titles stay in sync across the master TOC bullet, the topic H1 and the module table row (checked by `create-class/scripts/toc-sync.py`; after the Enterprise A2A H1 fix it reports `h1_mismatch=0`).

## 3. Proposed agenda (demos/readme.md format)

Marks `(new)` and `(extended)` are for review only and are dropped when applied. Existing numbers are unchanged.

```markdown
## Module 2: MCP Servers, Security & Hosting

- [MCP Servers: Tools, Resources & Prompts](./02-mcp/01-mcp-servers/)
- [Transports & MCP Inspector Debugging](./02-mcp/02-transports/)
- [MCP Authorization: OAuth 2.1 & PRM](./02-mcp/03-mcp-authorization/)
- [Hosting MCP on Azure Functions](./02-mcp/04-azure-functions/)
- [MCP Resilience: Retry & Circuit Breaker](./02-mcp/05-mcp-resilience/)
- [Foundry Toolbox: Managed MCP Endpoints](./02-mcp/06-foundry-toolbox/) (extended)
- [MCP Elicitation: Human Input Mid-Call](./02-mcp/07-mcp-elicitation/) (new)
- [MCP Tasks: Long-Running Tool Calls](./02-mcp/08-mcp-tasks/) (new)
- [MCP on API Management & Logic Apps](./02-mcp/09-mcp-apim-logic-apps/) (new)
- [MCP Apps: Interactive UI Views](./02-mcp/10-mcp-apps/) (new, optional)

## Module 3: Foundry Agent Service: Tools, Knowledge & Memory

- (topics 01 to 08 unchanged)
- [Work IQ: Microsoft 365 Context for Agents](./03-agent-service/09-work-iq/) (new)

## Module 4: Agent Framework: Agents, Tools & Skills

- [Function Tools, MCP & Approvals](./04-agent-framework/05-tools-approvals/) (extended)

## Module 5: Workflows & Multi-Agent Orchestration

- [Checkpointing & Human-in-the-Loop Requests](./05-orchestration/02-checkpoints-hitl/) (extended)
- [Declarative YAML & Functional Workflows](./05-orchestration/07-declarative-workflows/) (reworded: portal workflows retired 2026-12-01)

## Module 6: Hosting, Durable Agents & Protocols

- [Foundry Routines: Schedules & Event Triggers](./06-hosting/02-routines/) (extended)
- [Enterprise A2A: Registry & Shared State](./06-hosting/07-enterprise-a2a/) (optional; topic H1 aligned to this title)

## Module 7: Evaluation, Observability & Optimization

- (topics 01 to 07 unchanged)
- [Human Review: Annotate Traces & Build Datasets](./07-evaluation/08-human-review/) (new)
```

Modules 1 and 8 are unchanged. Prerequisites gain "Microsoft 365 Copilot licence (Work IQ topic)".

## 4. Schedule (packed by script)

Measured with `pack-schedule.py plan` over the repo, then new and extended topics added at the class rates (new topic 12 min with demo, 14 with two services; extensions +5, +3, +3, +3; N6 12), then `pack-schedule.py pack --start 09:00 --end 16:45 --break-minutes 10 --demo-minutes 3 --days 4`. Result: teaching rises from 705 to 765 minutes (day 1 385, day 2 320 to 380); the class still fits two teaching days, day 2 ends 16:40, so Module 5 does not move (this replaces the 36-minute overflow in the phase A draft, which used the readme's hand-set clock). Days 3 and 4 stay free for labs, which are written only on a customer sale. The packer splits blocks at breaks; the current readme keeps module blocks whole, so the readme table is rebuilt from this output at apply time.

| Day | Clock | Length | Deliverable | Description |
| --- | --- | --- | --- | --- |
| 1 | 09:00 to 10:20 | 1h 20m | [Foundry Essentials for Agent Developers](01-foundry-essentials/readme.md) | Microsoft Foundry: Projects & Resources, Model Deployments & Model Router, Foundry SDK & Microsoft.Extensions.AI, Responses API: Conversations & Streaming, Foundry Toolkit & Foundry MCP Server, Context Engineering: Budgets, Compaction & Caching (6 topics, 6 demos) |
| 1 | 10:20 to 10:35 | 15m | [MCP Servers, Security & Hosting](02-mcp/readme.md) | MCP Servers: Tools, Resources & Prompts (1 topic, 1 demo, 1 optional) |
| 1 | 10:35 to 10:45 | 10m | Break |  |
| 1 | 10:45 to 12:25 | 1h 40m | [MCP Servers, Security & Hosting (continued)](02-mcp/readme.md) | Transports & MCP Inspector Debugging, MCP Authorization: OAuth 2.1 & PRM, Hosting MCP on Azure Functions, MCP Resilience: Retry & Circuit Breaker, Foundry Toolbox: Managed MCP Endpoints, MCP Elicitation: Human Input Mid-Call, MCP Tasks: Long-Running Tool Calls (7 topics, 7 demos) |
| 1 | 12:25 to 13:25 | 1h 00m | Lunch |  |
| 1 | 13:25 to 13:40 | 15m | [MCP Servers, Security & Hosting (continued)](02-mcp/readme.md) | MCP on API Management & Logic Apps (1 topic, 1 demo) |
| 1 | 13:40 to 15:00 | 1h 20m | [Foundry Agent Service: Tools, Knowledge & Memory](03-agent-service/readme.md) | Prompt Agents: Versions & Conversations, Code Interpreter, File & Web Search, Browser Automation & Computer Use, Foundry IQ: Knowledge Bases & Retrieval, Advanced RAG: Hybrid Search & Reranking, Agent Memory: User & Procedural Memory (6 topics, 6 demos) |
| 1 | 15:00 to 15:10 | 10m | Break |  |
| 1 | 15:10 to 15:45 | 35m | [Foundry Agent Service: Tools, Knowledge & Memory (continued)](03-agent-service/readme.md) | Stateful Agentic Loops: Plan & Resume, Voice Agents: Voice Live API, Work IQ: Microsoft 365 Context for Agents (3 topics, 3 demos) |
| 1 | 15:45 to 16:45 | 1h 00m | [Agent Framework: Agents, Tools & Skills](04-agent-framework/readme.md) | Chat Clients: Foundry, OpenAI & Claude, AgentSession: State & Persistence, Context Providers & Long-Term Memory, Middleware: Agent, Function & Chat, Function Tools, MCP & Approvals (5 topics, 5 demos) |
| 2 | 09:00 to 09:25 | 25m | [Agent Framework: Agents, Tools & Skills (continued)](04-agent-framework/readme.md) | Agent Skills: SKILL.md & Progressive Disclosure, Harness Agent: Plan, Execute & Compaction (2 topics, 2 demos) |
| 2 | 09:25 to 10:35 | 1h 10m | [Workflows & Multi-Agent Orchestration](05-orchestration/readme.md) | Workflows: Executors, Edges & Supersteps, Checkpointing & Human-in-the-Loop Requests, Sequential, Concurrent & Handoff Orchestration, Group Chat & Magentic Orchestration, Task Decomposition: Planner & Waves, Resilient Orchestration: Quorum & Supervisors (6 topics, 6 demos) |
| 2 | 10:35 to 10:45 | 10m | Break |  |
| 2 | 10:45 to 11:00 | 15m | [Workflows & Multi-Agent Orchestration (continued)](05-orchestration/readme.md) | Declarative YAML & Functional Workflows (1 topic, 1 demo) |
| 2 | 11:00 to 12:10 | 1h 10m | [Hosting, Durable Agents & Protocols](06-hosting/readme.md) | Hosted Agents: Containers & Agent Identity, Foundry Routines: Schedules & Event Triggers, azd AI Agent: Deploy & Monitor, Durable Agents: Functions & Task Scheduler, Self-Hosting: ASP.NET Core & Responses (5 topics, 5 demos, 3 optional) |
| 2 | 12:10 to 12:25 | 15m | [Evaluation, Observability & Optimization](07-evaluation/readme.md) | Tracing: OpenTelemetry & Application Insights (1 topic, 1 demo) |
| 2 | 12:25 to 13:25 | 1h 00m | Lunch |  |
| 2 | 13:25 to 14:55 | 1h 30m | [Evaluation, Observability & Optimization (continued)](07-evaluation/readme.md) | Agent Evaluators: Task Adherence & Tools, Evaluation Suites: Judges & Baselines, Continuous Evaluation & AI Red Teaming, Agent Optimizer: Instructions & Tool Tuning, Performance & Cost: Routing & Caching, Incident Response: Replay & Postmortem, Human Review: Annotate Traces & Build Datasets (7 topics, 7 demos) |
| 2 | 14:55 to 15:05 | 10m | Break |  |
| 2 | 15:05 to 16:40 | 1h 35m | [Security, Governance & Delivery](08-governance/readme.md) | Guardrails: Prompt Shields & Intervention Points, Prompt Injection: Layered Defenses, Entra Agent ID: On-Behalf-Of Flows, Zero Trust: Tenant Isolation & Secrets, CI/CD: GitHub Actions Quality Gates, Agent Lifecycle: Versions, Quotas & Retirement, Responsible AI: Fairness Probes & Audit (7 topics, 7 demos) |

## 5. Deltas, evidence and sources

| ID | Gap | Evidence | Demo shape (Python and C#) | Status |
| --- | --- | --- | --- | --- |
| N1 | AI-500 Develop: "Implement human-in-the-loop processes, including approval workflows, overrides, and edge case handling"; 0 class hits | Spec 2026-07-28 elicitation (https://modelcontextprotocol.io/specification/2026-07-28/client/elicitation); https://integrations.at/ai-trends/human-in-the-loop-mit-mcp-elicitation-und-mcp-apps/; Agent Framework issue microsoft/agent-framework#398 closed without a change; https://learn.microsoft.com/copilot/cowork/cowork-elicitation-forms; 480/mo US, 90/mo DE (DataForSEO) | One tool asks form mode (delivery date, confirm) and URL mode (secret); accept, decline, cancel, timeout each logged. C# `ModelContextProtocol` 2.4.1; Python `mcp` 2.x. Host to run in: VS Code or GitHub Copilot, to be verified by the run | Spec stable; Agent Framework support absent |
| N2 | AI-500 "scaling and control of multi-agent spawning, batching, and concurrent execution" and "Optimize task duration"; 0 class hits | https://integrations.at/ai-trends/lange-auftraege-mit-mcp-tasks/; https://learn.microsoft.com/azure/foundry/agents/how-to/tools/model-context-protocol (100 s limit, background mode); python-sdk#2806 and agent-framework#9215 open, #7773 closed; 210/mo US, 30/mo DE | Reorder-check tool returns a task ID: working, input_required, completed, cancel. C#: `ModelContextProtocol.Extensions.Tasks` with Agent Framework .NET polling. Python: `mcp` 2.x has no Tasks runtime, so FastMCP background tasks, stated as a different package. Foundry agent in background mode | Tasks stable in C# SDK 2.0.0; Foundry background mode preview; Python Agent Framework skips Tasks tools |
| N3 | AI-500 "Design and build MCP servers and clients, including Azure Functions, Azure Logic Apps, and Azure API Management"; class hosts on Functions only | https://learn.microsoft.com/azure/api-management/mcp-server-overview; https://learn.microsoft.com/azure/logic-apps/create-model-context-protocol-server-standard; Ignite BRK425 and THR978; floor-bucket volume everywhere | Put the topic 04 Functions server behind APIM with a policy and tool subset; expose a Logic Apps Standard workflow as a tool; `provision.azcli` and `deprovision.azcli`; Python and C# clients against the APIM `/mcp` URL | APIM tier and GA status verified at write time; Logic Apps MCP preview |
| N4 | Owner's request; 0 class hits | https://learn.microsoft.com/microsoft-365/copilot/extensibility/work-iq/mcp/overview; https://learn.microsoft.com/azure/foundry/agents/how-to/tools/work-iq; Ignite BRK302; dreso `work-iq-client` (A2A); 590/mo DE, 2,400/mo US | Prompt agent with an MCP tool on `https://workiq.svc.cloud.microsoft/mcp`, OAuth custom connection, first-call `oauth_consent_request`, one `ask`, one `fetch`; optional A2A step with `A2A-Version: 1.0`. Needs a Microsoft 365 Copilot licence and admin consent for `WorkIQAgent.Ask`; delegated auth only | MCP path GA; `work_iq_preview` and toolbox route preview |
| N5 | Owner's MCP Apps article; 0 class hits | https://integrations.at/ai-trends/mcp-apps-interaktive-views-in-claude/; https://github.com/modelcontextprotocol/ext-apps; C# `ModelContextProtocol.Extensions.Apps`; 3,600/mo US, 720/mo DE | Tool plus `ui://` view with a plain-tool fallback in C#; Python SDK apps docs for the second language; render host to verify | Extension stable in C#; hosts outside the class stack |
| N6 | AI-500 Evaluate: "Design and implement a human review process to evaluate solutions in Foundry"; class has only judge-vs-human calibration in 07/03 | https://learn.microsoft.com/azure/foundry/observability/how-to/trace-annotations; .../log-end-user-feedback; .../human-evaluation; .../human-in-the-loop (and `-annotate`, `-create-datasets`, `-golden-datasets`) | Annotate a real trace (thumbs, free text), log end-user feedback as an OpenTelemetry `gen_ai.evaluation.result` event with `azure-ai-projects` 2.x (Python; C# equivalent checked at write time), turn annotated traces into a dataset with generated rubrics, evaluate with the rubric evaluator | All four features preview; no review-queue feature exists in Foundry |
| E1 | Owner: toolboxes missing. Missing: portal flow, per-tool approvals, skills, tool search, Work IQ and A2A in a toolbox | https://learn.microsoft.com/azure/foundry/agents/concepts/toolbox-overview; .../how-to/tools/toolbox; .../tool-search; .../skills; Ignite THR859 | Portal Tools > Toolboxes > Create toolbox; `require_approval` lists and the `mcp_approval_request` loop; tool search with `additional_search_text`; toolbox skills (MCP Skills extension, replaces the `skill://` wording). Teach "36x fewer tokens at 1,000 tools" only as an Ignite demo figure; the owner screenshot's 94 percent is not on Learn | Toolbox GA pages; skills preview; policy block and monitoring dashboard public preview |
| E2 | Approval policy surface | https://learn.microsoft.com/agent-framework/agents/tools/local-mcp-tools; Agent Framework python-1.25.0 | `approval_mode` dict with `default`, callable policy, FutureWarning; `FoundryToolbox` honoring `_meta.tool_configuration.require_approval`; replaces `require_approval="never"` in toolbox-py | Stable |
| E3 | HITL comparison | https://learn.microsoft.com/agent-framework/workflows/human-in-the-loop | Table: elicitation (server asks user), `request_info` (workflow asks host), approval (client asks before call) | Stable |
| E4 | Owner: routines. Topic exists; missing creator identity, limits, self-scheduling | https://learn.microsoft.com/azure/foundry/agents/concepts/routines; .../how-to/use-routines; .../tools/reminder-tool | Creator vs agent identity (fixed at create); 5 attempts, 30 s, no CMK, five unavailable regions; `reminder_preview` through a toolbox | No preview badge on the pages; .NET still beta |

## 6. Update plan

Order matters: pins first, because every new demo builds on the new package set. Owner-ordered items (messages 4 and 5) are steps 1 and 2.

| Step | Work | Files | Owner | Verified by |
| --- | --- | --- | --- | --- |
| 1 | In progress (owner-ordered). Update the Python pins. Move `mcp==1.30.0` to the mcp 2.x line; `agent-framework` and core 1.22.0 to 1.26.0 (1.23+ requires `mcp>=2.2.0,<3`); `agent-framework-foundry-hosting` to 1.0.0b261112; adapt to the mcp 2.x client lifecycle (`MCPWebsocketTool` and `MCPTaskOptions` are gone, `request_timeout` 30 s). Re-check each version on PyPI at write time | `demos/02-mcp/01-mcp-servers/hr-agent-py`, `05-mcp-resilience/mcp-resilience-py`, `06-foundry-toolbox/toolbox-py` (requirements.txt and code), readmes that quote the pins | `maf-expert` | `pip install` in a fresh venv, `pip check` clean, each demo run against the lab Foundry project, `grep -r "mcp==1.30.0" demos` empty |
| 2 | In progress (owner-ordered). Update the C# pins. `ModelContextProtocol` 2.2.0 to 2.4.1 (hr-mcp-server-cs, transports-cs, mcp-auth-cs, mcp-resilience-cs); `Microsoft.Agents.AI.Foundry.Hosting` to 1.28.0-preview.261106.1; note the .NET 1.28.0 change that declarative MCP creates a client per invocation. Re-check on NuGet | the four 02-mcp C# projects and `toolbox-cs` csproj files | `dotnet-expert` | `dotnet build` and run per demo, grep for old versions empty |
| 3 | Done. Enterprise A2A title: H1 changed to "Enterprise A2A: Registry & Shared State"; the bullet and module table row already matched | `demos/06-hosting/07-enterprise-a2a/readme.md` line 1 | class demo agent (general-purpose with the create-class skills and `brand-voice-code`) | `grep -rn "Enterprise A2A:" demos` shows one title; `toc-sync.py` reports h1_mismatch=0 |
| 4 | State spec 2026-07-28 and the sampling deprecation in the 02-mcp readmes that say "spec not stated" (01, 04, 05, 06) | those four `readme.md` files | class demo agent, facts checked by `maf-expert` | Learn links open; brand voice check |
| 5 | Create N1 and N2: per topic `readme.md`, `demo-<slug>.md`, `<slug>-py/`, `<slug>-cs/`, slide spec `demos/02-mcp/pptx/02-NN-<slug>.md`, SVG | `demos/02-mcp/07-mcp-elicitation/`, `08-mcp-tasks/` | `maf-expert` (SDK code), `dotnet-expert` (C# server and client), class demo agent (guides), `image-producer` (SVG) | `film-producer:guide-run` `run-foundry-demo` per demo, output pasted into Expected result |
| 6 | Create N3 with `provision.azcli` and `deprovision.azcli` in `rg-pro-code-agents`, names prefixed `m2-` | `demos/02-mcp/09-mcp-apim-logic-apps/` | `azure-expert` (resources), `dotnet-expert` and `maf-expert` (clients), class demo agent | Provision, run, deprovision executed; APIM `/mcp` answers `tools/list` |
| 7 | Create N4 | `demos/03-agent-service/09-work-iq/` | `copilot-studio-expert` (Work IQ scope), `foundry-expert` (project connection), class demo agent | Run with a licensed test user; consent flow captured |
| 7b | Create N6 | `demos/07-evaluation/08-human-review/` | `foundry-expert`, class demo agent | Traces annotated in the lab project, dataset and rubric run; portal steps verified live |
| 8 | Create N5 as optional; verify a render host first, otherwise keep it server-side | `demos/02-mcp/10-mcp-apps/` | `dotnet-expert`, class demo agent | `tools/list` and `resources/read` over the protocol; host result stated |
| 9 | Extend E1 to E4; the portal-workflow migration rewording (retired 2026-12-01) is in progress, owner-ordered | `demos/02-mcp/06-foundry-toolbox`, `04-agent-framework/05-tools-approvals`, `05-orchestration/02-checkpoints-hitl`, `05-orchestration/07-declarative-workflows`, `06-hosting/02-routines` | `foundry-expert` (E1, E4, workflows), `maf-expert` (E2, E3), class demo agent | Each changed step re-run; routines .NET pin checked on NuGet first |
| 10 | Apply the agenda: master TOC, module readme tables, prerequisites (Microsoft 365 Copilot licence), schedule rebuilt with `pack-schedule.py pack` from the repo | `demos/readme.md`, `demos/02-mcp/readme.md`, `demos/03-agent-service/readme.md` | class demo agent | `toc-sync.py`, `layout-check.py`, `agenda-clock.py` or `class-time-budget.py` receipt, titles identical in bullet, H1 and table |
| 11 | Rebuild decks for modules 2 to 6 | `demos/NN-<module>/pptx/` | `create-pptx` route | Deck and PDF open; `check_specs.py` clean |
| 12 | Quality gates over every touched file | all of the above | class demo agent | `brand-voice-code`, `fence-lang.py`, `link-check.sh`, `link-rot.sh` |

Every brief forbids `git checkout --`, `restore`, `stash`, `reset`, commit and push, and asks for side effects (Azure resources, packages, processes).

## 7. Open items

- The `.NET` routines pin differs between the class (3.0.0-beta.5) and the news (2.1.0-beta.4): resolved on NuGet in step 9.
- N6 phrases (for example "human evaluation", "foundry trace annotation") were not measured; a second DataForSEO round needs the owner's go.

## Added (outside the owner's words)

N5 as an optional topic, E2 and E3, the packer-based schedule replacing the phase A hand estimate, and the step 4 spec wording are derived from the news files, not from the owner's sentences.
