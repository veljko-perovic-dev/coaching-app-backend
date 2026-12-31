# Unit of Work

Accounts are in one database and everything else in another. Each has [its own unit of work](AppUnitOfWork.cs), so the code always shows which one is changing.

[Repositories](GenericRepository.cs) prepare changes but never save them. The service decides when the work is complete, and everything is saved together or not at all.
