using Kyutix.Data;
using Kyutix.Models;
using Microsoft.EntityFrameworkCore;

namespace Kyutix.Services;

public record ArtistSummary(AppUser Artist, int DesignCount, string? CoverImage);

public class DesignService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<List<Design>> SearchAsync(DesignCategory? category = null, string? search = null, string? sort = null, int? sellerId = null, int? take = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        IQueryable<Design> query = db.Designs.AsNoTracking().Include(d => d.Seller).Where(d => d.IsActive && d.IsVisible);

        if (category.HasValue)
        {
            var cat = category.Value;
            query = query.Where(d => d.Category == cat);
        }

        if (sellerId.HasValue)
        {
            var sid = sellerId.Value;
            query = query.Where(d => d.SellerId == sid);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(d => d.Title.ToLower().Contains(term)
                                  || d.Description.ToLower().Contains(term)
                                  || d.Seller.DisplayName.ToLower().Contains(term)
                                  || (d.Seller.StudioName != null && d.Seller.StudioName.ToLower().Contains(term)));
        }

        query = sort switch
        {
            "price-asc" => query.OrderBy(d => d.PriceAmount).ThenBy(d => d.Id),
            "price-desc" => query.OrderByDescending(d => d.PriceAmount).ThenBy(d => d.Id),
            _ => query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id),
        };

        if (take.HasValue) query = query.Take(take.Value);
        return await query.ToListAsync();
    }

    public async Task<Design?> GetAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Designs.AsNoTracking().Include(d => d.Seller)
            .FirstOrDefaultAsync(d => d.Id == id && d.IsActive && d.IsVisible);
    }

    /// <summary>Returns a seller's own active designs (including ones they can edit).</summary>
    public async Task<List<Design>> GetOwnedAsync(int sellerId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Designs.AsNoTracking()
            .Where(d => d.SellerId == sellerId && d.IsActive)
            .OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id)
            .ToListAsync();
    }

    public async Task<Design?> GetOwnedAsync(int sellerId, int designId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Designs.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == designId && d.SellerId == sellerId && d.IsActive);
    }

    public async Task<Design> SaveAsync(int sellerId, DesignInput input, string imageUrl)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        Design design;
        if (input.Id.HasValue)
        {
            design = await db.Designs.FirstOrDefaultAsync(d => d.Id == input.Id.Value && d.SellerId == sellerId)
                     ?? throw new InvalidOperationException("Design not found.");
        }
        else
        {
            design = new Design { SellerId = sellerId };
            db.Designs.Add(design);
        }

        design.Title = input.Title.Trim();
        design.Description = input.Description.Trim();
        design.Category = input.Category;
        design.PriceAmount = input.PriceAmount;
        design.DurationMinutes = input.DurationMinutes;
        design.ImageUrl = imageUrl;
        design.IsActive = true;
        design.IsVisible = input.IsVisible;

        await db.SaveChangesAsync();
        return design;
    }

    /// <summary>Updates whether a seller's design is visible to buyers.</summary>
    public async Task<bool> SetVisibilityAsync(int sellerId, int designId, bool isVisible)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var design = await db.Designs.FirstOrDefaultAsync(d => d.Id == designId && d.SellerId == sellerId && d.IsActive);
        if (design is null) return false;
        design.IsVisible = isVisible;
        await db.SaveChangesAsync();
        return true;
    }

    /// <summary>Archives a design (hides it from the gallery but keeps booking history intact).</summary>
    public async Task<bool> ArchiveAsync(int sellerId, int designId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var design = await db.Designs.FirstOrDefaultAsync(d => d.Id == designId && d.SellerId == sellerId);
        if (design is null) return false;
        design.IsActive = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<List<ArtistSummary>> GetArtistsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        var artists = await db.Users.AsNoTracking()
            .Where(u => u.Role == Roles.Seller)
            .OrderBy(u => u.DisplayName)
            .ToListAsync();

        var designs = await db.Designs.AsNoTracking()
            .Where(d => d.IsActive && d.IsVisible)
            .OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id)
            .Select(d => new { d.SellerId, d.ImageUrl })
            .ToListAsync();

        return artists.Select(a =>
        {
            var mine = designs.Where(d => d.SellerId == a.Id).ToList();
            return new ArtistSummary(a, mine.Count, mine.FirstOrDefault()?.ImageUrl);
        }).ToList();
    }

    public async Task<AppUser?> GetArtistAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id && u.Role == Roles.Seller);
    }
}
