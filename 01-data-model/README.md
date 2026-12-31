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

The first question was what a coach really is. A person can change a photo, a coach can change a price, and a package can disappear from the offer. If all of that lived in one table, every small change would touch everything else.

So the model separates what changes for different reasons. `UserProfile` is the person, while `Coach` and `Client` hold only what that role needs. The service describes what a coach does, and [the package](CoachPackage.cs) describes how it is sold: one session, ten sessions or a month.

The second question was what happens when someone leaves. Old bookings and reviews still need that coach, so nothing is physically deleted. [`AppDbContext`](AppDbContext.cs) turns every delete into a hidden row and records who made the change and when. It happens in one place, for every table, including the ones that don't exist yet.

Hidden rows bring a trap of their own. A deleted gym would keep its name reserved forever, and nobody would understand why a new one is refused. That is why [the unique index](EntityConfigurations.cs) counts only visible rows.
