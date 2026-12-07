using Kyutix.Models;
using Kyutix.Services;
using Microsoft.EntityFrameworkCore;

namespace Kyutix.Data;

public static class DbSeeder
{
    public const string DemoPassword = "Kyutix123!";

    public static async Task SeedAsync(IServiceProvider services, bool seedDemoData)
    {
        using var scope = services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await factory.CreateDbContextAsync();

        await db.Database.EnsureCreatedAsync();
        await EnsureSchemaAsync(db);
        if (!seedDemoData || await db.Users.AnyAsync()) return;

        AppUser Seller(string email, string name, string studio, string bio) => new()
        {
            Email = email, DisplayName = name, StudioName = studio, Bio = bio,
            Role = Roles.Seller, PasswordHash = PasswordHelper.Hash(DemoPassword),
        };

        var mika = Seller("mika@kyutix.test", "Mika", "Mika's Nail Nook",
            "Soft, sparkly and sweet. I love kawaii minis, pastel gels and tiny hand-painted charms. Every set comes with a little treat!");
        var bea = Seller("bea@kyutix.test", "Bea", "Bea Bea Beauty Bar",
            "Glam pedicures and chrome-y cat-eye magic. Come for the spa foot soak, stay for the sparkle.");
        var tala = Seller("tala@kyutix.test", "Tala", "Tala Tips & Toes",
            "Minimal-cute designs for everyday wear. French twists, daisies and fruity pastels are my thing.");

        var buyer = new AppUser
        {
            Email = "buyer@kyutix.test", DisplayName = "Demo Customer",
            Role = Roles.Buyer, PasswordHash = PasswordHelper.Hash(DemoPassword),
        };

        db.Users.AddRange(mika, bea, tala, buyer);
        await db.SaveChangesAsync();

        var now = DateTime.UtcNow;
        var n = 0;
        Design D(AppUser s, string title, string desc, DesignCategory cat, string imageFile, int price, int mins) => new()
        {
            SellerId = s.Id, Title = title, Description = desc, Category = cat,
            PriceAmount = price, DurationMinutes = mins,
            ImageUrl = $"/images/designs/{imageFile}",
            CreatedAt = now.AddMinutes(-(n++) * 7),
        };

        var H = DesignCategory.Hands;
        var F = DesignCategory.Feet;

        db.Designs.AddRange(
            D(mika, "Teal Marble Stilettos", "Long stiletto nails with teal and lavender marble swirls, 3D white flowers and rhinestones.", H, "teal-marble-stilettos.png", 500, 60),
            D(bea, "Magenta Blossom", "Bold magenta pedicure and matching manicure, with white flower accents on the big toe and one finger.", F, "magenta-blossom.png", 800, 90),
            D(tala, "Black Vine Tips", "Almond nails with sheer nude bases, black French tips and fine black floral vines, plus a small butterfly.", H, "black-vine-tips.png", 700, 80),
            D(mika, "Burgundy Ombré", "Matte square nails fading from soft blush to deep wine red at the tips.", H, "burgundy-ombre.png", 500, 50),
            D(bea, "Bridal White & Gold Leaf", "Clean white toes with a sheer nude big toe, delicate white leaf art and gold foil.", F, "bridal-white-gold-leaf.png", 750, 80),
            D(tala, "Spring Meadow", "Milky white almond nails hand-painted with tulips, daffodils, tiny pink blossoms and little bees.", H, "spring-meadow.png", 900, 75),
            D(mika, "Candy Cane Stripes", "Short almond nails in glossy red and white diagonal stripes, a festive Christmas look.", H, "candy-cane-stripes.png", 850, 95),
            D(bea, "Glossy Tangerine", "Long almond nails in a sheer orange jelly polish, with a row of crystals on two accent nails.", H, "glossy-tangerine.png", 800, 80),
            D(tala, "Sunny Side Up", "Bright yellow toes, with a fried egg design on the big toe.", F, "sunny-side-up.png", 650, 75),
            D(mika, "Bubblegum Pink", "A simple, glossy light pink pedicure on short square nails.", F, "bubblegum-pink.png", 600, 50),
            D(bea, "Pastel Daisy", "Mint, pink, blue, yellow and green toes, with a small white daisy on the big toe.", F, "pastel-daisy.png", 700, 80),
            D(tala, "Celestial Black & White", "Alternating black and white nails with hand-drawn moons and stars.", H, "celestial-black-white.png", 680, 70),
            D(mika, "Black Daisy French", "White French tips with black daisies and gold bead centers on a sheer nude base.", F, "black-daisy-french.png", 700, 80),
            D(bea, "Sage Gold Swirl", "Square nude nails with sage green swooping curves and fine gold glitter lines.", H, "sage-gold-swirl.png", 720, 75),
            D(tala, "Chocolate Stars", "Glossy dark brown toes with silver star accents on the big toes and glitter on the second toes.", F, "chocolate-stars.png", 600, 70),
            D(mika, "Orchid Dream", "Orchid pink toes with white big toes, each with a watercolor purple flower and a beaded center.", F, "orchid-dream.png", 880, 90)
        );

        await db.SaveChangesAsync();
    }

    private static async Task EnsureSchemaAsync(AppDbContext db)
    {
        await db.Database.OpenConnectionAsync();
        try
        {
            var conn = db.Database.GetDbConnection();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA table_info('Designs');";
            await using var reader = await cmd.ExecuteReaderAsync();

            var hasIsVisible = false;
            while (await reader.ReadAsync())
            {
                if (string.Equals(reader.GetString(1), "IsVisible", StringComparison.OrdinalIgnoreCase))
                {
                    hasIsVisible = true;
                    break;
                }
            }

            if (!hasIsVisible)
            {
                await reader.CloseAsync();
                await db.Database.ExecuteSqlRawAsync(
                    "ALTER TABLE Designs ADD COLUMN IsVisible INTEGER NOT NULL DEFAULT 1;");
                await db.Database.ExecuteSqlRawAsync(
                    "CREATE INDEX IF NOT EXISTS IX_Designs_IsActive_IsVisible_Category ON Designs (IsActive, IsVisible, Category);");
            }
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }
}
