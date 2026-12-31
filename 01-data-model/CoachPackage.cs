using Project.Domain.Common;
using Project.Domain.Enums;

namespace Project.Domain.Entities;

public class CoachPackage : BaseEntity
{
    public Guid CoachServiceId { get; set; }
    public required PackageType PackageType { get; set; }

    // A bundle has a number of sessions, a monthly plan has a number of days.
    public int? SessionsCount { get; set; }
    public int? DurationDays { get; set; }

    public decimal PriceAmount { get; set; }
    // Every price has its currency. RSD today, but the app does not have to stay in one country.
    public Currency CurrencyCode { get; set; } = Currency.RSD;
    public bool IsTrial { get; set; }
    public bool IsActive { get; set; } = true;

    public CoachService Service { get; set; } = default!;
}
