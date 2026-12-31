# Unit of Work

There are two databases, one for accounts and one for everything else. Each has its own unit of work, so it's always clear which one I am changing: [`AppUnitOfWork`](AppUnitOfWork.cs) or [`IdentityUnitOfWork`](IdentityUnitOfWork.cs).

[Repositories](GenericRepository.cs) only prepare changes and never save. A service adds a profile and a coach, calls `SaveChangesAsync` once, and either both are saved or none.

EF Core often doesn't say which row caused a failed save, so [`UnitOfWork`](UnitOfWork.cs) adds that to the error.
