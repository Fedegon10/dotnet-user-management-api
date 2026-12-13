"""Run against a fresh local API: python3 tests/smoke.py."""
import json
import os
import urllib.request
import urllib.error

BASE = os.getenv("API_URL", "http://localhost:5080") + "/api/users"

def request(method, path="", payload=None):
    data = None if payload is None else json.dumps(payload).encode()
    req = urllib.request.Request(BASE + path, data=data, method=method,
                                 headers={"Content-Type": "application/json"})
    try:
        response = urllib.request.urlopen(req, timeout=10)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        raw = response.read()
        return response.status, json.loads(raw) if raw else None

def expect(method, path, payload, status):
    actual, body = request(method, path, payload)
    assert actual == status, (method, path, actual, body)
    return body

expect("GET", "", None, 200)
expect("POST", "", {"name": "", "email": "bad"}, 400)
expect("POST", "", {"name": "  A  ", "email": "a@example.com"}, 400)
user = expect("POST", "", {"name": "Alice Example", "email": "alice@example.com"}, 201)
path = "/" + str(user["id"])
assert expect("GET", path, None, 200)["name"] == "Alice Example"
assert any(u["id"] == user["id"] for u in expect("GET", "", None, 200))
expect("POST", "", {"name": "Duplicate", "email": "ALICE@example.com"}, 409)
other = expect("POST", "", {"name": "Bob Example", "email": "bob@example.com"}, 201)
expect("PUT", path, {"name": "Alice", "email": "bob@example.com"}, 409)
expect("PUT", path, {"name": "", "email": "invalid"}, 400)
assert expect("PUT", path, {"name": "Alice Updated", "email": "updated@example.com"}, 200)["name"] == "Alice Updated"
expect("DELETE", path, None, 204)
expect("GET", path, None, 404)
expect("PUT", path, {"name": "Alice", "email": "alice@example.com"}, 404)
expect("DELETE", path, None, 404)
expect("DELETE", "/" + str(other["id"]), None, 204)
print("All CRUD, validation, conflict, and missing-user smoke tests passed.")
