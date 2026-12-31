using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.UnitsOfWork;
using Project.Domain.Entities;
using Project.Infrastructure.Contexts;
using Project.Infrastructure.Repositories;
using Project.Infrastructure.UnitsOfWork.Generic;

namespace Project.Infrastructure.UnitsOfWork;

/// <summary>
/// Everything about coaches, clients and bookings. The repositories get the same context,
/// so one SaveChanges saves the changes from all of them.
/// </summary>
public class AppUnitOfWork(AppDbContext context)
    : UnitOfWork<AppDbContext>(context), IAppUnitOfWork
{
    public IGenericRepository<Coach> Coaches { get; } = new GenericRepository<Coach>(context);

    public IGenericRepository<Client> Clients { get; } = new GenericRepository<Client>(context);

    public IGenericRepository<UserProfile> UserProfiles { get; } = new GenericRepository<UserProfile>(context);

    public IGenericRepository<CoachPackage> CoachPackages { get; } = new GenericRepository<CoachPackage>(context);

    public IGenericRepository<Booking> Bookings { get; } = new GenericRepository<Booking>(context);
}
