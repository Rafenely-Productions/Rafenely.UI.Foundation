using System.Globalization;
using Rafenely.UI.Foundation.Abstractions;
using Rafenely.UI.Foundation.Configuration;

namespace Rafenely.UI.Foundation.Services;

/// <summary>
/// Default thread-safe reactive implementation of <see cref="IRafenelyAppearanceService"/>
/// backed by <see cref="IPreferencesStore"/> and <see cref="IVibePackRegistry"/>.
/// </summary>
public sealed class RafenelyAppearanceService : IRafenelyAppearanceService
{
    private readonly Lock _sync = new();
    private readonly IPreferencesStore _preferencesStore;
    private readonly IVibePackRegistry _vibePackRegistry;
    private readonly RafenelyUIOptions _options;

    private RafenelyAppearanceState _current;

    /// <summary>
    /// Initializes a new instance of <see cref="RafenelyAppearanceService"/> and loads any persisted preferences.
    /// </summary>
    /// <param name="preferencesStore">Platform-agnostic key-value store for persisting preferences.</param>
    /// <param name="vibePackRegistry">Registry of available vibe packs.</param>
    /// <param name="options">Foundation options providing theme and vibe defaults.</param>
    public RafenelyAppearanceService(
        IPreferencesStore preferencesStore,
        IVibePackRegistry vibePackRegistry,
        RafenelyUIOptions options)
    {
        ArgumentNullException.ThrowIfNull(preferencesStore);
        ArgumentNullException.ThrowIfNull(vibePackRegistry);
        ArgumentNullException.ThrowIfNull(options);

        _preferencesStore = preferencesStore;
        _vibePackRegistry = vibePackRegistry;
        _options = options;

        _current = LoadFromStore();
    }

    /// <inheritdoc />
    public RafenelyAppearanceState Current
    {
        get
        {
            lock (_sync)
            {
                return _current;
            }
        }
    }

    /// <inheritdoc />
    public VibePackDefinition ActiveVibePack => _vibePackRegistry.ResolveOrDefault(Current.VibePackId);

    /// <inheritdoc />
    public event Action? Changed;

    /// <inheritdoc />
    public void Reload()
    {
        var reloaded = LoadFromStore();
        bool changed;

        lock (_sync)
        {
            changed = reloaded != _current;
            _current = reloaded;
        }

        if (changed)
        {
            NotifyChanged();
        }
    }

