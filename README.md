# Airline Booking System — .NET 10 Microservices Lab

An evolving distributed-systems laboratory for exploring airline bookings, service boundaries, request/response APIs, asynchronous messaging and multiple data stores with .NET.

[![CI](https://github.com/KelvimR/dotnet10-microservices-with-rabbitMQ-MassTransit/actions/workflows/ci.yml/badge.svg)](https://github.com/KelvimR/dotnet10-microservices-with-rabbitMQ-MassTransit/actions/workflows/ci.yml)
[![CodeQL](https://github.com/KelvimR/dotnet10-microservices-with-rabbitMQ-MassTransit/actions/workflows/codeql.yml/badge.svg)](https://github.com/KelvimR/dotnet10-microservices-with-rabbitMQ-MassTransit/actions/workflows/codeql.yml)

**Status:** work in progress — technical lab, not a production booking or payment platform.

## Architecture and code organization

The solution separates Bookings, Flights, Notifications and Payments into API, Application, Core and Infrastructure projects, with shared BuildingBlocks. This structure explores layered service boundaries and independent business responsibilities.

```text
AirlineBookingSystem/
  Bookings       API / Application / Core / Infrastructure
  Flights        API / Application / Core / Infrastructure
  Notifications  API / Application / Core / Infrastructure
  Payments       API / Application / Core / Infrastructure
  BuildingBlocks Shared components and event contracts
  AirlineBookingSystem.slnx
Docker-compose.yml
.github/workflows/
```

### Verified in the current source

- Bookings API exposes create and lookup operations (POST `/api/bookings`, GET `/api/bookings/{id}`).
- The Bookings controller uses MediatR commands and queries with registered handlers.
- Bookings startup registers a repository abstraction, MassTransit with RabbitMQ, a notification event consumer and a Redis connection.
- The solution contains dedicated Flight, Notification and Payment API projects. Their presence is not a guarantee of a complete end-to-end workflow.
- CI and CodeQL workflow files are present.

The following is the intended conceptual decomposition, not a claim that every integration is complete:

```mermaid
flowchart LR
    Client --> Bookings[Bookings API]
    Client --> Flights[Flights API]
    Bookings -. messaging .-> RabbitMQ[(RabbitMQ)]
    RabbitMQ -. events .-> Notifications[Notifications API]
    RabbitMQ -. events .-> Payments[Payments API]
    Bookings -. cache .-> Redis[(Redis)]
```

## Technology stack

| Area | Technology |
| --- | --- |
| Runtime | C#, .NET 10, ASP.NET Core |
| Application | MediatR, commands and queries |
| Messaging | MassTransit, RabbitMQ |
| Persistence / infrastructure | SQL Server 2022, PostgreSQL 17, MongoDB 8 |
| Cache | Redis 8 |
| Development environment | Docker Compose, pgAdmin, RedisInsight |
| Quality automation | GitHub Actions CI, CodeQL |

The Compose stack provisions all listed infrastructure services; their inclusion does not imply that every database is fully integrated with each application service.

## Run the local infrastructure

Prerequisites: .NET 10 SDK and Docker with Docker Compose.

Create a local `.env` using the following keys. Choose your own disposable development values; never commit credentials or reuse production passwords.

```dotenv
RABBITMQ_USER=local_user
RABBITMQ_PASSWORD=replace_with_local_password
SQL_PASSWORD=replace_with_strong_local_password
POSTGRES_USER=local_user
POSTGRES_PASSWORD=replace_with_local_password
POSTGRES_DB=dotnetdb
PGADMIN_EMAIL=developer@example.invalid
PGADMIN_PASSWORD=replace_with_local_password
MONGO_USER=local_user
MONGO_PASSWORD=replace_with_local_password
```

Run from the repository root (note the existing capitalized filename):

```bash
docker compose -f Docker-compose.yml up -d
docker compose -f Docker-compose.yml ps
docker compose -f Docker-compose.yml logs rabbitmq
```

| Service | Default container port | Purpose |
| --- | --- | --- |
| RabbitMQ | 5672 | AMQP messaging |
| RabbitMQ management | 15672 | Broker management UI |
| SQL Server | 1433 | Relational database |
| PostgreSQL | 5432 | Relational database |
| MongoDB | 27017 | Document database |
| Redis | 6379 | Cache |

Check the compose file for published host ports and admin tooling. Services use the Docker network hostnames when communicating inside the network.

Build the solution and configure each API with connection settings for the local infrastructure:

```bash
dotnet restore AirlineBookingSystem/AirlineBookingSystem.slnx
dotnet build AirlineBookingSystem/AirlineBookingSystem.slnx
dotnet run --project AirlineBookingSystem/AirlineBookingSystem.Bookings.Api
```

The Bookings API reads `EventBusSettings:Host`, `EventBusSettings:Username`, `EventBusSettings:Password` and `CacheSettings:ConnectionString`. Inspect the current configuration for other services and use local overrides. Provision required database schema before exercising persistence features.

Stop the infrastructure without deleting persisted data:

```bash
docker compose -f Docker-compose.yml down
```

The `-v` option would also remove Compose-managed volumes and local data; use it only when deliberately resetting a disposable lab.

## Next steps

- Complete and validate the full book/flight/payment/notification event workflow.
- Establish reproducible database initialization across services.
- Expand unit, integration and contract tests, including consumer retry/idempotency.
- Improve observability and deployment readiness.
- Keep IDE snapshots, generated build output and secrets out of source control.

Run a clean build and tests before claiming support for a specific workflow. No production deployment or successful end-to-end run is claimed.

## Author

Kelvim Rodrigues — Software Engineer | Backend .NET  
[Portfolio](https://kelvimrodrigues.vercel.app/en) · [Português](https://kelvimrodrigues.vercel.app/pt-br) · [LinkedIn](https://www.linkedin.com/in/kelvim-rodrigues-dev/)
