# Rumbo Platform (`web-applications-web-service`)

## Overview
Rumbo Platform is the RESTful API behind **Rumbo**, the school-transport coordination platform built by
AIpaca. It is an ASP.NET Core 10 application organized with domain-driven design (DDD): every business
capability lives in its own bounded context, and each context is split into Domain, Application,
Infrastructure and Interfaces layers.

The API serves two kinds of users: **drivers**, who configure routes, register their vehicles and run
the daily trips, and **tutors** (parents or legal guardians), who follow the trips of the students they
are authorized over and receive journey notifications.

Live deployment: <https://rumbo-api-b6hq.onrender.com> (API reference at `/scalar/v1`).

## Goals
- Keep business rules inside aggregates: a trip cannot be completed while stops are pending, a resolved
  incident is immutable, a revoked tutor-student authorization is never reauthorized.
- Keep bounded contexts independent: a context never touches another one's repositories, only its
  anti-corruption layer facade (`Interfaces/Acl`).
- Expose a predictable REST contract: kebab-case routes, upper snake-case enums and RFC 9457
  problem details for every error.

## Tech Stack
- .NET 10 / ASP.NET Core 10 (controllers)
- Entity Framework Core 10 + `MySql.EntityFrameworkCore` (MySQL 8)
- Cortex.Mediator (domain events)
- JWT (`System.IdentityModel.Tokens.Jwt`) + BCrypt.Net-Next (password hashing)
- Microsoft.AspNetCore.OpenApi + Scalar (API reference)
- Humanizer (snake-case naming conventions)
- Docker (deployment on Render)

## Project Structure (DDD-Oriented)
```text
AIpaca.Rumbo.Platform/
  <BoundedContext>/
    Domain/
      Model/
        Aggregates/              # Aggregate roots and the entities they own
        Entities/                # Entities with identity of their own
        ValueObjects/            # Strongly typed ids, enums and immutable values
        Commands/                # Intentions that change state
        Queries/                 # Intentions that read state
        Events/                  # Domain events
        Errors/                  # Error catalog of the context
      Repositories/              # Repository contracts
    Application/
      CommandServices/           # Command service contracts
      QueryServices/             # Query service contracts
      Internal/                  # Their implementations, event handlers, outbound services
      Acl/                       # Facade other contexts call (implements Interfaces/Acl)
    Infrastructure/
      Persistence/EntityFrameworkCore/   # Repository implementations
    Interfaces/
      Acl/                       # Facade contract offered to other contexts
      Rest/                      # Controllers
        Resources/               # Request and response records
        Transform/               # Assemblers between resources, commands and aggregates

  Shared/                        # Shared kernel: AggregateRoot, Result, BaseRepository, UnitOfWork,
                                 # AppDbContext, conventions, global exception handler
  Migrations/                    # EF Core migrations, applied automatically on startup
  Program.cs                     # Composition root (dependency injection and pipeline)
```

## Bounded Contexts

### Identity & Access Management (`IdentityAccessManagement`)
- Aggregate `User` (username + BCrypt password hash).
- Sign-up and sign-in issue a JWT; `RequestAuthorizationMiddleware` reads it on every request and
  `[Authorize]` endpoints require it.
