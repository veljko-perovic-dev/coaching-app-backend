using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Project.Application.Interfaces;
using Project.Application.Models.Token;
using Project.Domain.Entities;
using Project.Infrastructure.Options;

namespace Project.Infrastructure.Identity.Services;

/// <summary>
/// Gives a new pair of tokens for an old one. Each refresh token works only once.
/// </summary>
public partial class TokenService(
    IOptions<JwtOptions> jwtOptions,
    IIdentityAppDbContext identityDbContext) : ITokenService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    /// <returns>null when the user has to log in again.</returns>
    public async Task<TokenResponse?> RecreateTokensAsync(TokenRequest request, string ipAddress)
    {
        // The access token has usually expired by now, and that is fine. Its signature still has to be ours.
        var email = GetPrincipalFromExpiredToken(request.Token)?.FindFirstValue(ClaimTypes.Email);
        if (email is null)
        {
            return null;
        }

        var user = await identityDbContext.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email == email);

        // Active means not expired and not used before.
        var oldToken = user?.RefreshTokens.FirstOrDefault(x => x.Token == request.RefreshToken && x.IsActive);
        if (user is null || oldToken is null)
        {
            return null;
        }

        var newToken = new RefreshToken
        {
            Token = GenerateRefreshToken(),
            ExpiresOnUtc = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenExpirationDays),
            CreatedByIp = ipAddress,
            UserId = user.Id
        };

        user.RefreshTokens.Add(newToken);

        // Keep the old one with the reason, so we can see later how a session went on.
        oldToken.ReplacedByToken = newToken.Token;
        oldToken.RevokedAt = DateTimeOffset.UtcNow;
        oldToken.RevokedByIp = ipAddress;
        oldToken.ReasonRevoked = "Replaced by new token";

        // One save for both, so a user can't end up without a token that works.
        await identityDbContext.SaveChangesAsync(CancellationToken.None);

        return new TokenResponse(await GenerateBearerToken(user, ipAddress), newToken.Token, newToken.ExpiresOnUtc);
    }

    // Random and without any data in it. It means something only while it is in our database.
    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }

    // Making and reading the access token is standard JWT code and is left out here.
}
