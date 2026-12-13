"""Run against a fresh local API: python3 tests/smoke.py."""
from concurrent.futures import ThreadPoolExecutor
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
expect("POST", "", {"name": None, "email": None}, 400)
expect("POST", "", {}, 400)
expect("POST", "", {"name": "  A  ", "email": "a@example.com"}, 400)
user = expect("POST", "", {"name": "  Alice Example  ", "email": "  ALICE@example.com  "}, 201)
assert user["email"] == "alice@example.com"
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
# Two concurrent creates with the same email must result in one success and one conflict.
with ThreadPoolExecutor(max_workers=2) as executor:
    results = list(executor.map(
        lambda _: request("POST", "", {"name": "Concurrent User", "email": "race@example.com"}),
        range(2)))
assert sorted(status for status, _ in results) == [201, 409], results
created = next(body for status, body in results if status == 201)
expect("DELETE", "/" + str(created["id"]), None, 204)
print("All CRUD, validation, conflict, concurrency, and missing-user smoke tests passed.")
