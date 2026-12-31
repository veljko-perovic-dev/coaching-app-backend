# Slow queries

A search for coaches is fast with a hundred of them and can be slow with a hundred thousand. That should show up in the log before users start to complain.

- **[Every query is measured](DatabasePerformanceInterceptor.cs).** Over one second is a warning, over two is an error.
- **New queries are covered too.** The interceptor is added once for each database, so nobody has to remember it.
