---
slide: "06-03"
topic: 06-performance-cost
title: "A judged cascade"
subtitle: "A judge decides, then the request escalates once"
layout: diagram
visual-weight: 1/2
visual-type: svg
media-source: opus-svg
media-file: demos/07-evaluation/pptx/images/06-03-judged-cascade.svg
order: 17
source: demos/07-evaluation/06-performance-cost/readme.md
gamma_prompt: >
  Slide titled "A judged cascade", subtitle "A judge decides, then the request escalates once".
  Left: four short bullets. Right, wider: the provided diagram of one request flowing left to right
  into a purple tier 1 draft box, then an amber judge box labelled "score 1 to 5", which splits
  into two exits: a green arrow labelled "3 or higher" to "keep the tier 1 draft", and an arrow
  labelled "below 3" to a purple tier 2 answer box that ends in "ship, no second judgment". Shown
  whole and not cropped. Use exactly the one image given for this card; do not generate or add any
  other images, icons or logos.
---

# A judged cascade

## Content

- The **tier 1** model drafts the answer
- A **judge** rates the draft from 1 to 5; 3 or higher keeps it
- Below 3, the request goes to **tier 2** once, and that answer ships
- At most **two answers and one judgment** per request, never a loop

## Speaker Notes

The quality floor on the routing slide scores an answer with word counts and stock phrases, so it cannot tell a fluent wrong answer from a right one. A judged cascade replaces that score with a model's verdict.

Draft and judge: the tier 1 model drafts, and a judge rates the draft from 1 to 5. That is the scale and the default pass mark of Foundry's built-in LLM-judge evaluators, applied to one live request with a judge prompt. The judge runs on the tier 1 deployment, `gpt-5-mini`, which the same documentation recommends as the judge, so it adds a small call and not a second flagship call.

Escalate once: only a score below `JUDGE_PASS_SCORE = 3` sends the request to tier 2, and the stronger answer ships whatever it scores. The worst case is two answers and one judgment.

Router or cascade: the router decides which model to call before any answer exists, from the text of the prompt. The cascade decides after it has seen the cheap model's answer.

The run: `python main.py cascade` and `dotnet run -- cascade` print one line per request with the judge score, `kept the tier 1 draft` or `escalated to tier 2`, the cost and the time. An escalated request paid for a draft, a judgment and a stronger answer, so the cascade saves money only when most drafts pass.
