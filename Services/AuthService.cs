using System.Security.Claims;
using Kyutix.Data;
using Kyutix.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace Kyutix.Services;

public class AuthService(IDbContextFactory<AppDbContext> dbFactory)
{
    // Used to burn the same CPU time when an email doesn't exist (avoids revealing which emails are registered).
    private static readonly string DummyHash = PasswordHelper.Hash("not-a-real-password");

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public async Task<(AppUser? User, string? Error)> RegisterAsync(RegisterInput input)
    {
        if (input.Role != Roles.Buyer && input.Role != Roles.Seller)
            return (null, "Please choose an account type.");

        if (input.Role == Roles.Seller && string.IsNullOrWhiteSpace(input.StudioName))
            return (null, "Nail artists need a studio name so clients can find you.");

        var email = NormalizeEmail(input.Email);
        await using var db = await dbFactory.CreateDbContextAsync();

        if (await db.Users.AnyAsync(u => u.Email == email))
            return (null, "That email is already registered. Try logging in instead!");

        var user = new AppUser
        {
            Email = email,
            DisplayName = input.DisplayName.Trim(),
            PasswordHash = PasswordHelper.Hash(input.Password),
            Role = input.Role,
            StudioName = input.Role == Roles.Seller ? input.StudioName!.Trim() : null,
            Bio = input.Role == Roles.Seller && !string.IsNullOrWhiteSpace(input.Bio) ? input.Bio.Trim() : null,
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return (user, null);
    }

    public async Task<AppUser?> ValidateAsync(string email, string password)
    {
        var normalized = NormalizeEmail(email);
        await using var db = await dbFactory.CreateDbContextAsync();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalized);

        if (user is null)
        {
            PasswordHelper.Verify(password, DummyHash);
            return null;
        }

        return PasswordHelper.Verify(password, user.PasswordHash) ? user : null;
    }

    public static ClaimsPrincipal CreatePrincipal(AppUser user)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        return new ClaimsPrincipal(identity);
    }
}
