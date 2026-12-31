# Data model

```mermaid
erDiagram
    UserProfiles ||--o| Clients : "is a"
    UserProfiles ||--o| Coaches : "is a"
    Coaches ||--o{ CoachServices : offers
    CoachServices ||--o{ CoachPackages : "sold as"
    Clients ||--o{ Bookings : makes
    Coaches ||--o{ Bookings : receives
```

The person is separate from the role, and the service is separate from [the way it is sold](CoachPackage.cs). A new price never touches the coach's profile.

Nothing is physically deleted. When a coach leaves, old bookings still need him, so [`AppDbContext`](AppDbContext.cs) hides the row and records who changed it. It does that for every table, in one place.