    /// <inheritdoc />
    public Task UpdateAsync(RafenelyAppearanceState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        var normalized = NormalizeState(state);
        bool changed;

        lock (_sync)
        {
            changed = normalized != _current;
            _current = normalized;
        }

        PersistCompleteState(normalized);

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetThemeAsync(string theme)
    {
        RafenelyAppearanceState next;
        bool changed;

        lock (_sync)
        {
            var pack = _vibePackRegistry.ResolveOrDefault(_current.VibePackId);
            var resolvedTheme = ResolveSupportedTheme(theme, pack);
            next = _current with { Theme = resolvedTheme };
            changed = next != _current;
            _current = next;
        }

        _preferencesStore.Set(RafenelyUIOptions.ThemePreferenceKey, next.Theme);

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetVibePackAsync(string vibePackId)
    {
        RafenelyAppearanceState next;
        bool changed;
        bool themeAdjusted;

        lock (_sync)
        {
            var pack = _vibePackRegistry.ResolveOrDefault(vibePackId);
            var resolvedTheme = ResolveSupportedTheme(_current.Theme, pack);
            themeAdjusted = !string.Equals(resolvedTheme, _current.Theme, StringComparison.Ordinal);

            next = _current with
            {
                VibePackId = pack.Id,
                Theme = resolvedTheme
            };

            changed = next != _current;
            _current = next;
        }

        _preferencesStore.Set(AppearancePreferenceKeys.VibePack, next.VibePackId);
        if (themeAdjusted)
        {
            _preferencesStore.Set(RafenelyUIOptions.ThemePreferenceKey, next.Theme);
        }

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetFontFamilyAsync(FontFamilyPreset fontFamily)
    {
        var normalizedFamily = Enum.IsDefined(fontFamily) ? fontFamily : FontFamilyPreset.System;
        bool changed;

        lock (_sync)
        {
            var next = _current with { FontFamily = normalizedFamily };
            changed = next != _current;
            _current = next;
        }

        _preferencesStore.Set(AppearancePreferenceKeys.FontFamily, AppearanceTypographyDefaults.ToKey(normalizedFamily));

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetFontScaleAsync(double scale)
    {
        var normalizedScale = AppearanceTypographyDefaults.ClampScale(scale);
        bool changed;

        lock (_sync)
        {
            var next = _current with { FontScale = normalizedScale };
            changed = next != _current;
            _current = next;
        }

        _preferencesStore.Set(AppearancePreferenceKeys.FontScale, FormatScale(normalizedScale));

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetFontScalePresetAsync(FontScalePreset preset)
    {
        return SetFontScaleAsync(AppearanceTypographyDefaults.ToScale(preset));
    }

    /// <inheritdoc />
    public Task SetSurfaceTypographyAsync(AppearanceSurface surface, SurfaceTypographyOverride typographyOverride)
    {
        ArgumentNullException.ThrowIfNull(typographyOverride);

        if (!Enum.IsDefined(surface))
        {
            throw new ArgumentOutOfRangeException(nameof(surface), surface, "Unsupported appearance surface.");
        }

        var normalizedOverride = typographyOverride.Normalize();
        bool changed;

        lock (_sync)
        {
            var next = _current.WithSurfaceOverride(surface, normalizedOverride);
            changed = next != _current;
            _current = next;
        }

        PersistSurfaceOverride(surface, normalizedOverride);

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetNavigationLayoutModeAsync(NavigationLayoutMode mode)
    {
        var normalizedMode = Enum.IsDefined(mode) ? mode : NavigationLayoutMode.Auto;
        bool changed;

        lock (_sync)
        {
            var next = _current with { NavigationLayoutMode = normalizedMode };
            changed = next != _current;
            _current = next;
        }

        _preferencesStore.Set(AppearancePreferenceKeys.NavigationLayoutMode, normalizedMode.ToCssAttributeValue());

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetDensityAsync(UiDensity density)
    {
        var normalizedDensity = Enum.IsDefined(density) ? density : UiDensity.Comfortable;
        bool changed;

        lock (_sync)
        {
            var next = _current with { Density = normalizedDensity };
            changed = next != _current;
            _current = next;
        }

        _preferencesStore.Set(AppearancePreferenceKeys.Density, normalizedDensity.ToCssAttributeValue());

        if (changed)
        {
            NotifyChanged();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task ResetToDefaultsAsync()
    {
        var defaults = CreateDefaultState();

        lock (_sync)
        {
            _current = defaults;
        }

        foreach (var key in AppearancePreferenceKeys.All)
        {
            _preferencesStore.Remove(key);
        }

        NotifyChanged();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public string GetInlineCssVariables()
    {
        return Current.ToInlineCssVariables();
    }

    private RafenelyAppearanceState CreateDefaultState()
    {
        var defaultPack = _vibePackRegistry.DefaultPack;
        var defaultTheme = ResolveSupportedTheme(_options.DefaultTheme, defaultPack);

        return RafenelyAppearanceState.Default with
        {
            Theme = defaultTheme,
            VibePackId = defaultPack.Id
        };
    }

    private RafenelyAppearanceState LoadFromStore()
    {
        var rawVibe = _preferencesStore.Get(AppearancePreferenceKeys.VibePack, string.Empty);
        var pack = _vibePackRegistry.ResolveOrDefault(rawVibe);

        var rawTheme = _preferencesStore.Get(RafenelyUIOptions.ThemePreferenceKey, _options.DefaultTheme);
        var theme = ResolveSupportedTheme(rawTheme, pack);

        var rawFontFamily = _preferencesStore.Get(AppearancePreferenceKeys.FontFamily, string.Empty);
        var fontFamily = ParseFontFamily(rawFontFamily) ?? FontFamilyPreset.System;

        var rawFontScale = _preferencesStore.Get(AppearancePreferenceKeys.FontScale, string.Empty);
        var fontScale = ParseScale(rawFontScale) ?? AppearanceTypographyDefaults.DefaultFontScale;

        var uiOverride = LoadSurfaceOverride(
            AppearancePreferenceKeys.UiFontFamily,
            AppearancePreferenceKeys.UiFontScale);

        var readingOverride = LoadSurfaceOverride(
            AppearancePreferenceKeys.ReadingFontFamily,
            AppearancePreferenceKeys.ReadingFontScale);

        var terminalOverride = LoadSurfaceOverride(
            AppearancePreferenceKeys.TerminalFontFamily,
            AppearancePreferenceKeys.TerminalFontScale);

        var rawNavMode = _preferencesStore.Get(AppearancePreferenceKeys.NavigationLayoutMode, string.Empty);
        var navMode = ParseNavigationLayoutMode(rawNavMode);

        var rawDensity = _preferencesStore.Get(AppearancePreferenceKeys.Density, string.Empty);
        var density = ParseDensity(rawDensity);

        return new RafenelyAppearanceState(
            Theme: theme,
            VibePackId: pack.Id,
            FontFamily: fontFamily,
            FontScale: fontScale,
            UiTypography: uiOverride,
            ReadingTypography: readingOverride,
            TerminalTypography: terminalOverride,
            NavigationLayoutMode: navMode,
            Density: density);
    }

    private SurfaceTypographyOverride LoadSurfaceOverride(string familyKey, string scaleKey)
    {
        var rawFamily = _preferencesStore.Get(familyKey, string.Empty);
        var rawScale = _preferencesStore.Get(scaleKey, string.Empty);

        var parsedFamily = ParseFontFamily(rawFamily);
        var parsedScale = ParseScale(rawScale);

        return parsedFamily is null && parsedScale is null
            ? SurfaceTypographyOverride.Empty
            : new SurfaceTypographyOverride(parsedFamily, parsedScale);
    }

    private RafenelyAppearanceState NormalizeState(RafenelyAppearanceState state)
    {
        var pack = _vibePackRegistry.ResolveOrDefault(state.VibePackId);
        var theme = ResolveSupportedTheme(state.Theme, pack);
        var fontFamily = Enum.IsDefined(state.FontFamily) ? state.FontFamily : FontFamilyPreset.System;
        var fontScale = AppearanceTypographyDefaults.ClampScale(state.FontScale);
        var uiOverride = (state.UiTypography ?? SurfaceTypographyOverride.Empty).Normalize();
        var readingOverride = (state.ReadingTypography ?? SurfaceTypographyOverride.Empty).Normalize();
        var terminalOverride = (state.TerminalTypography ?? SurfaceTypographyOverride.Empty).Normalize();
        var navMode = Enum.IsDefined(state.NavigationLayoutMode) ? state.NavigationLayoutMode : NavigationLayoutMode.Auto;
        var density = Enum.IsDefined(state.Density) ? state.Density : UiDensity.Comfortable;

        return new RafenelyAppearanceState(
            Theme: theme,
            VibePackId: pack.Id,
            FontFamily: fontFamily,
            FontScale: fontScale,
            UiTypography: uiOverride,
            ReadingTypography: readingOverride,
            TerminalTypography: terminalOverride,
            NavigationLayoutMode: navMode,
            Density: density);
    }

    private void PersistCompleteState(RafenelyAppearanceState state)
    {
        _preferencesStore.Set(RafenelyUIOptions.ThemePreferenceKey, state.Theme);
        _preferencesStore.Set(AppearancePreferenceKeys.VibePack, state.VibePackId);
        _preferencesStore.Set(AppearancePreferenceKeys.FontFamily, AppearanceTypographyDefaults.ToKey(state.FontFamily));
        _preferencesStore.Set(AppearancePreferenceKeys.FontScale, FormatScale(state.FontScale));

        PersistSurfaceOverride(AppearanceSurface.Ui, state.UiTypography);
        PersistSurfaceOverride(AppearanceSurface.Reading, state.ReadingTypography);
        PersistSurfaceOverride(AppearanceSurface.Terminal, state.TerminalTypography);

        _preferencesStore.Set(AppearancePreferenceKeys.NavigationLayoutMode, state.NavigationLayoutMode.ToCssAttributeValue());
        _preferencesStore.Set(AppearancePreferenceKeys.Density, state.Density.ToCssAttributeValue());
    }

    private void PersistSurfaceOverride(AppearanceSurface surface, SurfaceTypographyOverride typographyOverride)
    {
        var (familyKey, scaleKey) = GetSurfaceKeys(surface);

        if (typographyOverride.FontFamily.HasValue)
        {
            _preferencesStore.Set(familyKey, AppearanceTypographyDefaults.ToKey(typographyOverride.FontFamily.Value));
        }
        else
        {
            _preferencesStore.Remove(familyKey);
        }

        if (typographyOverride.FontScale.HasValue)
        {
            _preferencesStore.Set(scaleKey, FormatScale(typographyOverride.FontScale.Value));
        }
        else
        {
            _preferencesStore.Remove(scaleKey);
        }
    }

    private string ResolveSupportedTheme(string? candidateTheme, VibePackDefinition pack)
    {
        var normalized = RafenelyUIOptions.NormalizeTheme(candidateTheme, _options.DefaultTheme);

        if (string.Equals(normalized, RafenelyUIOptions.LightTheme, StringComparison.Ordinal) &&
            !pack.SupportsLightMode &&
            pack.SupportsDarkMode)
        {
            return RafenelyUIOptions.DarkTheme;
        }

        if (string.Equals(normalized, RafenelyUIOptions.DarkTheme, StringComparison.Ordinal) &&
            !pack.SupportsDarkMode &&
            pack.SupportsLightMode)
        {
            return RafenelyUIOptions.LightTheme;
        }

        return normalized;
    }

    private static (string FamilyKey, string ScaleKey) GetSurfaceKeys(AppearanceSurface surface) => surface switch
    {
        AppearanceSurface.Ui => (AppearancePreferenceKeys.UiFontFamily, AppearancePreferenceKeys.UiFontScale),
        AppearanceSurface.Reading => (AppearancePreferenceKeys.ReadingFontFamily, AppearancePreferenceKeys.ReadingFontScale),
        AppearanceSurface.Terminal => (AppearancePreferenceKeys.TerminalFontFamily, AppearancePreferenceKeys.TerminalFontScale),
        _ => throw new ArgumentOutOfRangeException(nameof(surface), surface, "Unsupported appearance surface.")
    };

    private static FontFamilyPreset? ParseFontFamily(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        return raw.Trim().ToLowerInvariant() switch
        {
            "system" => FontFamilyPreset.System,
            "humanist" => FontFamilyPreset.Humanist,
            "editorial" => FontFamilyPreset.Editorial,
            "mono" => FontFamilyPreset.Mono,
            _ => null
        };
    }

    private static double? ParseScale(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (!double.TryParse(raw.Trim(), styles, CultureInfo.InvariantCulture, out var parsed) ||
            !double.IsFinite(parsed) ||
            parsed <= 0)
        {
            return null;
        }

        return AppearanceTypographyDefaults.ClampScale(parsed);
    }

    private static NavigationLayoutMode ParseNavigationLayoutMode(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return NavigationLayoutMode.Auto;
        }

        return raw.Trim().ToLowerInvariant() switch
        {
            "auto" => NavigationLayoutMode.Auto,
            "sidebar" => NavigationLayoutMode.Sidebar,
            "bottom-bar" or "bottombar" => NavigationLayoutMode.BottomBar,
            "compact-rail" or "compactrail" => NavigationLayoutMode.CompactRail,
            _ => NavigationLayoutMode.Auto
        };
    }

    private static UiDensity ParseDensity(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return UiDensity.Comfortable;
        }

        return raw.Trim().ToLowerInvariant() switch
        {
            "compact" => UiDensity.Compact,
            "comfortable" => UiDensity.Comfortable,
            _ => UiDensity.Comfortable
        };
    }

    private static string FormatScale(double scale) =>
        scale.ToString("0.00", CultureInfo.InvariantCulture);

    private void NotifyChanged()
    {
        Changed?.Invoke();
    }
}
