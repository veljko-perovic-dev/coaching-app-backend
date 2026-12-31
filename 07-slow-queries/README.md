# Slow queries

A query that is fast with a hundred rows can be slow with a hundred thousand. I want to find that out from the log, not from users.

[`DatabasePerformanceInterceptor`](DatabasePerformanceInterceptor.cs) measures every query. Over one second is a warning, over two is an error. It is added once for each database, so new queries are covered too.

Only the SQL is logged, without parameters, because they can contain personal data.
