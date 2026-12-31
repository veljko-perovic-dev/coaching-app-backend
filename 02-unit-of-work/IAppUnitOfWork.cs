using Project.Application.Interfaces.Repositories;
using Project.Domain.Entities;

namespace Project.Application.Interfaces.UnitsOfWork;

public interface IAppUnitOfWork : IUnitOfWork
{
    IGenericRepository<Coach> Coaches { get; }
    IGenericRepository<Client> Clients { get; }
    IGenericRepository<UserProfile> UserProfiles { get; }
    IGenericRepository<CoachPackage> CoachPackages { get; }
    IGenericRepository<Booking> Bookings { get; }
}
