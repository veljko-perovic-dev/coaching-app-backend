# Bookings

A coach sells time, so the worst thing this system could do is sell the same hour twice.

Checking the calendar before saving looks like enough, but it isn't. When two clients request the same hour at the same moment, both checks find it free and both bookings are saved. It is the kind of bug that never shows up in testing and appears on the first busy day.

That is why the guarantee lives in the database. PostgreSQL rejects any two active bookings of the same coach that overlap, no matter which part of the application tries to save them:

```sql
EXCLUDE USING gist ("CoachId" WITH =, tstzrange("StartAt", "EndAt") WITH &&)
WHERE ("Status" IN ('Requested', 'Confirmed') AND NOT "IsDeleted")
```

The first client gets the hour. The second gets a clear answer and can pick another time. EF Core has no method for this constraint, so it is written as SQL in [the migration](20261227225415_BookingRulesAndStatuses.cs).

The agreement between a coach and a client is protected in the same spirit. The price is copied into [the booking](Booking.cs) when it is made, so raising it later never changes what was already agreed. A booking also moves only through valid states: once canceled, it can't be confirmed.
