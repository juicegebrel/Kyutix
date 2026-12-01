using System.Security.Claims;
using System.Security.Cryptography;

namespace Kyutix.Services;

/// <summary>PBKDF2 password hashing (no extra packages needed).</summary>
public static class PasswordHelper
{
    private const int Iterations = 210_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
        return $"v1.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public static bool Verify(string password, string stored)
    {
        try
        {
            var parts = stored.Split('.');
            if (parts.Length != 4 || parts[0] != "v1") return false;
            var iterations = int.Parse(parts[1]);
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException) { return false; }
        catch (OverflowException) { return false; }
    }
}

public static class SafeRedirect
{
    /// <summary>Only allow redirects to local paths (prevents open-redirect attacks).</summary>
    public static string Local(string? url, string fallback = "/")
    {
        if (string.IsNullOrWhiteSpace(url)) return fallback;
        if (!url.StartsWith('/')) return fallback;
        if (url.Length > 1 && (url[1] == '/' || url[1] == '\\')) return fallback;
        return url;
    }
}

public static class PrincipalHelpers
{
    public static int GetUserId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;
}

public class ShopOptions
{
    public string CurrencySymbol { get; set; } = "$";
    public string Price(int amount) => $"{CurrencySymbol}{amount:N0}";
}
