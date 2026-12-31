# Data model

A coach offers services, sells them as packages, and clients book them. Each of these has its own table, so changing a price doesn't touch the coach's profile or old bookings.

```mermaid
erDiagram
    UserProfiles ||--o| Clients : "is a"
    UserProfiles ||--o| Coaches : "is a"
    Coaches ||--o{ CoachServices : offers
    CoachServices ||--o{ CoachPackages : "sold as"
    Clients ||--o{ Bookings : makes
    Coaches ||--o{ Bookings : receives
```

- **The person and the role are separate.** `UserProfile` has the name and the photo, `Coach` and `Client` only what that role needs.
- **The service and the package are separate.** The service says what the coach does, [the package](CoachPackage.cs) how it is sold: one session, ten, or a month.
- **Nothing is really deleted.** When a coach leaves, old bookings and reviews still need him, so the row is only hidden.
- **Who changed what, and when,** is filled in [one place](AppDbContext.cs) for every table.
