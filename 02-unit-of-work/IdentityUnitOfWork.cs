using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.UnitsOfWork;
using Project.Domain.Entities;
using Project.Infrastructure.Contexts;
using Project.Infrastructure.Repositories;
using Project.Infrastructure.UnitsOfWork.Generic;

namespace Project.Infrastructure.UnitsOfWork;

/// <summary>Accounts and login. It works with the identity database, not with the one for coaches and clients.</summary>
public class IdentityUnitOfWork(IdentityAppDbContext context)
    : UnitOfWork<IdentityAppDbContext>(context), IIdentityUnitOfWork
{
    public IGenericRepository<RefreshToken> RefreshTokens { get; } = new GenericRepository<RefreshToken>(context);
}
