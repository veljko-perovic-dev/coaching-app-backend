using Microsoft.AspNetCore.Identity;
using Project.Application.Interfaces;
using Project.Application.Interfaces.UnitsOfWork;
using Project.Application.Responses.Auth;
using Project.Domain.Constants;
using Project.Domain.Entities;
using Project.Domain.Enums;
using Project.Domain.Exceptions;

namespace Project.Infrastructure.Identity.Services;

/// <summary>
/// Registration and login. An account is in one database and its profile in another,
/// so registration has to clean up after itself when the second save fails.
/// </summary>
public partial class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IAppUnitOfWork appUnitOfWork,
    ILoggingService logger) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, string ipAddress)
    {
        if (await userManager.FindByEmailAsync(request.Email) is not null)
        {
            throw new ConflictException("User with this email already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = request.UserName,
            Email = request.Email,
            Status = UserStatus.Active,
            UserType = request.UserType
        };

        // UserManager returns errors and does not throw them. These are for the user, for example "the password is too short".
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new BusinessRuleException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        try
        {
            await AddRoleAsync(user);
            await CreateProfileAsync(user, request);
        }
        catch
        {
            // The account is in another database, so one transaction cannot cover both.
            // Remove it, otherwise the email stays taken by an account that does not work.
            await userManager.DeleteAsync(user);
            throw;
        }

        return await CreateSessionAsync(user, ipAddress);
    }

    private async Task AddRoleAsync(ApplicationUser user)
    {
        // The type comes from the app, so anything else, such as an admin, is refused.
        var role = user.UserType switch
        {
            UserType.Coach => Constants.Project.Roles.Coach,
            UserType.Client => Constants.Project.Roles.Client,
            _ => throw new BusinessRuleException("Invalid user type for registration.")
        };

        var result = await userManager.AddToRoleAsync(user, role);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Role {role} could not be added.");
        }
    }

    private async Task CreateProfileAsync(ApplicationUser user, RegisterRequest request)
    {
        var profile = new UserProfile
        {
            UserId = user.Id,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        // Connected through the object and not through an id, so EF saves the profile first and then the coach or client.
        if (user.UserType == UserType.Coach)
        {
            appUnitOfWork.Coaches.Add(new Coach { UserProfile = profile });
        }
        else
        {
            appUnitOfWork.Clients.Add(new Client { UserProfile = profile });
        }

        // One save for both. There is no moment with a profile and without a coach.
        await appUnitOfWork.SaveChangesAsync(CancellationToken.None);
    }

    public async Task<AuthResponse> AuthenticateAsync(string email, string password, string ipAddress)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            // The reason goes only to the log. The answer is the same as for a wrong password.
            logger.Warning("Login failed: no such user", new { Email = email });
            throw new LoginFailedException("Invalid credentials.");
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            logger.Warning("Login failed: wrong password or locked account", new { Email = email });
            throw new LoginFailedException("Invalid credentials.");
        }

        // Only after the password is right, so a stranger cannot find out that the account exists.
        if (user.Status != UserStatus.Active)
        {
            throw new LoginFailedException("User account is not active.");
        }

        return await CreateSessionAsync(user, ipAddress);
    }

    // CreateSessionAsync makes and saves the two tokens. They are explained in the part about login tokens.
}
