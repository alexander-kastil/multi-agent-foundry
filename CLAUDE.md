# CLAUDE.md

Multi-Agent Solutions with Microsoft Foundry & Microsoft Agent Framework: a 4-day hands-on class for software architects, engineers and pro-code developers who build, orchestrate and operate agentic applications, with every topic taught as a runnable demo in Python and C#.

Author with the global `create-class` skill, build slides with the global `create-pptx` skill, and run the `brand-voice-code` skill after writing or editing a readme or guide.

## Layout

```text
demos/readme.md                      class readme: Duration, Audience, Prerequisites, Modules, Schedule
demos/NN-<module>/readme.md          module readme, 8 modules from 01-foundry-essentials to 08-governance
demos/NN-<module>/NN-<topic>/        readme.md (teaching), demo-<slug>.md, <slug>-py/ and <slug>-cs/,
                                     provision.azcli and deprovision.azcli where the demo needs Azure resources
demos/NN-<module>/pptx/              slide specs NN-MM-<slug>.md, images/, topics.json, NN-<module>.pptx and .pdf
demos/pptx/                          portraits.json
labs/readme.md                       lab index
labs/NN-<area>/                      readme.md and the labs: lab-NN/ with instructions.md and labfiles/, or topic folders
src/                                 standalone runnable projects the modules reference
infra/                               main.bicep and get-keys.sh
setup/                               student accounts, agent permissions and install
tasks/                               todo.md, lessons.md
```

Module and topic numbers are two-digit, gapless, in teaching order; do not reorganize them. A topic title is identical in the `demos/readme.md` bullet, the topic H1 and the module Topics table.

## Brand Voice

Every `readme.md` and guide under `demos/` and `labs/` follows `.claude/skills/brand-voice-code/references/rules.md`. Check a file against it after writing or significantly editing it.

## Harness

Orchestration runs in the installed plugins and the house rules in `~/.claude/CLAUDE.md` apply as they stand; this file repeats neither.

## Hard Rules

- Internal links are relative; anchors use `#heading-name`.
- Code fences declare a language (`bash`, `python`, `json`, ...).
- If a quality check fails, fix the underlying issue; never bypass with `--no-verify`.
- Write clean code with no noise: no inline comments, no explanatory remarks, no placeholder notes.
- No error handling in scripts unless explicitly requested.

## Working Method

- **Plan first** for anything non-trivial (3+ steps or an architectural decision): write it to `tasks/todo.md`, check in, then track progress there.
- **Verify before reporting done.** Run the check, show the command and its output. A claim is not a receipt.
- **Review `tasks/lessons.md`** at session start; `claude-learn`'s `instruction-audit` gate prunes it and this file.
- **Simplicity first**: minimal diff, root causes over patches, no rewrite to fix a typo.
- **Tutorial over library**: clear explanations and copy-paste examples over reusable abstractions.
