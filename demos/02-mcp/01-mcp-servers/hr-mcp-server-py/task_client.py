import json
import sys
import time

import httpx

url = sys.argv[1] if len(sys.argv) > 1 else "http://localhost:47002/mcp"
meta = {
    "io.modelcontextprotocol/protocolVersion": "2026-07-28",
    "io.modelcontextprotocol/clientInfo": {"name": "task-client", "version": "1.0.0"},
    "io.modelcontextprotocol/clientCapabilities": {"extensions": {"io.modelcontextprotocol/tasks": {}}},
}


def rpc(client, request_id, method, params, name):
    headers = {
        "Accept": "application/json, text/event-stream",
        "Mcp-Method": method,
        "Mcp-Name": name,
        "MCP-Protocol-Version": "2026-07-28",
    }
    body = {"jsonrpc": "2.0", "id": request_id, "method": method, "params": {**params, "_meta": meta}}
    text = client.post(url, headers=headers, json=body, timeout=60).text
    data = [line[5:].strip() for line in text.splitlines() if line.startswith("data:")]
    return json.loads(data[-1] if data else text)["result"]


with httpx.Client() as client:
    task = rpc(client, 1, "tools/call", {"name": "run_profile_audit", "arguments": {}}, "run_profile_audit")
    print("tools/call:", task["resultType"], task["status"], task["taskId"])
    while True:
        state = rpc(client, 2, "tasks/get", {"taskId": task["taskId"]}, task["taskId"])
        print("tasks/get:", state["status"], state.get("statusMessage"))
        if state["status"] != "working":
            break
        time.sleep(2)
    print("result:", state["result"]["content"][0]["text"])
