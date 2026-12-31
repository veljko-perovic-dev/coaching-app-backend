# Error handling

When something goes wrong, the user should know what to do next, and nothing about how the system works inside.

That's why errors are split in two:

- **Expected errors**, like a wrong password or a time that was just booked, have [their own types](ExpectedException.cs). The user sees the reason.
- **Everything else is a bug.** The user gets a general message, and the details go to the log.

[One handler](GlobalExceptionHandler.cs) takes care of both, so no endpoint needs its own `try/catch`. Every response carries a `traceId`, which leads straight to that request in the log.
