# Bookings

**The same hour can't be sold twice.** Two clients can ask for it in the same second. The code checks the calendar for both, sees it empty, and would save both. So the last word belongs to PostgreSQL:

```sql
EXCLUDE USING gist ("CoachId" WITH =, tstzrange("StartAt", "EndAt") WITH &&)
WHERE ("Status" IN ('Requested', 'Confirmed') AND NOT "IsDeleted")
```

One coach can't have two active bookings that overlap. The second client gets a 409 and picks another time. It is in [the migration](20261227225415_BookingRulesAndStatuses.cs) as SQL, because EF Core has no method for it.

**The price is copied into [the booking](Booking.cs).** The coach can raise it tomorrow, and what was already agreed stays the same.

**The status changes only in the right order.** A canceled booking can't be confirmed, and that rule is in the entity, so nobody can go around it.
