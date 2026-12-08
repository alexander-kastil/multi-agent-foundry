import asyncio
import sys

from mcp import Client
from mcp.types import ElicitResult

decision = {"action": "accept"}


async def ask(context, params):
    print("elicitation:", params.message)
    print("fields:", list(params.requested_schema["properties"]))
    if decision["action"] == "accept":
        return ElicitResult(action="accept", content={"reason": "Winter closure of the kitchen", "approve": True})
    return ElicitResult(action=decision["action"])


async def main(url):
    async with Client(url, elicitation_callback=ask) as client:
        tools = await client.list_tools()
        for tool in tools.tools:
            ui = (tool.meta or {}).get("ui")
            if ui:
                print("app tool:", tool.name, ui["resourceUri"], ui["visibility"])

        resources = await client.list_resources()
        print("views:", [(str(r.uri), r.mime_type) for r in resources.resources if str(r.uri).startswith("ui://")])

        directory = await client.call_tool("show_employee_directory")
        print("show_employee_directory:", directory.content[0].text)
        print("structuredContent keys:", list(directory.structured_content["employees"][0]))

        schema = next(t for t in tools.tools if t.name == "submit_time_off").input_schema["properties"]
        start = "startDate" if "startDate" in schema else "start_date"
        email = "anna.huber@restaurant.com"

        short = await client.call_tool("submit_time_off", {"email": email, start: "2026-12-21", "days": 3})
        print("3 days:", short.content[0].text)

        accepted = await client.call_tool("submit_time_off", {"email": email, start: "2026-12-21", "days": 8})
        print("8 days, accepted:", accepted.content[0].text)

        decision["action"] = "decline"
        declined = await client.call_tool("submit_time_off", {"email": email, start: "2026-12-21", "days": 8})
        print("8 days, declined:", declined.content[0].text)


if __name__ == "__main__":
    asyncio.run(main(sys.argv[1] if len(sys.argv) > 1 else "http://127.0.0.1:47003/mcp"))
