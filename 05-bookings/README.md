# Bookings

Two clients can request the same hour in the same second. The code checks the calendar for both, finds it free, and would save both.

- **PostgreSQL has the last word.** It rejects any booking that overlaps with another active one of the same coach. The second client gets a 409 and picks another time.
- **An agreed price doesn't change.** It is copied into [the booking](Booking.cs), so a coach can raise it tomorrow without touching what was already agreed.
- **A canceled booking can't be confirmed.** The rule is in the entity, so every part of the app follows it.

This is [the constraint](20261227225415_BookingRulesAndStatuses.cs):

```sql
EXCLUDE USING gist ("CoachId" WITH =, tstzrange("StartAt", "EndAt") WITH &&)
WHERE ("Status" IN ('Requested', 'Confirmed') AND NOT "IsDeleted")
```
