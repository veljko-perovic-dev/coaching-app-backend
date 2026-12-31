# Unit of Work

Accounts live in one database and everything else in another. That keeps passwords away from business data, but it also makes it easy to lose track of what is being saved, and where.

Each database therefore has its own unit of work: [`IdentityUnitOfWork`](IdentityUnitOfWork.cs) for accounts and [`AppUnitOfWork`](AppUnitOfWork.cs) for the rest. Whoever reads the code sees right away which one is changing.

[Repositories](GenericRepository.cs) prepare changes, but they never save them. If each one saved on its own, a service that needs two of them could stop halfway and leave a coach without a profile. This way the service decides when the work is complete, and everything is saved together or not at all.

When a save does fail, EF Core often doesn't say which row was the problem. [`UnitOfWork`](UnitOfWork.cs) adds the affected rows to the error, so the log points to the cause and not only to the failure.
