import asyncio
import sys

from agent_framework import AgentExecutorResponse
from agent_framework.orchestrations import ConcurrentBuilder

from agents import make_agent

BRIEF = "Announce that our expense app now supports receipt scanning from the phone camera. Scanning is available on iOS and Android, and expenses under 50 EUR are approved automatically."
MAX_REVISIONS = 2


async def main() -> None:
    writer = make_agent("writer", "You write a three sentence product announcement from the brief. When you receive feedback, reply with the revised announcement only.")
    critics = [
        make_agent("facts", "You check the announcement against the brief. Reply APPROVED if every claim is in the brief, otherwise one sentence naming the unsupported claim."),
        make_agent("tone", "You check that the announcement is friendly and free of hype. Reply APPROVED if it is, otherwise one sentence naming what to change."),
        make_agent("clarity", "You check that the announcement says what changed and what the reader should do. Reply APPROVED if it does, otherwise one sentence naming what is missing."),
    ]

    async def collect(results: list[AgentExecutorResponse]) -> dict:
        verdicts = {r.executor_id: r.agent_response.text.strip() for r in results}
        return {"approved": all(v.startswith("APPROVED") for v in verdicts.values()), "verdicts": verdicts}

    panel = ConcurrentBuilder(name="critic_panel", participants=critics).with_aggregator(collect).build()

    draft = (await writer.run(BRIEF)).text
    for round_number in range(MAX_REVISIONS + 1):
        print(f"draft {round_number}: {draft}")
        review = (await panel.run(draft)).get_outputs()[0]
        for name, verdict in review["verdicts"].items():
            print(f"  [{name}] {verdict}")
        if review["approved"]:
            print("approved")
            return
        if round_number == MAX_REVISIONS:
            print(f"stopped after {MAX_REVISIONS} revisions without approval")
            return
        feedback = "\n".join(f"{name}: {verdict}" for name, verdict in review["verdicts"].items() if not verdict.startswith("APPROVED"))
        draft = (await writer.run(f"Brief: {BRIEF}\n\nDraft: {draft}\n\nFeedback:\n{feedback}")).text


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    asyncio.run(main())
