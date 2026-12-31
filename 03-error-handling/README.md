# Error handling

A good error message helps the user. A bad one tells a stranger how the system is built.

Expected errors have [their own types](ExpectedException.cs) and messages written for the user. Anything else is a bug: the user gets a general answer, and the details stay in the log.

[One handler](GlobalExceptionHandler.cs) takes care of all of it, so every new endpoint is covered from its first day.
