# Coaching app: backend

Backend for an app where clients find a coach, choose a package and book their sessions. It is my own project, still in progress.

This repository shows selected parts of its foundation: the decisions that are easy to make at the start and expensive to change later. The files are here to be read and don't build on their own.

**Stack:** .NET 9, FastEndpoints, EF Core, PostgreSQL, ASP.NET Core Identity, JWT, Serilog

| | |
|---|---|
| [Data model](01-data-model) | Coaches, clients, packages and bookings |
| [Unit of Work](02-unit-of-work) | Two databases, and always clear which one is changing |
| [Error handling](03-error-handling) | A bug never shows its details to the user |
| [Registration](04-registration) | One registration, two databases |
| [Bookings](05-bookings) | The same hour can't be sold twice |
| [Login tokens](06-tokens) | A stolen token quickly becomes useless |
| [Slow queries](07-slow-queries) | Found in the log before users notice them |

## Architecture

```mermaid
flowchart TB
    Api[API<br/>endpoints, error handling] --> Infra[Infrastructure<br/>EF Core, identity, repositories]
    Api --> App
    Infra --> App[Application<br/>interfaces, requests, validation]
    App --> Domain[Domain<br/>entities and their rules]
    Infra --> Main[(Main database)]
    Infra --> Identity[(Identity database)]
    Infra --> Jobs[(Logs and jobs database)]
```

The project follows Clean Architecture. The business code says what it needs through interfaces such as [`IAppUnitOfWork`](02-unit-of-work/IAppUnitOfWork.cs), and never knows which database stands behind them.

**A monolith, on purpose.** A booking needs the coach, the package and the client. In one application that is a single query. In microservices it would be three network calls, and each of them can fail. Bookings, coaches and payments can become separate modules once there is a real reason for it.

**Built for one country, ready for the next.** Ids are `Guid`, time is stored in UTC and every price has its currency. None of that costs anything today, and all of it would be painful to add once there is real data.

**One feature, one class.** With FastEndpoints, a new feature is a new class. What already works stays untouched.
