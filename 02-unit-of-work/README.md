# Unit of Work

A new coach means two rows: a profile and a coach. If only one of them is saved, the account is useless.

- **[Repositories](GenericRepository.cs) never save.** They only prepare changes, and the service saves everything at once. Either all of it is stored or none.
- **Each database has its own unit of work.** Accounts go through [`IdentityUnitOfWork`](IdentityUnitOfWork.cs) and everything else through [`AppUnitOfWork`](AppUnitOfWork.cs), so it's always clear which one is changing.

When [a save fails](UnitOfWork.cs), the error lists the rows that were being saved. EF Core often leaves that out.
