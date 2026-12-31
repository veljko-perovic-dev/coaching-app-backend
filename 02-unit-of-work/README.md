# Unit of Work

Accounts and business data are in two databases. Each has its own unit of work, [`IdentityUnitOfWork`](IdentityUnitOfWork.cs) and [`AppUnitOfWork`](AppUnitOfWork.cs), so the code always shows which one is being changed.

[Repositories](GenericRepository.cs) only prepare changes. The service decides when to save, so everything that belongs together is saved in one step or not at all.

When a save fails, [`UnitOfWork`](UnitOfWork.cs) adds the affected rows to the error, because EF Core often doesn't say which one caused it.
