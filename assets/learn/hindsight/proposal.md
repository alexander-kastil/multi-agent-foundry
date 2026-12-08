# Hindsight proposal

## tasks/lessons.md

1. Kind: superseded
   Current: Class demo agents run their demos against the lab Foundry project and create what the demos need; the global "live mutations stay on the main thread" rule does not turn a class build into compile-only. Run-verify first is the create-class default, and the owner set no Azure limits.
   Proposed: Class demo agents run their demos against the class Foundry project and create what the demos need; the global "live mutations stay on the main thread" rule does not turn a class build into compile-only. Run-verify first is the create-class default, but the class Foundry resource is provisioned only on demand and deleted after each run (owner, 2026-12-05: "Yes ... but only on demand"; "And with cleanup after the run").
   Evidence: e9b32d55, 2026-12-05 22:22:21, owner: "Yes ... but only on demand" (answering the question whether the missing class resource group should be provisioned again); tool result 22:01 shows rg-pro-code-agents not found on the subscription, so the "no Azure limits" sentence no longer holds.
