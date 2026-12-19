# Run Spacecraft Maintenance Station with Docker Compose

Use Docker Desktop with Linux containers on Windows, or Docker Engine with the Compose plugin on Linux. Clone the repository, check out a branch that contains `compose.yaml`, and run the commands from the repository root. On Linux, prefix Docker commands with `sudo` if your user needs it to access the Docker daemon.

## Build and start

```bash
docker volume create spacecraft-pgdata
docker compose up -d --build
docker compose ps
```

Compose pulls PostgreSQL 16 and builds the API and frontend images from their Dockerfiles. The first build downloads the .NET SDK, ASP.NET Core runtime, and nginx base images.

PostgreSQL must pass its health check before Compose starts the API. At startup, the API applies EF Core migrations and seeds the maintenance bays. A fresh database starts with three bays and an empty calendar. The default Docker configuration leaves demo request seeding disabled.

## Open and verify

Open [http://localhost:8088](http://localhost:8088) on the Docker host. Select a bay, create a request in an available future slot, then refresh the page and verify that the request is still displayed for that bay.

For access from another device on your LAN, set the `wasm` service's port mapping in `compose.yaml` to:

```yaml
ports:
  - "8088:80"
```

Apply the port change with `docker compose up -d --no-build wasm`. Open `http://<host-ip>:8088` using the Docker host's LAN IP. With `127.0.0.1:8088:80`, the frontend is reachable only from the Docker host.

## Services and ports

| Service | Address inside the Compose network | Published host port |
| --- | --- | --- |
| `wasm` | `wasm:80` | `8088` for browser access |
| `api` | `api:8080` | `127.0.0.1:5110` for direct API checks on the host |
| `db` | `db:5432` | `127.0.0.1:5433` for direct database connections on the host |

The browser loads the frontend and sends `/api/` requests to nginx on the same origin. nginx forwards those requests to `api:8080`. The API connects to PostgreSQL at `db:5432`.

## Stop and restart

```bash
docker compose down
docker compose up -d
```

The external volume `spacecraft-pgdata` stores PostgreSQL data and survives `docker compose down`. The volume is local to each Docker host. A fresh volume on another machine starts with its own database.

## Troubleshooting

- **A service exits or the calendar cannot load data.** Run `docker compose ps -a` and `docker compose logs --tail=80 db api wasm`. To check the request path through nginx, run `curl -i http://localhost:8088/api/bays`. Expect HTTP 200 and a JSON list of bays.
- **The direct LAN request works, but the browser shows a proxy error.** Check whether a browser VPN or proxy extension is routing requests for the host's LAN IP through a proxy. Test with that extension disabled.
- **An image download times out.** Check the host's network connection. Use `docker compose pull db` to retry the PostgreSQL download separately, then run `docker compose up -d --build`.
