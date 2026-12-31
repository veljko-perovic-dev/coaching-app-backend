# Coaching app: backend

Backend for an app where clients book sessions with coaches. My own project, still in progress.

These are selected parts of the foundation. They are here to be read and don't build on their own.

**Stack:** .NET 9, FastEndpoints, EF Core, PostgreSQL, ASP.NET Core Identity, JWT, Serilog

| | |
|---|---|
| [Data model](01-data-model) | Coaches, clients, packages and bookings |
| [Unit of Work](02-unit-of-work) | Two databases, and always clear which one is changing |
| [Error handling](03-error-handling) | Users see only messages that were written for them |
| [Registration](04-registration) | One registration, two databases |
| [Bookings](05-bookings) | The same hour can't be sold twice |
| [Login tokens](06-tokens) | A refresh token works only once |
| [Slow queries](07-slow-queries) | I see them in the log before users notice |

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

Clean Architecture. Application works with interfaces like [`IAppUnitOfWork`](02-unit-of-work/IAppUnitOfWork.cs) and doesn't know which database is behind them.

**A monolith, on purpose.** A booking needs the coach, the package and the client, and here that is one query. I am also working on this alone, and I would rather build features than maintain five services. If it grows, bookings, coaches and payments can become separate modules.

**Some things are hard to change later,** so they are there from the start: `Guid` ids, time in UTC, a currency next to every price, and accounts in their own database.

**The rest can wait.** There is no cache, because PostgreSQL handles this number of coaches easily. All coaches are in one time zone for now.

**FastEndpoints,** because every new feature is a new class, and what already works stays untouched.
