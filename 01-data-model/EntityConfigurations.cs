using Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Configurations;

// EF Core creates most of the tables by itself, from the names and types in the entities.
// This file has only what it cannot guess: how precise a number is, what must be unique
// and the names of the tables that connect two entities.
//
// There is one class for each entity. AppDbContext finds and applies them by itself,
// except for roles, which are in the identity database.

public class GymConfiguration : IEntityTypeConfiguration<Gym>
{
    public void Configure(EntityTypeBuilder<Gym> builder)
    {
        // Six decimals place a gym on the map to about 10 centimeters.
        builder.Property(x => x.Lat).HasPrecision(9, 6);
        builder.Property(x => x.Lng).HasPrecision(9, 6);

        // The same name is fine in two cities, but not twice in one.
        // Deleted gyms are only hidden, so without the filter they would keep the name forever.
        builder.HasIndex(x => new { x.CityId, x.Name })
            .IsUnique()
            .HasFilter("NOT \"IsDeleted\"");
    }
}

// Money is always decimal(12, 2). A double cannot hold 0.10 exactly, and those small errors add up.

public class CoachPackageConfiguration : IEntityTypeConfiguration<CoachPackage>
{
    public void Configure(EntityTypeBuilder<CoachPackage> builder)
    {
        builder.Property(x => x.PriceAmount).HasPrecision(12, 2);
    }
}

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    // The constraint is created in a migration, because EF Core has no method for it.
    public const string NoOverlap = "EX_Bookings_NoOverlap";

    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.Property(x => x.PriceSnapshotAmount).HasPrecision(12, 2);
    }
}

public class CoachConfiguration : IEntityTypeConfiguration<Coach>
{
    public void Configure(EntityTypeBuilder<Coach> builder)
    {
        // From 1.00 to 5.00.
        builder.Property(x => x.RatingAvg).HasPrecision(3, 2);

        // A coach has many sports and a sport has many coaches. The tables between them
        // hold only two ids, so they have a name here but no class of their own.
        builder.HasMany(x => x.Sports)
            .WithMany(x => x.Coaches)
            .UsingEntity(j => j.ToTable("CoachSports"));

        builder.HasMany(x => x.Goals)
            .WithMany(x => x.Coaches)
            .UsingEntity(j => j.ToTable("CoachGoals"));

        builder.HasMany(x => x.FocusAreas)
            .WithMany(x => x.Coaches)
            .UsingEntity(j => j.ToTable("CoachFocusMap"));
    }
}

// Used only by IdentityAppDbContext.
public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.HasMany(x => x.Permissions)
            .WithMany(x => x.Roles)
            .UsingEntity(j => j.ToTable("RolePermissions"));
    }
}
