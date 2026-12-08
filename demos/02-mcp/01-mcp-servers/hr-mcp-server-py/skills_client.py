import hashlib
import json
import sys

import httpx

url = sys.argv[1] if len(sys.argv) > 1 else "http://localhost:47002/mcp"
meta = {
    "io.modelcontextprotocol/protocolVersion": "2026-07-28",
    "io.modelcontextprotocol/clientInfo": {"name": "skills-client", "version": "1.0.0"},
    "io.modelcontextprotocol/clientCapabilities": {"extensions": {"io.modelcontextprotocol/skills": {}}},
}


def rpc(client, request_id, method, params, name=None):
    headers = {"Accept": "application/json, text/event-stream", "Mcp-Method": method, "MCP-Protocol-Version": "2026-07-28"}
    if name:
        headers["Mcp-Name"] = name
    body = {"jsonrpc": "2.0", "id": request_id, "method": method, "params": {**params, "_meta": meta}}
    text = client.post(url, headers=headers, json=body, timeout=60).text
    data = [line[5:].strip() for line in text.splitlines() if line.startswith("data:")]
    return json.loads(data[-1] if data else text)["result"]


with httpx.Client() as client:
    listing = rpc(client, 1, "skills/list", {})
    for skill in listing["skills"]:
        print("skill:", skill["uri"], "|", skill["frontmatter"]["name"])
        print("description:", skill["frontmatter"]["description"])
    skill = rpc(client, 2, "skills/get", {"uri": listing["skills"][0]["uri"]}, listing["skills"][0]["uri"])["skill"]
    for file in skill["resources"]:
        read = rpc(client, 3, "resources/read", {"uri": file["uri"]}, file["uri"])
        content = read["contents"][0]["text"].encode("utf-8")
        digest = "sha256:" + hashlib.sha256(content).hexdigest()
        print("file:", file["uri"], file["size"], "bytes", "verified" if digest == file["digest"] and len(content) == file["size"] else "MISMATCH")
