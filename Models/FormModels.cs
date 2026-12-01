using System.ComponentModel.DataAnnotations;

namespace Kyutix.Models;

public class LoginInput
{
    [Required(ErrorMessage = "Please enter your email."), EmailAddress(ErrorMessage = "That doesn't look like an email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your password.")]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; }
}

public class RegisterInput
{
    [Required(ErrorMessage = "What should we call you?"), StringLength(40, MinimumLength = 2, ErrorMessage = "Name must be 2-40 characters.")]
    public string DisplayName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your email."), EmailAddress(ErrorMessage = "That doesn't look like an email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please choose a password."), StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Please confirm your password."), Compare(nameof(Password), ErrorMessage = "Passwords don't match.")]
    public string ConfirmPassword { get; set; } = "";

    [Required]
    public string Role { get; set; } = Roles.Buyer;

    [StringLength(60, ErrorMessage = "Studio name is too long.")]
    public string? StudioName { get; set; }

    [StringLength(300, ErrorMessage = "Keep your bio under 300 characters.")]
    public string? Bio { get; set; }
}

public class DesignInput
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Give your design a cute name."), StringLength(60, ErrorMessage = "Max 60 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Tell people about the design."), StringLength(500, ErrorMessage = "Max 500 characters.")]
    public string Description { get; set; } = "";

    public DesignCategory Category { get; set; } = DesignCategory.Hands;

    [Range(1, 1_000_000, ErrorMessage = "Enter a price above 0.")]
    public int PriceAmount { get; set; } = 500;

    [Range(15, 480, ErrorMessage = "Duration must be 15-480 minutes.")]
    public int DurationMinutes { get; set; } = 60;

    // Only used when the artist picks one of the built-in illustrations.
    public string PresetTheme { get; set; } = "strawberry-milk";
    public int PresetTone { get; set; } = 1;
}
