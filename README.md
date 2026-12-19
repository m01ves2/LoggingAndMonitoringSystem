# Spacecraft Maintenance Station

Spacecraft Maintenance Station is a web application for booking maintenance bays. The weekly calendar shows requests for the selected bay and lets you create or reschedule bookings.

## Features

- View the weekly schedule for each maintenance bay.
- Create a maintenance request by selecting a time slot. Edit its details or reschedule it by dragging or resizing its calendar entry.
- See request statuses on the calendar and receive feedback when a booking conflicts with an existing one.

## Architecture

| Project | Responsibility |
| --- | --- |
| Domain | Maintenance bays, requests, and business rules |
| Application | Use cases, booking validation, and persistence interfaces |
| Infrastructure | PostgreSQL persistence through EF Core, migrations, and initial data |
| API | ASP.NET Core endpoints for bays and maintenance requests |
| BlazorWasm | Blazor WebAssembly frontend with Radzen Scheduler |
| Tests | Automated tests |

Docker Compose runs PostgreSQL, the ASP.NET Core API, and nginx. nginx serves the Blazor WebAssembly frontend and forwards API requests to the backend.

## Run the application

Follow the [Docker setup guide](README-docker.md) to build and start the stack. On the Docker host, open [http://localhost:8088](http://localhost:8088). On the first run against an empty database, the API creates three maintenance bays. Select a bay and book a future slot to add the first request to the calendar.

## Run the tests

With the .NET 10 SDK installed, run this command from the repository root:

```bash
dotnet test SpacecraftMaintenanceStation.slnx
```
