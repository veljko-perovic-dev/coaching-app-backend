# Coaching app: backend

Backend for an app where clients find a coach and book their sessions. My own project, still in progress.

These are selected parts of its foundation. They are here to be read and don't build on their own.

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

**A monolith, on purpose.** A booking needs the coach, the package and the client. Here that is one query. In microservices it would be three calls, and each of them can fail.

**Built for one country, ready for the next.** `Guid` ids, time in UTC and a currency next to every price cost nothing today, and would be painful to add later.
