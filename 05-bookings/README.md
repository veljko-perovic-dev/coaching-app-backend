# Bookings

A coach sells time, so the worst thing this system could do is sell the same hour twice.

A check in the code is not enough. Two clients can ask at the same moment, and both would get it. So PostgreSQL has the last word: [it rejects](20261227225415_BookingRulesAndStatuses.cs) any booking that overlaps with another one.

The price is copied into [the booking](Booking.cs), so a later change never affects what was agreed.
