namespace Kyutix.Components.Shared;

/// <summary>
/// Shared Tailwind class strings so every button, card and input in the app looks consistent.
/// (Tailwind's Play CDN reads classes from the live DOM, so strings defined in C# work fine.)
/// </summary>
public static class Ui
{
    private const string BtnBase =
        "inline-flex items-center justify-center gap-2 rounded-full px-6 py-3 font-display text-base font-semibold " +
        "transition duration-150 focus:outline-none focus-visible:ring-4 focus-visible:ring-blush-200 " +
        "disabled:cursor-not-allowed disabled:opacity-50 disabled:hover:translate-y-0 ";

    public const string BtnPrimary = BtnBase +
        "bg-blush-500 text-white shadow-btn hover:-translate-y-0.5 hover:bg-blush-600 active:translate-y-1 active:shadow-none";

    public const string BtnSecondary = BtnBase +
        "bg-lilac-200 text-plum-700 shadow-btn-lilac hover:-translate-y-0.5 hover:bg-lilac-300 active:translate-y-1 active:shadow-none";

    public const string BtnGhost = BtnBase +
        "border-2 border-blush-200 bg-white text-blush-700 hover:-translate-y-0.5 hover:bg-blush-50 active:translate-y-0.5";

    public const string BtnSmall =
        "inline-flex items-center justify-center gap-1.5 rounded-full px-4 py-2 font-display text-sm font-semibold transition duration-150 " +
        "focus:outline-none focus-visible:ring-4 focus-visible:ring-blush-200 disabled:cursor-not-allowed disabled:opacity-50 ";

    public const string BtnSmallPrimary = BtnSmall + "bg-blush-500 text-white hover:bg-blush-600";
    public const string BtnSmallMint = BtnSmall + "bg-mint-200 text-mint-700 hover:bg-mint-500 hover:text-white";
    public const string BtnSmallGhost = BtnSmall + "border-2 border-blush-200 bg-white text-blush-700 hover:bg-blush-50";
    public const string BtnSmallDanger = BtnSmall + "bg-blush-100 text-blush-800 hover:bg-blush-200";

    public const string Card = "rounded-3xl border-2 border-blush-100 bg-white shadow-card";

    public const string InputBase =
        "rounded-2xl border-2 border-blush-200 bg-blush-50/60 px-4 py-3 font-semibold text-plum-800 " +
        "placeholder:font-normal placeholder:text-plum-600/50 transition focus:border-blush-400 focus:bg-white focus:outline-none focus:ring-4 focus:ring-blush-100";

    public const string Input = "w-full " + InputBase;

    public const string Label = "mb-1.5 block font-display text-sm font-semibold text-plum-700";

    public const string Chip =
        "inline-flex items-center gap-1.5 rounded-full border-2 px-4 py-1.5 font-display text-sm font-semibold transition ";

    public const string ChipOn = Chip + "border-blush-500 bg-blush-500 text-white shadow-btn-soft";
    public const string ChipOff = Chip + "border-blush-200 bg-white text-blush-700 hover:bg-blush-50";

    public const string PageTitle = "font-display text-3xl font-bold text-plum-800 sm:text-4xl";
    public const string AlertError = "rounded-2xl border-2 border-blush-300 bg-blush-50 px-4 py-3 text-sm font-bold text-blush-800";
    public static string Initial(string? name)
        => string.IsNullOrWhiteSpace(name) ? "?" : name.Trim()[..1].ToUpperInvariant();

    public const string AlertOk = "rounded-2xl border-2 border-mint-200 bg-mint-100 px-4 py-3 text-sm font-bold text-mint-700";
}
