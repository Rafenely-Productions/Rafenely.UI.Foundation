namespace Rafenely.UI.Foundation.Abstractions;

/// <summary>
/// Canonical <see cref="IPreferencesStore"/> keys used to persist appearance preferences.
/// </summary>
public static class AppearancePreferenceKeys
{
    /// <summary>
    /// Preference key for the active theme (matches legacy <c>RafenelyUIOptions.ThemePreferenceKey</c>).
    /// </summary>
    public const string Theme = "rafenely.theme";

    /// <summary>
    /// Preference key for the selected vibe pack identifier.
    /// </summary>
    public const string VibePack = "rafenely.appearance.vibe";

    /// <summary>
    /// Preference key for the global font family preset.
    /// </summary>
    public const string FontFamily = "rafenely.appearance.font.family";

    /// <summary>
    /// Preference key for the global font scale multiplier.
    /// </summary>
    public const string FontScale = "rafenely.appearance.font.scale";

    /// <summary>
    /// Preference key for the optional UI surface font family override.
    /// </summary>
    public const string UiFontFamily = "rafenely.appearance.surface.ui.font.family";

    /// <summary>
    /// Preference key for the optional UI surface font scale override.
    /// </summary>
    public const string UiFontScale = "rafenely.appearance.surface.ui.font.scale";

    /// <summary>
    /// Preference key for the optional reading/notes surface font family override.
    /// </summary>
    public const string ReadingFontFamily = "rafenely.appearance.surface.reading.font.family";

    /// <summary>
    /// Preference key for the optional reading/notes surface font scale override.
    /// </summary>
    public const string ReadingFontScale = "rafenely.appearance.surface.reading.font.scale";

    /// <summary>
    /// Preference key for the optional terminal/code surface font family override.
    /// </summary>
    public const string TerminalFontFamily = "rafenely.appearance.surface.terminal.font.family";

    /// <summary>
    /// Preference key for the optional terminal/code surface font scale override.
    /// </summary>
    public const string TerminalFontScale = "rafenely.appearance.surface.terminal.font.scale";

    /// <summary>
    /// Preference key for the navigation layout mode.
    /// </summary>
    public const string NavigationLayoutMode = "rafenely.appearance.nav.mode";

    /// <summary>
    /// Preference key for the UI spacing density.
    /// </summary>
    public const string Density = "rafenely.appearance.density";

    /// <summary>
    /// All appearance preference keys managed by <see cref="IRafenelyAppearanceService"/>.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Theme,
        VibePack,
        FontFamily,
        FontScale,
        UiFontFamily,
        UiFontScale,
        ReadingFontFamily,
        ReadingFontScale,
        TerminalFontFamily,
        TerminalFontScale,
        NavigationLayoutMode,
        Density
    ];
}

/// <summary>
/// Reactive service that loads, persists, validates, and broadcasts visual appearance preferences
/// backed by <see cref="IPreferencesStore"/>.
/// </summary>
public interface IRafenelyAppearanceService
{
    /// <summary>
    /// Gets the current immutable appearance state.
    /// </summary>
    RafenelyAppearanceState Current { get; }

    /// <summary>
    /// Gets the resolved <see cref="VibePackDefinition"/> matching <see cref="Current"/>.
    /// </summary>
    VibePackDefinition ActiveVibePack { get; }

    /// <summary>
    /// Occurs whenever any appearance property changes so layouts and views can re-render immediately.
    /// </summary>
    event Action? Changed;

    /// <summary>
    /// Reloads the appearance state from <see cref="IPreferencesStore"/> and raises <see cref="Changed"/> if it differs.
    /// </summary>
    void Reload();

    /// <summary>
    /// Validates, persists, and applies a complete <see cref="RafenelyAppearanceState"/> snapshot.
    /// </summary>
    /// <param name="state">The desired appearance state.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task UpdateAsync(RafenelyAppearanceState state);

    /// <summary>
    /// Updates and persists the active theme (<c>"dark"</c> or <c>"light"</c>).
    /// </summary>
    /// <param name="theme">The requested theme identifier.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetThemeAsync(string theme);

    /// <summary>
    /// Updates and persists the active vibe pack by its identifier.
    /// </summary>
    /// <param name="vibePackId">The identifier of a registered vibe pack.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetVibePackAsync(string vibePackId);

    /// <summary>
    /// Updates and persists the global font family preset.
    /// </summary>
    /// <param name="fontFamily">The global font family preset.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetFontFamilyAsync(FontFamilyPreset fontFamily);

    /// <summary>
    /// Updates and persists the global font scale multiplier (clamped to [<c>0.80</c>, <c>1.40</c>]).
    /// </summary>
    /// <param name="scale">The desired scale multiplier.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetFontScaleAsync(double scale);

    /// <summary>
    /// Updates and persists the global font scale from a named <see cref="FontScalePreset"/>.
    /// </summary>
    /// <param name="preset">The scale preset to apply.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetFontScalePresetAsync(FontScalePreset preset);

    /// <summary>
    /// Updates and persists the optional typography override for a specific <see cref="AppearanceSurface"/>.
    /// </summary>
    /// <param name="surface">The surface to update.</param>
    /// <param name="typographyOverride">The override values, where <see langword="null"/> inherits global defaults.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetSurfaceTypographyAsync(AppearanceSurface surface, SurfaceTypographyOverride typographyOverride);

    /// <summary>
    /// Updates and persists the navigation chrome layout mode.
    /// </summary>
    /// <param name="mode">The navigation layout mode.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetNavigationLayoutModeAsync(NavigationLayoutMode mode);

    /// <summary>
    /// Updates and persists the UI density mode.
    /// </summary>
    /// <param name="density">The UI density setting.</param>
    /// <returns>A completed task once persisted and broadcast.</returns>
    Task SetDensityAsync(UiDensity density);

    /// <summary>
    /// Clears all persisted appearance preferences and restores Foundation defaults.
    /// </summary>
    /// <returns>A completed task once reset and broadcast.</returns>
    Task ResetToDefaultsAsync();

    /// <summary>
    /// Generates the deterministic CSS custom property string for the current state.
    /// </summary>
    /// <returns>An inline CSS style string defining <c>--rafenely-*</c> typography and scale variables.</returns>
    string GetInlineCssVariables();
}
