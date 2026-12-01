using Kyutix.Models;

namespace Kyutix.Services;

public record ArtTheme(string Key, string Name, string Emoji);
public record ArtTone(int Id, string Name);

/// <summary>The built-in illustrated nail-art presets that live in wwwroot/images/designs.</summary>
public static class ArtLibrary
{
    public static readonly IReadOnlyList<ArtTheme> Themes =
    [
        new("strawberry-milk", "Strawberry Milk", "🍓"),
        new("bubblegum-french", "Bubblegum French", "🎀"),
        new("lavender-dreams", "Lavender Dreams", "💜"),
        new("peach-daisy", "Peach Daisy", "🌼"),
        new("mint-choco", "Mint Choco", "🍃"),
        new("cherry-pop", "Cherry Pop", "🍒"),
        new("cat-eye-glam", "Cat-Eye Glam", "😻"),
        new("cotton-candy", "Cotton Candy", "☁️"),
    ];

    public static readonly IReadOnlyList<ArtTone> Tones =
    [
        new(1, "Light"),
        new(2, "Medium"),
        new(3, "Deep"),
    ];

    public static string Url(DesignCategory category, string themeKey, int tone)
    {
        var kind = category == DesignCategory.Hands ? "hand" : "foot";
        if (!Themes.Any(t => t.Key == themeKey)) themeKey = Themes[0].Key;
        if (tone < 1 || tone > 3) tone = 1;
        return $"/images/designs/{kind}-{themeKey}-{tone}.svg";
    }
}
