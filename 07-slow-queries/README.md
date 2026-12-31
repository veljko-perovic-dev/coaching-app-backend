# Slow queries

Every query is fast on the day it is written. The table has a hundred rows, the review goes well, and the problem arrives a year later, when there are a hundred thousand.

[`DatabasePerformanceInterceptor`](DatabasePerformanceInterceptor.cs) is there for that moment. It measures every query that EF Core runs and writes the slow ones to the log: a warning after one second, an error after two. The problem becomes visible before the first user complains.

It is registered once for each database and nobody has to remember it. A query written tomorrow is measured the same way as the ones written today.

Only the SQL is logged. The parameters are left out on purpose, because they can contain emails and names, and those don't belong in a log.
