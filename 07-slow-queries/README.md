# Slow queries

Every query is fast on the day it is written. The problem comes later, when a hundred rows become a hundred thousand.

[This interceptor](DatabasePerformanceInterceptor.cs) measures all of them and logs the slow ones, so the problem is found before the first user complains.
