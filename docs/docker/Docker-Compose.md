# Docker Compose deployment

Run the complete LoggingAndMonitoringSystem application using Docker Compose on Windows (Docker Desktop) or Linux (Docker Engine with the Compose plugin).

## Prerequisites

- Docker running and Docker Compose available.
- A local copy of the repository.
- Ports `8088`, `5110`, `5433` and `5341` available on the host.

Run the following commands from the repository root, where `compose.yaml` is located:

```bash
docker version
docker compose version
```

Stop any standalone PostgreSQL or Seq containers, or another Compose project, if they occupy the required host ports. Do not delete their volumes.

Create a `.env` file next to `compose.yaml`:

```dotenv
SEQ_ADMIN_PASSWORD=replace_with_your_initial_password
```

Keep `.env` out of Git. The PostgreSQL credentials in `compose.yaml` are intended for local development only.

## Start the application

```bash
docker compose config --quiet
docker compose up -d --build
```

Compose obtains the required images, builds the API and WASM images, creates the project's network and missing volumes, and starts the four services. The API waits for the PostgreSQL health check before starting.

`-d` runs the services in the background; `--build` builds the services that have a build configuration.

## Access the services

| Service | Address on the Docker host | Address inside the Compose network |
| --- | --- | --- |
| Blazor WASM / Nginx | http://localhost:8088 | `http://wasm:80` |
| ASP.NET Core API | http://localhost:5110 | `http://api:8080` |
| PostgreSQL | `localhost:5433` | `db:5432` |
| Seq | http://localhost:5341 | `http://seq:80` |

The API, PostgreSQL and Seq host ports are published on `127.0.0.1`. They are not directly exposed to other machines on the LAN. The WASM port is published on all host interfaces.

Sign in to Seq as `admin` using the initial password from `.env` and change it when prompted. The initial password is only used when Seq initializes a new data store. Later starts reuse the stored account settings.

The API sends Serilog events to `http://seq:80`. Nginx serves the Blazor application and proxies API requests over the Compose network.

## Docker resources

### Images and containers

| Compose service | Container name* | Image | Source |
| --- | --- | --- | --- |
| `db` | `loggingandmonitoringsystem-db-1` | `postgres:16` | Docker Hub |
| `api` | `loggingandmonitoringsystem-api-1` | `logging-monitoring-api:dev` | API Dockerfile |
| `wasm` | `loggingandmonitoringsystem-wasm-1` | `logging-monitoring-wasm:dev` | WASM Dockerfile |
| `seq` | `loggingandmonitoringsystem-seq-1` | `datalust/seq:latest` | Docker Hub |

### Volumes

| Docker volume name* | Path inside container | Contents |
| --- | --- | --- |
| `loggingandmonitoringsystem_spacecraft-pgdata` | `/var/lib/postgresql/data` | PostgreSQL database files |
| `loggingandmonitoringsystem_seq-data` | `/data` | Seq events and configuration, including signals, dashboards and user settings |

Both volumes are managed by Compose. They are created automatically if missing and reused on subsequent starts. They are independent of containers and images. No manual `docker volume create` is required.

The earlier standalone volumes are not used by this deployment. Setting `external: true` would instead require a pre-existing volume managed outside Compose.

### Network

Compose creates `loggingandmonitoringsystem_default`*. Services resolve each other by their Compose service names (`db`, `api`, `wasm`, `seq`).

\* These resource names assume the default Compose project name `loggingandmonitoringsystem`. A different project directory name or an explicit project name can change them.

Inspect resources and logs:

```bash
docker compose ps -a
docker images
docker volume ls
docker network ls
docker compose logs --tail=100 api
docker compose logs -f seq
```

## Stop, restart and recreate

Run commands from the same project directory (or use the same explicit Compose project name).

| Command | Effect |
| --- | --- |
| `docker compose stop` | Stops containers without removing them. |
| `docker compose start` | Starts previously stopped containers. |
| `docker compose restart` | Restarts existing containers. |
| `docker compose down` | Stops and removes containers and the default network; retains images and volumes. |
| `docker compose up -d` | Starts or recreates services; reuses existing volumes. |
| `docker compose up -d --build` | Builds application images and updates containers as needed. |
| `docker compose up -d --force-recreate` | Recreates containers while retaining named volumes. |
| `docker compose down -v` | Removes containers, network and this project's Compose-managed volumes; retains images. |

To stop or start one service instead of the entire application, for example Seq:

```bash
docker compose stop seq
docker compose start seq
```

After changing `compose.yaml` or `.env`, use `docker compose up -d` to apply changes. A restart alone does not apply new container configuration. Rebuild images when application source code changes.

## Verify data persistence

1. Open the Blazor application and create a maintenance request.
2. Open Seq and check that API request events have arrived.
3. Stop and remove the containers:

   ```bash
   docker compose down
   ```

4. Check that the project's volumes still exist:

   ```bash
   docker volume ls
   ```

5. Recreate the containers:

   ```bash
   docker compose up -d
   ```

6. Verify that the maintenance request, earlier Seq events and Seq settings are still present.

## Reset all application data (optional)

**Warning:** the following commands permanently remove the database and Seq data stored in this project's volumes, including Seq signals, dashboards, retention policies and user settings. Only use them for an intentional reset of disposable test data.

```bash
docker compose down -v
docker compose up -d
```

On the fresh database, the API applies migrations and initializes the maintenance bays. Demo maintenance requests are not generated by the normal Compose configuration (`DemoData__ResetOnStartup=false`). Seq initializes a new data store and may require an initial password change again.
