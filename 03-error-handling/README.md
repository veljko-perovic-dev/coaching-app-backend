# Error handling

Errors are handled in one place. Services throw an exception, and [`GlobalExceptionHandler`](GlobalExceptionHandler.cs) decides the status code, writes the log and builds the response.

The important part is the line between expected errors and bugs:

| | User sees | Log |
|---|---|---|
| **Expected:** wrong password, time already booked | The reason | Warning |
| **Bug** or database failure | A general message | Error, with all details |

Expected errors have [their own types](ExpectedException.cs). I avoid `InvalidOperationException` for business rules, because EF Core throws it too and a bug would reach the user as their mistake.

Every response follows the [`ProblemDetails`](ProblemDetails.cs) standard and has a `traceId`, so a reported problem can be found in the log right away.
