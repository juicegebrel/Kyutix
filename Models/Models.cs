namespace Kyutix.Models;

public static class Roles
{
    public const string Buyer = "Buyer";
    public const string Seller = "Seller";
}

public enum DesignCategory
{
    Hands, // manicure
    Feet   // pedicure
}

public enum AppointmentStatus
{
    Pending,
    Confirmed,
    Declined,
    Cancelled,
    Completed
}

public class AppUser
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.Buyer;
    public string? StudioName { get; set; }
    public string? Bio { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Design> Designs { get; set; } = new();
}

public class Design
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public AppUser Seller { get; set; } = null!;

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DesignCategory Category { get; set; }

    /// <summary>Price in whole currency units (kept as int so SQLite can sort it).</summary>
    public int PriceAmount { get; set; }
    public int DurationMinutes { get; set; } = 60;

    public string ImageUrl { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public bool IsVisible { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Appointment
{
    public int Id { get; set; }

    public int DesignId { get; set; }
    public Design Design { get; set; } = null!;

    public int BuyerId { get; set; }
    public AppUser Buyer { get; set; } = null!;

    public int SellerId { get; set; }
    public AppUser Seller { get; set; } = null!;

    /// <summary>Local (server) time of the appointment.</summary>
    public DateTime StartsAt { get; set; }
    public int DurationMinutes { get; set; }

    /// <summary>Price at the time of booking.</summary>
    public int PriceAmount { get; set; }

    public string? Notes { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime EndsAt => StartsAt.AddMinutes(DurationMinutes);
}
