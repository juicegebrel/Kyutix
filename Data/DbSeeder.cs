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
        Design D(AppUser s, string title, string desc, DesignCategory cat, string theme, int tone, int price, int mins) => new()
        {
            SellerId = s.Id, Title = title, Description = desc, Category = cat,
            PriceAmount = price, DurationMinutes = mins,
            ImageUrl = ArtLibrary.Url(cat, theme, tone),
            CreatedAt = now.AddMinutes(-(n++) * 7),
        };

        var H = DesignCategory.Hands;
        var F = DesignCategory.Feet;

        db.Designs.AddRange(
            D(mika, "Strawberry Milk Hearts", "Milky strawberry-pink gel with tiny white hearts on every nail. Glossy, sweet and totally date-night ready.", H, "strawberry-milk", 1, 650, 75),
            D(bea, "Lavender Sparkle Toes", "Dreamy lilac polish with twinkly little star accents. Includes a relaxing soak and shea-butter foot massage.", F, "lavender-dreams", 2, 800, 90),
            D(tala, "Peach Daisy Garden", "Peachy-pink base with hand-painted white daisies. Fresh, sunny and perfect for spring.", H, "peach-daisy", 3, 700, 80),
            D(mika, "Mint Choco Chip", "Cool mint gel dotted with chocolate chips. Looks good enough to eat (please don't).", H, "mint-choco", 1, 600, 70),
            D(bea, "Cherry Pop Pedi", "Juicy cherry-red toes with playful white polka dots. A confidence boost for sandal season!", F, "cherry-pop", 2, 750, 80),
            D(tala, "Bubblegum French Twist", "A softer take on the classic French: milky pink with crisp white tips. Goes with everything.", H, "bubblegum-french", 2, 550, 60),
            D(mika, "Cotton Candy Clouds", "Pink-to-baby-blue ombre with glittery sparkles. Like a pastel sky on your fingertips.", H, "cotton-candy", 3, 850, 95),
            D(bea, "Cat-Eye Glam Hands", "Magnetic cat-eye gel with a shimmering ribbon of light that dances when you move.", H, "cat-eye-glam", 1, 900, 90),
            D(tala, "Strawberry Milk Toes", "The same sweet strawberry hearts, but for your toes! Includes callus care and a cuticle treat.", F, "strawberry-milk", 2, 650, 75),
            D(mika, "Cotton Candy Pedi", "Pastel ombre toes with a sprinkle of glitter. Instant beach-day mood.", F, "cotton-candy", 1, 780, 85),
            D(bea, "Mint Choco Toes", "Refreshing mint polish with choco-chip dots. Pairs perfectly with a spa foot soak.", F, "mint-choco", 3, 700, 80),
            D(tala, "Lavender French Stars", "Pale lilac with tiny silver stars scattered across every nail.", H, "lavender-dreams", 2, 680, 70),
            D(mika, "Peach Daisy Toes", "Sunny peach pedicure with dainty daisy details on every toe.", F, "peach-daisy", 1, 720, 80),
            D(bea, "Cherry Pop Hands", "Bold cherry-red gel with glossy polka dots. Classic with a cute twist.", H, "cherry-pop", 3, 620, 65),
            D(tala, "Bubblegum Pedi Bliss", "Soft pink French pedicure with a pretty white tip. Clean, cute and timeless.", F, "bubblegum-french", 1, 600, 70),
            D(mika, "Cat-Eye Glam Toes", "Berry-magenta cat-eye toes with a glowing shimmer line. Instantly glam.", F, "cat-eye-glam", 2, 880, 90)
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
