namespace Rafenely.UI.Foundation.Abstractions;

/// <summary>
/// Built-in font family presets built exclusively from clean system font stacks without external downloads.
/// </summary>
public enum FontFamilyPreset
{
    /// <summary>
    /// Native platform sans-serif stack (default).
    /// </summary>
    System = 0,

    /// <summary>
    /// Warm humanist sans-serif stack suited for approachable interfaces and comfortable reading.
    /// </summary>
    Humanist = 1,

    /// <summary>
    /// Classic editorial serif stack optimized for long-form reading and notes.
    /// </summary>
    Editorial = 2,

    /// <summary>
    /// Technical monospace stack suited for terminals, logs, and source code.
    /// </summary>
    Mono = 3
}

/// <summary>
/// Named scale presets for global or per-surface typography sizing.
/// </summary>
public enum FontScalePreset
{
    /// <summary>
    /// Compact typography scale (<c>0.90</c>).
    /// </summary>
    Compact = 0,

    /// <summary>
    /// Standard default typography scale (<c>1.00</c>).
    /// </summary>
    Normal = 1,

    /// <summary>
    /// Enlarged typography scale (<c>1.15</c>).
    /// </summary>
    Large = 2,

    /// <summary>
    /// Extra-large accessibility-friendly typography scale (<c>1.25</c>).
    /// </summary>
    ExtraLarge = 3
}

/// <summary>
/// Identifies a logical typography surface that can either inherit global settings or define an override.
/// </summary>
public enum AppearanceSurface
{
    /// <summary>
    /// General chrome, controls, buttons, navigation, and forms.
    /// </summary>
    Ui = 0,

    /// <summary>
    /// Long-form reading, documents, and notes content.
    /// </summary>
    Reading = 1,

    /// <summary>
    /// Technical output, terminals, logs, diffs, and code blocks.
    /// </summary>
    Terminal = 2
}

/// <summary>
/// Optional typography override applied to a specific <see cref="AppearanceSurface"/>.
/// A <see langword="null"/> property indicates that the surface inherits the global default.
/// </summary>
/// <param name="FontFamily">Optional surface-specific font family override, or <see langword="null"/> to inherit.</param>
/// <param name="FontScale">Optional surface-specific font scale multiplier (<c>0.80</c> to <c>1.40</c>), or <see langword="null"/> to inherit.</param>
public sealed record SurfaceTypographyOverride(
    FontFamilyPreset? FontFamily = null,
    double? FontScale = null)
{
    /// <summary>
    /// Shared empty instance representing full inheritance from global typography settings.
    /// </summary>
    public static SurfaceTypographyOverride Empty { get; } = new();

    /// <summary>
    /// Gets a value indicating whether at least one typography property overrides the global setting.
    /// </summary>
    public bool HasOverrides => FontFamily.HasValue || FontScale.HasValue;

    /// <summary>
    /// Returns a normalized copy with any invalid enum value cleared and any scale clamped to the safe range.
    /// </summary>
    /// <returns>A sanitized <see cref="SurfaceTypographyOverride"/> instance.</returns>
    public SurfaceTypographyOverride Normalize()
    {
        var normalizedFamily = FontFamily.HasValue && Enum.IsDefined(FontFamily.Value)
            ? FontFamily
            : null;

        double? normalizedScale = FontScale.HasValue && double.IsFinite(FontScale.Value) && FontScale.Value > 0
            ? AppearanceTypographyDefaults.ClampScale(FontScale.Value)
            : null;

        return normalizedFamily == FontFamily && normalizedScale == FontScale
            ? this
            : new SurfaceTypographyOverride(normalizedFamily, normalizedScale);
    }
}

/// <summary>
/// Constants and conversion helpers for Rafenely typography presets, scale bounds, and CSS font stacks.
/// </summary>
public static class AppearanceTypographyDefaults
{
    /// <summary>
    /// Minimum allowed typography scale multiplier (<c>0.80</c>).
    /// </summary>
    public const double MinFontScale = 0.80;

    /// <summary>
    /// Default typography scale multiplier (<c>1.00</c>).
    /// </summary>
    public const double DefaultFontScale = 1.00;

    /// <summary>
    /// Maximum allowed typography scale multiplier (<c>1.40</c>).
    /// </summary>
    public const double MaxFontScale = 1.40;

    /// <summary>
    /// CSS font stack for <see cref="FontFamilyPreset.System"/>.
    /// </summary>
    public const string SystemFontStack =
        "-apple-system, BlinkMacSystemFont, \"Segoe UI\", Roboto, Inter, \"Helvetica Neue\", Arial, sans-serif";

