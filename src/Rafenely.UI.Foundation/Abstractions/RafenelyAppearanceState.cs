using System.Globalization;

namespace Rafenely.UI.Foundation.Abstractions;

/// <summary>
/// Immutable snapshot of all visual appearance preferences managed by Rafenely UI Foundation.
/// </summary>
/// <param name="Theme">Active color theme identifier (<c>"dark"</c> or <c>"light"</c>).</param>
/// <param name="VibePackId">Identifier of the active <see cref="VibePackDefinition"/>.</param>
/// <param name="FontFamily">Global default font family preset.</param>
/// <param name="FontScale">Global font scale multiplier clamped to [<c>0.80</c>, <c>1.40</c>].</param>
/// <param name="UiTypography">Optional typography override for the UI surface.</param>
/// <param name="ReadingTypography">Optional typography override for the reading/notes surface.</param>
/// <param name="TerminalTypography">Optional typography override for the terminal/code surface.</param>
/// <param name="NavigationLayoutMode">Preferred navigation chrome layout mode.</param>
/// <param name="Density">Global spacing and padding density.</param>
public sealed record RafenelyAppearanceState(
    string Theme,
    string VibePackId,
    FontFamilyPreset FontFamily,
    double FontScale,
    SurfaceTypographyOverride UiTypography,
    SurfaceTypographyOverride ReadingTypography,
    SurfaceTypographyOverride TerminalTypography,
    NavigationLayoutMode NavigationLayoutMode,
    UiDensity Density)
{
    /// <summary>
    /// Gets the baseline default appearance state (dark theme, Directo vibe, System font, <c>1.00</c> scale, Auto nav, Comfortable density).
    /// </summary>
    public static RafenelyAppearanceState Default { get; } = new(
        Theme: "dark",
        VibePackId: BuiltInVibePacks.DirectId,
        FontFamily: FontFamilyPreset.System,
        FontScale: AppearanceTypographyDefaults.DefaultFontScale,
        UiTypography: SurfaceTypographyOverride.Empty,
        ReadingTypography: SurfaceTypographyOverride.Empty,
        TerminalTypography: SurfaceTypographyOverride.Empty,
        NavigationLayoutMode: NavigationLayoutMode.Auto,
        Density: UiDensity.Comfortable);

    /// <summary>
    /// Retrieves the <see cref="SurfaceTypographyOverride"/> configured for the specified <paramref name="surface"/>.
    /// </summary>
    /// <param name="surface">The target typography surface.</param>
    /// <returns>The configured <see cref="SurfaceTypographyOverride"/> for <paramref name="surface"/>.</returns>
    public SurfaceTypographyOverride GetSurfaceOverride(AppearanceSurface surface) => surface switch
    {
        AppearanceSurface.Ui => UiTypography,
        AppearanceSurface.Reading => ReadingTypography,
        AppearanceSurface.Terminal => TerminalTypography,
        _ => SurfaceTypographyOverride.Empty
    };

    /// <summary>
    /// Returns a new <see cref="RafenelyAppearanceState"/> with the override for <paramref name="surface"/> updated.
    /// </summary>
    /// <param name="surface">The target typography surface.</param>
    /// <param name="typographyOverride">The new override values (normalized automatically).</param>
    /// <returns>An updated <see cref="RafenelyAppearanceState"/> snapshot.</returns>
    public RafenelyAppearanceState WithSurfaceOverride(
        AppearanceSurface surface,
        SurfaceTypographyOverride typographyOverride)
    {
        ArgumentNullException.ThrowIfNull(typographyOverride);
        var normalized = typographyOverride.Normalize();

        return surface switch
        {
            AppearanceSurface.Ui => this with { UiTypography = normalized },
            AppearanceSurface.Reading => this with { ReadingTypography = normalized },
            AppearanceSurface.Terminal => this with { TerminalTypography = normalized },
            _ => this
        };
    }

    /// <summary>
    /// Resolves the effective <see cref="FontFamilyPreset"/> for <paramref name="surface"/>.
    /// The terminal surface defaults to <see cref="FontFamilyPreset.Mono"/> unless explicitly overridden.
    /// </summary>
    /// <param name="surface">The target typography surface.</param>
    /// <returns>The resolved <see cref="FontFamilyPreset"/>.</returns>
    public FontFamilyPreset ResolveFontFamily(AppearanceSurface surface) => surface switch
    {
        AppearanceSurface.Ui => UiTypography.FontFamily ?? FontFamily,
        AppearanceSurface.Reading => ReadingTypography.FontFamily ?? FontFamily,
        AppearanceSurface.Terminal => TerminalTypography.FontFamily ?? FontFamilyPreset.Mono,
        _ => FontFamily
    };

    /// <summary>
    /// Resolves the effective numeric font scale multiplier for <paramref name="surface"/>.
    /// </summary>
    /// <param name="surface">The target typography surface.</param>
    /// <returns>The effective scale multiplier in the safe bounded range.</returns>
    public double ResolveFontScale(AppearanceSurface surface)
    {
        var rawScale = surface switch
        {
            AppearanceSurface.Ui => UiTypography.FontScale ?? FontScale,
            AppearanceSurface.Reading => ReadingTypography.FontScale ?? FontScale,
            AppearanceSurface.Terminal => TerminalTypography.FontScale ?? FontScale,
            _ => FontScale
        };

        return AppearanceTypographyDefaults.ClampScale(rawScale);
    }

    /// <summary>
    /// Builds the deterministic inline CSS custom property declaration string for this state
    /// using <see cref="CultureInfo.InvariantCulture"/> for numeric scale values.
    /// </summary>
    /// <returns>A semicolon-delimited CSS variable declaration list suitable for an HTML <c>style</c> attribute.</returns>
    public string ToInlineCssVariables()
    {
        var globalScale = FormatScale(AppearanceTypographyDefaults.ClampScale(FontScale));
        var uiScale = FormatScale(ResolveFontScale(AppearanceSurface.Ui));
        var readingScale = FormatScale(ResolveFontScale(AppearanceSurface.Reading));
        var terminalScale = FormatScale(ResolveFontScale(AppearanceSurface.Terminal));

        var uiFont = AppearanceTypographyDefaults.GetCssFontStack(ResolveFontFamily(AppearanceSurface.Ui));
        var readingFont = AppearanceTypographyDefaults.GetCssFontStack(ResolveFontFamily(AppearanceSurface.Reading));
        var monoFont = AppearanceTypographyDefaults.GetCssFontStack(ResolveFontFamily(AppearanceSurface.Terminal));

        return string.Concat(
            "--rafenely-font-scale: ", globalScale, "; ",
            "--rafenely-font-ui: ", uiFont, "; ",
            "--rafenely-font-reading: ", readingFont, "; ",
            "--rafenely-font-mono: ", monoFont, "; ",
            "--rafenely-scale-ui: ", uiScale, "; ",
            "--rafenely-scale-reading: ", readingScale, "; ",
            "--rafenely-scale-terminal: ", terminalScale, ";");
    }

    private static string FormatScale(double scale) =>
        scale.ToString("0.00", CultureInfo.InvariantCulture);
}
