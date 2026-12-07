using Kyutix.Data;
using Kyutix.Models;
using Microsoft.EntityFrameworkCore;

namespace Kyutix.Services;

public record SlotInfo(DateTime Start, bool Available);

public class BookingService(IDbContextFactory<AppDbContext> dbFactory)
{
    /// <summary>Daily appointment start times (local time).</summary>
    public static readonly TimeSpan[] SlotTimes =
    [
        new TimeSpan(9, 0, 0),
        new TimeSpan(10, 30, 0),
        new TimeSpan(13, 0, 0),
        new TimeSpan(14, 30, 0),
        new TimeSpan(16, 0, 0),
    ];

    public const int MaxDaysAhead = 60;

    // Serialises booking writes so two people can't grab the same slot at the same moment.
    private static readonly SemaphoreSlim BookingLock = new(1, 1);

    private static bool Overlaps(DateTime start, int minutes, Appointment other)
        => other.StartsAt < start.AddMinutes(minutes) && start < other.StartsAt.AddMinutes(other.DurationMinutes);

    private static async Task<List<Appointment>> ActiveForDayAsync(AppDbContext db, int sellerId, DateTime day)
    {
        var from = day.Date;
        var to = from.AddDays(1);
        return await db.Appointments.AsNoTracking()
            .Where(a => a.SellerId == sellerId
                        && a.StartsAt >= from && a.StartsAt < to
                        && (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed))
            .ToListAsync();
    }

    public async Task<List<SlotInfo>> GetSlotsAsync(int designId, DateTime date)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var design = await db.Designs.AsNoTracking().FirstOrDefaultAsync(d => d.Id == designId && d.IsActive && d.IsVisible);
        if (design is null) return [];

        var existing = await ActiveForDayAsync(db, design.SellerId, date);
        var now = DateTime.Now;

        return SlotTimes.Select(t =>
        {
            var start = date.Date + t;
            var free = start > now && !existing.Any(e => Overlaps(start, design.DurationMinutes, e));
            return new SlotInfo(start, free);
        }).ToList();
    }

    public async Task<(Appointment? Appointment, string? Error)> BookAsync(int buyerId, int designId, DateTime startsAt, string? notes)
    {
        await BookingLock.WaitAsync();
        try
        {
            await using var db = await dbFactory.CreateDbContextAsync();

            var buyer = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == buyerId);
            if (buyer is null || buyer.Role != Roles.Buyer)
                return (null, "Only customer accounts can book appointments.");

            var design = await db.Designs.FirstOrDefaultAsync(d => d.Id == designId && d.IsActive && d.IsVisible);
            if (design is null)
                return (null, "That design isn't available anymore.");

            if (!SlotTimes.Contains(startsAt.TimeOfDay))
                return (null, "Please pick one of the available time slots.");

            if (startsAt <= DateTime.Now)
                return (null, "That time has already passed - please pick a later slot.");

            if (startsAt.Date > DateTime.Today.AddDays(MaxDaysAhead))
                return (null, $"You can book up to {MaxDaysAhead} days ahead.");

            var existing = await ActiveForDayAsync(db, design.SellerId, startsAt);
            if (existing.Any(e => Overlaps(startsAt, design.DurationMinutes, e)))
                return (null, "Oh no, someone just grabbed that slot! Please pick another one.");

            var trimmedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
            if (trimmedNotes is { Length: > 500 }) trimmedNotes = trimmedNotes[..500];

            var appointment = new Appointment
            {
                DesignId = design.Id,
                BuyerId = buyerId,
                SellerId = design.SellerId,
                StartsAt = startsAt,
                DurationMinutes = design.DurationMinutes,
                PriceAmount = design.PriceAmount,
                Notes = trimmedNotes,
                Status = AppointmentStatus.Pending,
            };

            db.Appointments.Add(appointment);
            await db.SaveChangesAsync();
            return (appointment, null);
        }
        finally
        {
            BookingLock.Release();
        }
    }

    public async Task<List<Appointment>> GetForBuyerAsync(int buyerId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Appointments.AsNoTracking()
            .Include(a => a.Design).Include(a => a.Seller)
            .Where(a => a.BuyerId == buyerId)
            .OrderByDescending(a => a.StartsAt)
            .ToListAsync();
    }

    public async Task<List<Appointment>> GetForSellerAsync(int sellerId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Appointments.AsNoTracking()
            .Include(a => a.Design).Include(a => a.Buyer)
            .Where(a => a.SellerId == sellerId)
            .OrderBy(a => a.StartsAt)
            .ToListAsync();
    }

    /// <summary>Applies a status change if the acting user is allowed to make it. Returns an error message or null.</summary>
    public async Task<string?> UpdateStatusAsync(int appointmentId, int actingUserId, AppointmentStatus newStatus)
    {
        await BookingLock.WaitAsync();
        try
        {
            await using var db = await dbFactory.CreateDbContextAsync();
            var appt = await db.Appointments.FirstOrDefaultAsync(a => a.Id == appointmentId);
            if (appt is null) return "We couldn't find that appointment.";

            var isSeller = appt.SellerId == actingUserId;
            var isBuyer = appt.BuyerId == actingUserId;
            if (!isSeller && !isBuyer) return "You can't change that appointment.";

            var current = appt.Status;
            var allowed = false;

            if (isSeller)
            {
                allowed =
                    (current == AppointmentStatus.Pending && (newStatus == AppointmentStatus.Confirmed || newStatus == AppointmentStatus.Declined))
                    || (current == AppointmentStatus.Confirmed && (newStatus == AppointmentStatus.Completed || newStatus == AppointmentStatus.Cancelled));
            }
            else if (isBuyer)
            {
                allowed = (current == AppointmentStatus.Pending || current == AppointmentStatus.Confirmed)
                          && newStatus == AppointmentStatus.Cancelled;
            }

            if (!allowed) return "That change isn't possible for this appointment right now.";

            appt.Status = newStatus;
            await db.SaveChangesAsync();
            return null;
        }
        finally
        {
            BookingLock.Release();
        }
    }
}
