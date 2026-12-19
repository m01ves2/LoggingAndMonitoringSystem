# Run PostgreSQL in Docker for local development

Run PostgreSQL 16 in Docker Desktop on Windows. Start the API and Blazor WebAssembly from Visual Studio using their usual HTTPS profiles.

## Start PostgreSQL with `docker run`

Start Docker Desktop. In Git Bash, check that `docker version` reports both `Client` and `Server`, then run:

```bash
docker pull postgres:16

MSYS_NO_PATHCONV=1 docker run -d \
  --name spacecraft-postgres \
  -p 127.0.0.1:5433:5432 \
  -e POSTGRES_DB=spacecraft_maintenance \
  -e POSTGRES_USER=spacecraft \
  -e POSTGRES_PASSWORD=spacecraft_local_dev \
  -v spacecraft-pgdata:/var/lib/postgresql/data \
  postgres:16
```

`5433` is the port on Windows. Docker forwards it to `5432` inside the container. The named volume `spacecraft-pgdata` stores the database files. The password shown here is for this local exercise. `MSYS_NO_PATHCONV=1` keeps Git Bash from rewriting the Linux path in the volume argument.

Wait until PostgreSQL reports `accepting connections`:

```bash
docker exec spacecraft-postgres pg_isready -h 127.0.0.1 -U spacecraft -d spacecraft_maintenance
```

## Connect the API

In Visual Studio, open **Manage User Secrets** for `SpacecraftMaintenanceStation.API`. Save the previous value of `ConnectionStrings:DefaultConnection` so you can switch back. Set the key to the following connection string:

```text
Host=127.0.0.1;Port=5433;Database=spacecraft_maintenance;Username=spacecraft;Password=spacecraft_local_dev
```

Use a regular launch profile with `DemoData__ResetOnStartup` disabled so the API preserves existing requests. Start the API and Blazor. On an empty database, the API applies the EF Core migrations and seeds three maintenance bays. Check `https://localhost:7165/api/bays`, then create a request in a free calendar slot and reload the page.

## Verify the saved request

```bash
docker exec spacecraft-postgres psql -U spacecraft -d spacecraft_maintenance -c 'SELECT * FROM "MaintenanceRequests";'
```

The request should appear in the query output and in the calendar after reload. The double quotes preserve the table name's case in PostgreSQL.

To stop the database and start the same container later:

```bash
docker stop spacecraft-postgres
docker start spacecraft-postgres
```

## Switch the existing database to Compose

Use the repository's `compose.yaml` from the repository root. The `db` service runs `postgres:16`, publishes `127.0.0.1:5433:5432`, and mounts the existing `spacecraft-pgdata` volume at `/var/lib/postgresql/data`. The top-level `external: true` declaration tells Compose to look up the volume created during the manual setup.

Stop the API in Visual Studio and record the number of requests before switching:

```bash
docker exec spacecraft-postgres psql -U spacecraft -d spacecraft_maintenance \
  -c 'SELECT count(*) FROM "MaintenanceRequests";'
docker compose config --quiet
```

After the configuration check passes, stop the manual container to free port `5433` and release the volume before starting the Compose service:

```bash
docker stop spacecraft-postgres
docker compose up -d db
docker compose ps db
docker compose exec -T db pg_isready -h 127.0.0.1 -U spacecraft -d spacecraft_maintenance
```

Once PostgreSQL accepts connections, compare the count with the one recorded before the switch:

```bash
docker compose exec -T db psql -U spacecraft -d spacecraft_maintenance \
  -c 'SELECT count(*) FROM "MaintenanceRequests";'
```

Start the API from Visual Studio and check `https://localhost:7165/api/bays` again. The connection string still uses `127.0.0.1:5433`. The reused volume holds the same database and PostgreSQL role.

Use `docker compose stop db` to stop the Compose database. To switch back to the manual container, stop the Compose service first, then run `docker start spacecraft-postgres`.
