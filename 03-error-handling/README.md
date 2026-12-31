# Error handling

Services just throw. [One handler](GlobalExceptionHandler.cs) turns that into a response and writes the log, so there is no `try/catch` in the endpoints.

The main decision is that expected errors have [their own types](ExpectedException.cs): a wrong password, a booking that doesn't exist, a time that was just taken. I wrote those messages, so the user can see them. Everything else goes to the log, and the user gets a general message.

I don't use `InvalidOperationException` for business rules. EF Core throws it too, so a bug would look like the user's mistake.

Expected errors are warnings in the log. If every wrong password was an error, nobody would look at the errors anymore.

All responses are [`ProblemDetails`](ProblemDetails.cs) with a `traceId`. The user sends it to me, and I find the request.