- Talks to Profiles only through `IProfilesContextFacade`.

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/v1/authentication/sign-up` | Create an account |
| POST | `/api/v1/authentication/sign-in` | Get a token |
| GET | `/api/v1/users`, `/api/v1/users/{userId}` | Users (requires token) |
| PUT | `/api/v1/users/{userId}/password` | Change password (requires token) |

### Profiles & Relationship Management (`Profiles`)
- Aggregates `Profile` (driver or tutor, linked to an account), `Student` and `DataDeletionRequest`;
  entity `TutorStudentRelationship`.
- A tutor only sees students they are authorized over; an authorization can be revoked, never reauthorized.

| Method | Route | Purpose |
|---|---|---|
| GET, POST | `/api/v1/profiles` | List, create |
| GET, PUT | `/api/v1/profiles/{profileId}` | Read, update name and phone |
| GET | `/api/v1/profiles/accounts/{accountId}` | Profile of an account |
| GET, POST | `/api/v1/students` | List, register |
| GET, PUT | `/api/v1/students/{studentId}` | Read, update |
| GET | `/api/v1/students/tutors/{tutorId}` | Students of a tutor |
| GET, POST | `/api/v1/tutor-student-relationships` | List (`?tutorId`, `?studentId`), authorize |
| PUT | `/api/v1/tutor-student-relationships/{relationshipId}` | Revoke |
| POST | `/api/v1/data-deletion-requests` | Request deletion of a student's data |
| GET | `/api/v1/data-deletion-requests/{id}`, `/requesters/{profileId}` | Read requests |

### Vehicle & Credential Management (`VehicleCredentialManagement`)
- Aggregate `Vehicle` with its `Credential`s (SOAT, CITV, driver license) and their verification status.

| Method | Route | Purpose |
|---|---|---|
| GET, POST | `/api/v1/vehicles` | List, register |
| GET, PUT, DELETE | `/api/v1/vehicles/{vehicleId}` | Read, update, remove |
| POST | `/api/v1/vehicles/{vehicleId}/credential-verifications` | Verify credentials |

### Route & Schedule Management (`RouteScheduleManagement`)
- Aggregate `Route` with its `RouteStop`s, weekly `RouteSchedule` and student `RouteAssignment`s.
- A route is configured, then published; only published routes produce trips.

| Method | Route | Purpose |
|---|---|---|
| GET, POST | `/api/v1/routes` | List (`?driverProfileId`), create |
| GET, PUT, DELETE | `/api/v1/routes/{routeId}` | Read, update, remove |
| PUT | `/api/v1/routes/{routeId}/schedule` | Replace the weekly schedule |
| PUT, DELETE | `/api/v1/routes/{routeId}/stops/{stopId}/student` | Assign or release a student |
| PUT | `/api/v1/routes/{routeId}/assignments` | Replace all assignments |
| POST | `/api/v1/routes/{routeId}/publish` | Publish |

### Trip Execution & Monitoring (`TripExecutionMonitoring`)
- Aggregate `Trip` with its `TripStop`s and `TripPassenger`s, generated from a published route for one
  service date. Reads route, profile and vehicle data only through their facades.
- Lifecycle: `SCHEDULED → IN_PROGRESS → COMPLETED`, or `CANCELLED`. A trip cannot be completed while
  stops are pending, and a route gets at most one trip per day.

| Method | Route | Purpose |
|---|---|---|
| GET, POST | `/api/v1/trips` | List (`?driverProfileId`, `?studentId`, `?serviceDate`), generate |
| GET, PUT | `/api/v1/trips/{tripId}` | Read, update |
| POST | `/api/v1/trips/{tripId}/start`, `/complete`, `/cancel` | Lifecycle |
| PATCH | `/api/v1/trips/{tripId}/stops/{stopId}/confirm`, `/skip` | Resolve a stop |

### Alerting & Incident Management (`AlertingIncidentManagement`)
- Aggregates `Notification`, `Incident` and `Delay`; incidents and delays own the `AffectedStudent`s they
  concern. A resolved incident cannot be edited.

| Method | Route | Purpose |
|---|---|---|
| GET, POST | `/api/v1/notifications` | List, create |
| GET | `/api/v1/notifications/profile/{profileId}`, `/student/{studentId}` | Filtered lists |
| PATCH | `/api/v1/notifications/{notificationId}/read` | Mark as read |
| GET, POST | `/api/v1/incidents`, `/api/v1/delays` | List, report |
| GET, PUT, DELETE | `/api/v1/incidents/{id}`, `/api/v1/delays/{id}` | Read, revise or resolve, remove |

### Subscription & Billing (`SubscriptionBilling`)
- Aggregates `Plan` and `Subscription` (a driver's subscription to a plan).

| Method | Route | Purpose |
|---|---|---|
| GET, POST | `/api/v1/plans` | List, create |
| GET | `/api/v1/plans/{planId}` | Read |
| GET, POST | `/api/v1/subscriptions` | List (`?driverProfileId`, `?includeCancelled`), activate |
| GET, PUT, DELETE | `/api/v1/subscriptions/{subscriptionId}` | Read, change, cancel |

### Shared Kernel (`Shared`)
- `AggregateRoot` (domain events), `IAuditableEntity` (`CreatedAt`, `UpdatedAt` filled by an interceptor),
  `IEntityId` and the strongly typed id converter, `Result<T>` and `Error`.
- `BaseRepository<T>`, `UnitOfWork` and `AppDbContext` with snake-case table and column names.
- `GlobalExceptionHandler`, `ProblemDetailsFactory` and `KebabCaseRouteNamingConvention`.

## Layer Responsibilities

### Domain Layer
- Aggregates guard their invariants and expose intention-revealing methods (`Start()`, `Resolve()`,
  `Revoke()`); state is never set from outside.
- No dependency on ASP.NET Core or Entity Framework.

### Application Layer
- Command and query services orchestrate one use case each: load the aggregate, call its behavior,
  save through the unit of work, return a `Result<T>`.
- ACL facades are the only entry point other contexts use.

### Infrastructure Layer
- Entity Framework Core repositories, JWT token service, BCrypt hashing and the authorization middleware.

### Interfaces Layer
- Controllers translate resources into commands or queries and results into HTTP responses.
- Assemblers in `Transform/` keep the wire format apart from the domain model.

## Running the Project

### Prerequisites
- .NET 10 SDK
- MySQL 8 running locally

### 1) Configure the database
`appsettings.json` points to a local MySQL:
```text
server=localhost;port=3306;database=rumbo-wa-8137;user=root;password=<your password>
```
Change it to match your server, or override it with the `ConnectionStrings__DefaultConnection`
environment variable. The database is created and migrated on startup.

### 2) Configure the token secret
The JWT secret is never stored in the repository. Set it once with user secrets
(`init` is only needed the first time):
```bash
cd AIpaca.Rumbo.Platform
dotnet user-secrets init
dotnet user-secrets set "TokenSettings:Secret" "<a random string of at least 32 characters>"
```

### 3) Run the API
```bash
dotnet run --project AIpaca.Rumbo.Platform
```
- API: `http://localhost:5191/api/v1`
- API reference (Scalar): `http://localhost:5191/scalar/v1`
- OpenAPI document: `http://localhost:5191/openapi/v1.json`

