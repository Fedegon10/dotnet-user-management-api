# User Management API

An educational ASP.NET Core 8 REST API demonstrating user management, validation, dependency injection and custom middleware. The data is stored in memory, so it resets whenever the server restarts. It is a local learning example, not a production service.

## Getting started

Requirements: .NET 8 SDK; Python 3 for the optional smoke test.

```sh
dotnet build
dotnet run --urls http://localhost:5080
```

## API endpoints

| Method | Route | Outcome |
| --- | --- | --- |
| GET | /api/users | 200: list all users |
| GET | /api/users/{id} | 200 or 404 |
| POST | /api/users | 201, 400 or 409 |
| PUT | /api/users/{id} | 200, 400, 404 or 409 |
| DELETE | /api/users/{id} | 204 or 404 |

Create a user:

```sh
curl -i -X POST http://localhost:5080/api/users \
  -H 'Content-Type: application/json' \
  -d '{"name":"Alice Example","email":"alice@example.com"}'
```

## Validation and debugging

The controller binds a nullable request DTO, trims the fields and then uses data annotations to reject missing or invalid data. The store checks email uniqueness atomically, including during updates, and returns a conflict for duplicate emails. Invalid requests return 400; nonexistent IDs return 404. A singleton in-memory store uses locks to protect concurrent requests.

The logging middleware records each request method, route template, HTTP status and elapsed milliseconds. It does not log request bodies or credentials. Exception handling returns standardized problem details.

To check the implementation, start a fresh API instance, then run:

```sh
python3 tests/smoke.py
```

The script covers successful CRUD, invalid input, duplicate email, normalization, concurrent duplicate requests, and missing records. Review console logs to verify middleware timing and status output.

## Copilot debugging review

GitHub Copilot reviewed the initial implementation, inspected the source files, built the API successfully with zero warnings, and ran the smoke tests successfully using runtime roll-forward in its review environment. It identified that the automatic model validation could reject otherwise valid whitespace-padded input before normalization, and recommended testing concurrent duplicate requests. The revised code uses a nullable raw request DTO, trims and normalizes before validating, and adds tests for null and whitespace inputs and concurrent duplicate creation. Copilot also confirmed that the store lock makes email uniqueness atomic and that the logging middleware correctly wraps exception handling. The API is intentionally a local learning example; production use would require authentication, persistent storage and HTTPS.

This is an AI-assisted educational reference implementation; review and understand the source before using it for coursework. No real user data is included.
