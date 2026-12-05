---
slide: "00-01"
topic: 06-hosting
title: "Hosting, Durable Agents & Protocols"
subtitle: "Where an agent runs, what wakes it and how others reach it"
layout: title-only
visual-weight: bg
visual-type: photo
media-source: nano-banana
media-file: demos/06-hosting/pptx/images/00-01-hosting-protocols.jpg
visual-prompt: >
  ONE single continuous photograph taken with one camera in one moment: no split screen, no diptych, no
  collage. First thing on a weekday morning on a bright, still quiet engineering floor, a software engineer,
  a woman in her early thirties, still in a light coat with a bag over her shoulder, stops beside her
  colleague's light-oak desk and reads on her phone the support desk digest that their scheduled agent wrote
  before anyone came in; her colleague, a man around thirty in modern work-casual clothes, looks up from his
  chair with a coffee cup in his hand and smiles at her. The phone screen shows only a white card with three
  soft grey bars, with no letters, words or numbers anywhere. Both people centred in the frame, upper bodies
  fully visible, tall windows with clear morning daylight and a green plant behind them. Modern, light,
  bright and friendly: high-key natural daylight, white and light-oak contemporary interior, soft pastel
  accents in light blue, mint and lavender, green plants, 2020s design. Screens show only soft blurred
  shapes and colours, never readable UI. 2:3 portrait, contemporary editorial photography. Avoid: readable
  text, logos, watermarks, extra people, dark or moody lighting, vintage or retro decor, grime, clutter.
order: 1
source: demos/06-hosting/readme.md
gamma_prompt: >
  Title slide "Hosting, Durable Agents & Protocols" with subtitle "Where an agent runs, what wakes it and how
  others reach it". Side-accent layout: title, subtitle and bullets on the left half on plain white, the
  provided portrait photograph of an engineer arriving in the morning and reading the support digest on her
  phone filling the right side, no text over the photo. Use exactly the one image given for this card; do not generate or add any other images, icons or
  logos.
---

# Hosting, Durable Agents & Protocols

## Content

- **Foundry runs it**: hosted agents with their own Entra identity, routines and the `azd ai agent` loop
- **You run it**: durable agents on Azure Functions and self-hosted endpoints in ASP.NET Core and FastAPI
- **Others reach it**: other agents over **A2A**, people at a screen over **AG-UI**

## Speaker Notes

An agent that works in a notebook is not yet a service. This module answers where it runs, which identity it runs as, what wakes it up, how it survives a restart and how other agents and web front ends talk to it.

Foundry runs it: hosted agents get a dedicated Entra identity, routines start an agent on a timer, a schedule or a GitHub event, and `azd ai agent` ships and monitors them.

You run it: durable agents on Azure Functions and the Durable Task Scheduler keep their state outside the process. Self-hosted endpoints in ASP.NET Core and FastAPI put the agent inside a server you already operate.

Others reach it: A2A connects agents to each other, from one agent card to a whole network. AG-UI and CopilotKit connect an agent to a person in the browser.
