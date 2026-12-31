using System.ComponentModel.DataAnnotations.Schema;
using Project.Domain.Common;

namespace Project.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }

    public string Token { get; set; } = default!;

    public string CreatedByIp { get; set; } = default!;

    public DateTimeOffset? RevokedAt { get; set; }

    public string? RevokedByIp { get; set; }

    public string? ReplacedByToken { get; set; }

    public string? ReasonRevoked { get; set; }

    public DateTimeOffset ExpiresOnUtc { get; set; }

    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresOnUtc;

    public bool IsRevoked => RevokedAt != null;

    public bool IsActive => !IsRevoked && !IsExpired;

    public ApplicationUser User { get; set; } = default!;
}
