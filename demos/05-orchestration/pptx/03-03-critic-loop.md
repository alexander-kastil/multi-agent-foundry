---
slide: "03-03"
topic: 03-orchestration-patterns
title: "Parallel critics with a revision cap"
subtitle: "A concurrent panel checks the draft, a plain loop stops at the cap"
layout: diagram
visual-weight: 1/2
visual-type: svg
media-source: opus-svg
media-file: demos/05-orchestration/pptx/images/03-03-critic-loop.svg
order: 9
source: demos/05-orchestration/03-orchestration-patterns/readme.md
gamma_prompt: >
  Slide titled "Parallel critics with a revision cap", subtitle "A concurrent panel checks the
  draft, a plain loop stops at the cap". Left half holds four short bullets about the critic loop.
  Right half shows the supplied diagram uncropped: a purple writer box produces a draft that fans
  out to three purple read-only critics side by side, facts, tone and clarity, inside one
  ConcurrentBuilder panel; the three replies meet in a collect aggregator that yields one verdict.
  From the verdict, a green arrow labelled "all APPROVED" leads to "approved", an amber arrow
  labelled "feedback" loops back to the writer, and a grey exit labelled "MAX_REVISIONS = 2" leads
  to "stopped without approval". White background, clean minimal style.
---

# Parallel critics with a revision cap

## Content

- A **writer** drafts; three read-only critics, `facts`, `tone` and `clarity`, check the draft in parallel
- Each critic answers `APPROVED` or one sentence naming the problem
- A custom aggregator on **ConcurrentBuilder** reduces the replies to one verdict
- A plain loop sends the feedback back and stops at `MAX_REVISIONS = 2`

## Speaker Notes

The Azure Architecture Center calls this a maker-checker loop: one agent makes something, checkers evaluate it against defined criteria and push it back with specific feedback until they approve or an iteration limit is reached. Plan for the cap: define what happens when it is hit, for example escalate to a person or return the best draft with a quality warning.

Two builders you know: a concurrent panel of read-only critics with no tools checks the same draft, and a custom aggregator, `collect`, reduces their replies to one verdict. An ordinary loop around the panel sends the feedback back to the writer.

One criterion per critic: `facts` checks the draft against the brief, `tone` checks for hype and `clarity` checks that the reader learns what changed and what to do. Because each answers `APPROVED` or one sentence, the pass or fail decision is consistent.

Bounded cost: wall-clock time per round is the slowest critic, and the cap bounds the total at one draft plus `MAX_REVISIONS` revisions and their panels. The run ends with `approved` once all three agree, or with `stopped after 2 revisions without approval`.

In both languages: `critic_loop.py` builds the panel with `ConcurrentBuilder(...).with_aggregator(collect)`, and the C# demo is a `for` loop around `AgentWorkflowBuilder.BuildConcurrent`. Agent Framework also ships `AgentLoopMiddleware` in Python and `LoopAgent` in C# with `max_iterations` as the bound; both are experimental, so the demo keeps the loop in plain code.
