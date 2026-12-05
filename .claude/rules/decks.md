---
paths:
  - "demos/*/pptx/**"
  - "demos/pptx/**"
---

# Decks

Facts for the global create-pptx skill (`references/gamma-deck.md`) and the `/create-repo-pptx` command. The json block is the input of `scripts/repo_decks.py`; keep it in step with the lists below.

```json
{
  "modules": "demos/*/pptx",
  "portraits": "demos/pptx/portraits.json",
  "footer": "Multi-Agent Solutions with Microsoft Foundry & Microsoft Agent Framework",
  "gammaTemplate": "g_dnrfhnxxzj9ligv",
  "themeId": "idege54tfobdv2k",
  "rawBase": "https://raw.githubusercontent.com/alexander-kastil/multi-agent-foundry/master",
  "deliverTo": "E:/Onedrive/OneDrive - Integrations IT Solutions/Classes/pro-code-agents"
}
```

## Photos

- Audience: software architects and engineers for agentic AI solutions, and AI pro-code developers (`demos/readme.md`).
- Business case: no single running company. Each demo carries its own scenario as its topic readme states it (Contoso Outdoor hut desk and trek planning in module 4, Northwind Traders invoices in module 5, Contoso Portal release notes and the Contoso support desk in module 6, Northwind Health in module 8). People, roles, documents and sites come from the module and topic readmes, nothing else; where a readme names no scenario, the engineers build and run that topic's agent.
- Never shown: readable code, UI or text on any screen, product or vendor logos, abstract metaphors.
- Module-slide portraits: `demos/pptx/portraits.json`.

## Build

- Footer: `Multi-Agent Solutions with Microsoft Foundry & Microsoft Agent Framework` (the class readme title, `demos/readme.md`).
- Gamma template: Professsional Process Review, `g_dnrfhnxxzj9ligv`. Theme: Integrations House, `idege54tfobdv2k`, for `generate` only: `generate_from_template` refuses a saved theme, so template calls pass no `themeId`.
- Raw image base: `https://raw.githubusercontent.com/alexander-kastil/multi-agent-foundry/master`. The repo is public.

## Delivery

- Class OneDrive folder: `E:\Onedrive\OneDrive - Integrations IT Solutions\Classes\pro-code-agents`. The first `deliver` creates it.
- The OneDrive copy is the owner's working copy: `cmp` before overwriting a deck already there.
