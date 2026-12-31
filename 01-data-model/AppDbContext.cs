using System.Reflection;
using Project.Application.Interfaces;
using Project.Domain.Common;
using Project.Domain.Entities;
using Project.Infrastructure.Configurations;
using Project.Infrastructure.Converters;
using Project.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Project.Infrastructure.Contexts;

public class AppDbContext(
    DbContextOptions<AppDbContext> options,
    IUserContext userContext) : DbContext(options), IApplicationDbContext
{
    // The list of tables is left out here.

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        OnBeforeSaveChanges();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void OnBeforeSaveChanges()
    {
        foreach (var entry in ChangeTracker.Entries<IAuditEntity>())
        {
            if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged || entry.Entity is null)
            {
                continue;
            }

            // Old bookings and reviews still point to this row, so hide it instead of deleting it.
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
            }

            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedOnUtc = DateTimeOffset.UtcNow;
                entry.Entity.CreatedBy = userContext.UserId ?? Guid.Empty;
            }

            if (entry.State == EntityState.Modified && entry.Properties.Any(p => p.IsModified))
            {
                entry.Entity.ModifiedOnUtc = DateTimeOffset.UtcNow;
                entry.Entity.ModifiedBy = userContext.UserId;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Accounts, roles and permissions are in the identity database. Here we only keep the id of the user.
        builder.Ignore<ApplicationUser>();
        builder.Ignore<ApplicationRole>();
        builder.Ignore<Permission>();
        builder.Ignore<RefreshToken>();
        builder.Ignore<ApplicationLog>();

        var properties = builder.Model.GetEntityTypes().SelectMany(x => x.GetProperties());

        if (Database.IsNpgsql())
        {
            SetColumnPropertyTypesNpgsql(properties);
        }

        builder.ApplyGlobalFilters<IDeletedEntity>(x => !x.IsDeleted);

        // Without the condition, the role configuration would bring its tables back into this database.
        builder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly(),
            type => type != typeof(ApplicationRoleConfiguration));
    }

    private static void SetColumnPropertyTypesNpgsql(IEnumerable<IMutableProperty> properties)
    {
        foreach (var property in properties)
        {
            if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
            {
                property.SetColumnType("numeric");
            }

            if (property.Name is "CreatedBy" or "ModifiedBy" && property.ClrType == typeof(Guid))
            {
                property.SetColumnType("uuid");
            }

            // Statuses are saved as text, so the tables are readable without looking up what 3 means.
            if (property.ClrType.IsEnum)
            {
                property.SetProviderClrType(typeof(string));
            }

            if (property.Name == "Name" && property.ClrType == typeof(string))
            {
                property.SetMaxLength(100);
            }

            if (property.Name == "Description" && property.ClrType == typeof(string))
            {
                property.SetMaxLength(500);
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<DateTimeOffset>()
            .HaveConversion<DateTimeOffsetConverter>();
    }
}