### 4) Add a migration after changing the model
```bash
cd AIpaca.Rumbo.Platform
dotnet ef migrations add <MigrationName>
```

## Environment Variables (deployment)
| Variable | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | MySQL connection string |
| `TokenSettings__Secret` | JWT signing secret |
| `PORT` | Port the container listens on (set by Render) |

## API Conventions
- Routes are kebab-case and versioned: `/api/v1/tutor-student-relationships`.
- Enums travel as upper snake-case strings: `LEGAL_GUARDIAN`, `FIFTEEN_MINUTES_OR_MORE`. Numbers are rejected.
- Errors are RFC 9457 problem details: `400` invalid data, `401` missing or invalid token, `404` not
  found, `409` a rule of the domain was broken (for example, a trip that already exists).

## Deployment
The `Dockerfile` at the repository root builds a release image. Render builds it on every push to
`master`; migrations run on startup.

## Documentation
- Domain and architecture reference: `docs/class-diagram.puml`
- Live API reference: `/scalar/v1` on any running instance

## Recommended Development Practices
- Put a new rule in the aggregate that owns the data, not in a service or a controller.
- Reach another bounded context only through its facade in `Interfaces/Acl`.
- Every new aggregate gets its strongly typed id, its repository contract and its EF Core mapping in
  `ModelBuilderExtensions`.
- Never commit secrets: use user secrets locally and environment variables in deployment.
