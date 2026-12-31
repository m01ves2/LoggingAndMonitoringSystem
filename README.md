# Logging & Monitoring System

A .NET learning project based on Spacecraft Maintenance Station, focused on structured logging, centralized log management, and application diagnostics.

## Features

- Built-in ASP.NET Core logging with `ILogger<T>` and a custom file logging provider.
- Structured logging with Serilog, console and rolling file sinks, enrichers, and scopes.
- HTTP request logging with response status codes and execution times.
- Centralized logging with Seq: event filtering, queries, signals, dashboards, and retention policies.
- Database failure simulation and error diagnostics.

## Tech Stack

- .NET 10 / ASP.NET Core Web API
- Blazor WebAssembly / Nginx
- PostgreSQL 16 / EF Core
- Serilog / Seq
- Docker Compose

## Quick Start

Create a local `.env` file in the repository root and set `SEQ_ADMIN_PASSWORD`. Do not commit this file.

```bash
docker compose up -d --build
```

| Service | Local URL or address |
|---|---|
| Web UI | http://localhost:8089 |
| API | http://127.0.0.1:5120 |
| Seq | http://127.0.0.1:5341 |
| PostgreSQL | 127.0.0.1:5434 |

PostgreSQL and Seq use persistent Docker volumes. The API and Seq communicate through the internal Compose network.

The project has been deployed on Windows (Docker Desktop) and Ubuntu Linux (Docker Engine).
