# Task Management Web API

A minimal ASP.NET Core Web API with in-memory task storage.

## Run

From the repository root:

```powershell
dotnet run --project src\TaskManagement.Api
```

The API exposes:

- `POST /tasks` with `{"title":"Prepare release","priority":"High"}` to create a task. Priority accepts Low, Medium, or High (case-insensitive) and defaults to Medium when omitted or null.
- `GET /tasks` to list tasks.
- `PATCH /tasks/{id}/complete` to complete a task.

Blank or unsupported priority values are rejected with a validation error.
Task data is held in memory and is cleared when the API stops.

## Build and test

From the repository root:

```powershell
dotnet build
dotnet test
```