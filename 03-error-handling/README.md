# Error handling

An error message can help a user, or it can tell a stranger how the system is built. The difference is whether somebody wrote it on purpose.

That is the line this project draws. An expected error, such as a wrong password or an hour that has just been taken, has [its own type](ExpectedException.cs) and a message written for the user. Anything else is a bug. The user gets a general answer, and the full details stay in the log.

| | The user sees | The log gets |
|---|---|---|
| Expected error | The reason | A warning |
| Bug or database failure | A general message | An error with all details |

`InvalidOperationException` is never used for business rules, although it is the usual choice. EF Core throws the same type when a query is wrong, so a bug on the server would reach the user as their own mistake.

Services only throw. [`GlobalExceptionHandler`](GlobalExceptionHandler.cs) decides the status code, writes the log and builds the response, so a new endpoint is covered from its first day.

Every response follows the [`ProblemDetails`](ProblemDetails.cs) standard and carries a `traceId`. When a user reports a problem, that id leads straight to the request in the log.