    /// <summary>
    /// CSS font stack for <see cref="FontFamilyPreset.Humanist"/>.
    /// </summary>
    public const string HumanistFontStack =
        "\"Avenir Next\", \"Segoe UI\", \"Trebuchet MS\", \"Gill Sans\", Cantarell, Ubuntu, sans-serif";

    /// <summary>
    /// CSS font stack for <see cref="FontFamilyPreset.Editorial"/>.
    /// </summary>
    public const string EditorialFontStack =
        "Georgia, \"Iowan Old Style\", \"Palatino Linotype\", Cambria, \"Times New Roman\", serif";

    /// <summary>
    /// CSS font stack for <see cref="FontFamilyPreset.Mono"/>.
    /// </summary>
    public const string MonoFontStack =
        "ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, \"Liberation Mono\", monospace";

    /// <summary>
    /// Converts a <see cref="FontScalePreset"/> into its numeric scale multiplier.
    /// </summary>
    /// <param name="preset">The typography scale preset.</param>
    /// <returns>The scale multiplier corresponding to <paramref name="preset"/>.</returns>
    public static double ToScale(FontScalePreset preset) => preset switch
    {
        FontScalePreset.Compact => 0.90,
        FontScalePreset.Normal => 1.00,
        FontScalePreset.Large => 1.15,
        FontScalePreset.ExtraLarge => 1.25,
        _ => DefaultFontScale
    };

    /// <summary>
    /// Matches a numeric scale multiplier to a named <see cref="FontScalePreset"/>, if within floating-point tolerance.
    /// </summary>
    /// <param name="scale">The numeric scale multiplier.</param>
    /// <returns>The matching <see cref="FontScalePreset"/>, or <see langword="null"/> for custom fine-grained values.</returns>
    public static FontScalePreset? MatchScalePreset(double scale)
    {
        const double tolerance = 0.005;

        if (Math.Abs(scale - 0.90) <= tolerance)
        {
            return FontScalePreset.Compact;
        }

        if (Math.Abs(scale - 1.00) <= tolerance)
        {
            return FontScalePreset.Normal;
        }

        if (Math.Abs(scale - 1.15) <= tolerance)
        {
            return FontScalePreset.Large;
        }

        if (Math.Abs(scale - 1.25) <= tolerance)
        {
            return FontScalePreset.ExtraLarge;
        }

        return null;
    }

    /// <summary>
    /// Clamps a scale multiplier into the safe bounded range [<see cref="MinFontScale"/>, <see cref="MaxFontScale"/>]
    /// rounded to two decimal places. Non-finite or non-positive values fall back to <see cref="DefaultFontScale"/>.
    /// </summary>
    /// <param name="scale">The candidate scale multiplier.</param>
    /// <returns>A safe, bounded scale multiplier.</returns>
    public static double ClampScale(double scale)
    {
        if (!double.IsFinite(scale) || scale <= 0)
        {
            return DefaultFontScale;
        }

        var clamped = Math.Clamp(scale, MinFontScale, MaxFontScale);
        return Math.Round(clamped, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Resolves the CSS <c>font-family</c> value for the given <see cref="FontFamilyPreset"/>.
    /// </summary>
    /// <param name="preset">The font family preset.</param>
    /// <returns>The clean system CSS font stack.</returns>
    public static string GetCssFontStack(FontFamilyPreset preset) => preset switch
    {
        FontFamilyPreset.Humanist => HumanistFontStack,
        FontFamilyPreset.Editorial => EditorialFontStack,
        FontFamilyPreset.Mono => MonoFontStack,
        _ => SystemFontStack
    };

    /// <summary>
    /// Returns the canonical lowercase CSS/data identifier for a <see cref="FontFamilyPreset"/>.
    /// </summary>
    /// <param name="preset">The font family preset.</param>
    /// <returns>A normalized lowercase identifier.</returns>
    public static string ToKey(FontFamilyPreset preset) => preset switch
    {
        FontFamilyPreset.Humanist => "humanist",
        FontFamilyPreset.Editorial => "editorial",
        FontFamilyPreset.Mono => "mono",
        _ => "system"
    };

    /// <summary>
    /// Returns the canonical lowercase CSS/data identifier for a <see cref="FontScalePreset"/>.
    /// </summary>
    /// <param name="preset">The font scale preset.</param>
    /// <returns>A normalized lowercase kebab-case identifier.</returns>
    public static string ToKey(FontScalePreset preset) => preset switch
    {
        FontScalePreset.Compact => "compact",
        FontScalePreset.Large => "large",
        FontScalePreset.ExtraLarge => "extra-large",
        _ => "normal"
    };
}
