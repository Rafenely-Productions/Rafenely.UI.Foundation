using System.Globalization;
using Rafenely.UI.Foundation.Abstractions;
using Rafenely.UI.Foundation.Configuration;
using Rafenely.UI.Foundation.Services;

namespace Rafenely.UI.Foundation.Tests;

public sealed class RafenelyAppearanceServiceTests
{
    [Fact]
    public void Constructor_ShouldLoadSafeDefaults_WhenPreferencesStoreIsEmpty()
    {
        var store = new InMemoryPreferencesStore();
        var registry = new VibePackRegistry();
        var options = new RafenelyUIOptions();

        var service = new RafenelyAppearanceService(store, registry, options);

        Assert.Equal(RafenelyUIOptions.DarkTheme, service.Current.Theme);
        Assert.Equal(BuiltInVibePacks.DirectId, service.Current.VibePackId);
        Assert.Equal(FontFamilyPreset.System, service.Current.FontFamily);
        Assert.Equal(1.00, service.Current.FontScale);
        Assert.Equal(SurfaceTypographyOverride.Empty, service.Current.UiTypography);
        Assert.Equal(SurfaceTypographyOverride.Empty, service.Current.ReadingTypography);
        Assert.Equal(SurfaceTypographyOverride.Empty, service.Current.TerminalTypography);
        Assert.Equal(NavigationLayoutMode.Auto, service.Current.NavigationLayoutMode);
        Assert.Equal(UiDensity.Comfortable, service.Current.Density);
        Assert.Equal(RafenelyUIOptions.ThemePreferenceKey, AppearancePreferenceKeys.Theme);
    }

    [Fact]
    public async Task Setters_ShouldPersistReloadAndRaiseChangedEvent()
    {
        var store = new InMemoryPreferencesStore();
        var registry = new VibePackRegistry();
        var options = new RafenelyUIOptions();
        var service = new RafenelyAppearanceService(store, registry, options);

        var changeEvents = 0;
        service.Changed += () => changeEvents++;

        await service.SetThemeAsync(RafenelyUIOptions.LightTheme);
        await service.SetVibePackAsync(BuiltInVibePacks.NintendoId);
        await service.SetFontFamilyAsync(FontFamilyPreset.Humanist);
        await service.SetFontScalePresetAsync(FontScalePreset.Large);
        await service.SetSurfaceTypographyAsync(
            AppearanceSurface.Reading,
            new SurfaceTypographyOverride(FontFamilyPreset.Editorial, 1.25));
        await service.SetSurfaceTypographyAsync(
            AppearanceSurface.Terminal,
            new SurfaceTypographyOverride(null, 0.90));
        await service.SetNavigationLayoutModeAsync(NavigationLayoutMode.CompactRail);
        await service.SetDensityAsync(UiDensity.Compact);

        Assert.Equal(8, changeEvents);
        Assert.Equal("light", store.Get(RafenelyUIOptions.ThemePreferenceKey, string.Empty));
        Assert.Equal("nintendo", store.Get(AppearancePreferenceKeys.VibePack, string.Empty));
        Assert.Equal("humanist", store.Get(AppearancePreferenceKeys.FontFamily, string.Empty));
        Assert.Equal("1.15", store.Get(AppearancePreferenceKeys.FontScale, string.Empty));
        Assert.Equal("editorial", store.Get(AppearancePreferenceKeys.ReadingFontFamily, string.Empty));
        Assert.Equal("1.25", store.Get(AppearancePreferenceKeys.ReadingFontScale, string.Empty));
        Assert.False(store.ContainsKey(AppearancePreferenceKeys.TerminalFontFamily));
        Assert.Equal("0.90", store.Get(AppearancePreferenceKeys.TerminalFontScale, string.Empty));
        Assert.Equal("compact-rail", store.Get(AppearancePreferenceKeys.NavigationLayoutMode, string.Empty));
        Assert.Equal("compact", store.Get(AppearancePreferenceKeys.Density, string.Empty));

        // Verify a fresh service instance reloads exact persisted state
        var reloadedService = new RafenelyAppearanceService(store, registry, options);
        Assert.Equal(service.Current, reloadedService.Current);
        Assert.Equal(FontFamilyPreset.Mono, reloadedService.Current.ResolveFontFamily(AppearanceSurface.Terminal));
        Assert.Equal(0.90, reloadedService.Current.ResolveFontScale(AppearanceSurface.Terminal));
        Assert.Equal(FontFamilyPreset.Editorial, reloadedService.Current.ResolveFontFamily(AppearanceSurface.Reading));
        Assert.Equal(1.25, reloadedService.Current.ResolveFontScale(AppearanceSurface.Reading));
        Assert.Equal(FontFamilyPreset.Humanist, reloadedService.Current.ResolveFontFamily(AppearanceSurface.Ui));
        Assert.Equal(1.15, reloadedService.Current.ResolveFontScale(AppearanceSurface.Ui));
    }

    [Fact]
    public async Task ResetToDefaultsAsync_ShouldRemovePersistedKeysRestoreDefaultsAndNotify()
    {
        var store = new InMemoryPreferencesStore();
        var registry = new VibePackRegistry();
        var options = new RafenelyUIOptions();
        var service = new RafenelyAppearanceService(store, registry, options);

        await service.SetThemeAsync(RafenelyUIOptions.LightTheme);
        await service.SetVibePackAsync(BuiltInVibePacks.NintendoId);
        await service.SetFontFamilyAsync(FontFamilyPreset.Editorial);
        await service.SetFontScaleAsync(1.25);
        await service.SetSurfaceTypographyAsync(
            AppearanceSurface.Terminal,
            new SurfaceTypographyOverride(FontFamilyPreset.System, 0.85));
        await service.SetNavigationLayoutModeAsync(NavigationLayoutMode.BottomBar);
        await service.SetDensityAsync(UiDensity.Compact);

        var resetNotified = false;
        service.Changed += () => resetNotified = true;

        await service.ResetToDefaultsAsync();

        Assert.True(resetNotified);
        Assert.Equal(RafenelyAppearanceState.Default, service.Current);

        foreach (var key in AppearancePreferenceKeys.All)
        {
            Assert.False(store.ContainsKey(key), $"Expected key '{key}' to be removed on reset.");
        }
    }

    [Fact]
    public void LoadFromStore_ShouldFallbackToSafeDefaults_WhenStoredValuesAreCorruptOrInvalid()
    {
        var store = new InMemoryPreferencesStore();
        store.Set(RafenelyUIOptions.ThemePreferenceKey, "ultraviolet");
        store.Set(AppearancePreferenceKeys.VibePack, "non-existent-vibe");
        store.Set(AppearancePreferenceKeys.FontFamily, "comic-sans-99");
        store.Set(AppearancePreferenceKeys.FontScale, "not-a-number");
        store.Set(AppearancePreferenceKeys.UiFontFamily, "42");
        store.Set(AppearancePreferenceKeys.UiFontScale, "-5.0");
        store.Set(AppearancePreferenceKeys.ReadingFontScale, "1,15"); // comma decimal is rejected safely
        store.Set(AppearancePreferenceKeys.TerminalFontScale, "NaN");
        store.Set(AppearancePreferenceKeys.NavigationLayoutMode, "floating-orbit");
        store.Set(AppearancePreferenceKeys.Density, "microscopic");

        var service = new RafenelyAppearanceService(store, new VibePackRegistry(), new RafenelyUIOptions());

        Assert.Equal(RafenelyUIOptions.DarkTheme, service.Current.Theme);
        Assert.Equal(BuiltInVibePacks.DirectId, service.Current.VibePackId);
        Assert.Equal(FontFamilyPreset.System, service.Current.FontFamily);
        Assert.Equal(1.00, service.Current.FontScale);
        Assert.Equal(SurfaceTypographyOverride.Empty, service.Current.UiTypography);
        Assert.Equal(SurfaceTypographyOverride.Empty, service.Current.ReadingTypography);
        Assert.Equal(SurfaceTypographyOverride.Empty, service.Current.TerminalTypography);
        Assert.Equal(NavigationLayoutMode.Auto, service.Current.NavigationLayoutMode);
        Assert.Equal(UiDensity.Comfortable, service.Current.Density);
    }

    [Fact]
    public async Task ScaleSerializationAndInlineCssVariables_ShouldAlwaysUseInvariantCulture_EvenUnderCommaDecimalCulture()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;

        try
        {
            var commaCulture = CultureInfo.GetCultureInfo("es-ES");
            CultureInfo.CurrentCulture = commaCulture;
            CultureInfo.CurrentUICulture = commaCulture;

            var store = new InMemoryPreferencesStore();
            var service = new RafenelyAppearanceService(store, new VibePackRegistry(), new RafenelyUIOptions());

            await service.SetFontScaleAsync(1.15);
            await service.SetSurfaceTypographyAsync(
                AppearanceSurface.Terminal,
                new SurfaceTypographyOverride(null, 0.85));

            Assert.Equal("1.15", store.Get(AppearancePreferenceKeys.FontScale, string.Empty));
            Assert.Equal("0.85", store.Get(AppearancePreferenceKeys.TerminalFontScale, string.Empty));

            var inlineCss = service.GetInlineCssVariables();
            Assert.Contains("--rafenely-font-scale: 1.15;", inlineCss);
            Assert.Contains("--rafenely-scale-ui: 1.15;", inlineCss);
            Assert.Contains("--rafenely-scale-reading: 1.15;", inlineCss);
            Assert.Contains("--rafenely-scale-terminal: 0.85;", inlineCss);
            Assert.DoesNotContain("1,15", inlineCss);
            Assert.DoesNotContain("0,85", inlineCss);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }
    }

    [Fact]
    public async Task ScaleBounds_ShouldClampOutOfRangeValuesIntoSafeInterval()
    {
        var store = new InMemoryPreferencesStore();
        var service = new RafenelyAppearanceService(store, new VibePackRegistry(), new RafenelyUIOptions());

        await service.SetFontScaleAsync(0.45);
        Assert.Equal(AppearanceTypographyDefaults.MinFontScale, service.Current.FontScale);
        Assert.Equal("0.80", store.Get(AppearancePreferenceKeys.FontScale, string.Empty));

        await service.SetFontScaleAsync(2.50);
        Assert.Equal(AppearanceTypographyDefaults.MaxFontScale, service.Current.FontScale);
        Assert.Equal("1.40", store.Get(AppearancePreferenceKeys.FontScale, string.Empty));

        await service.SetFontScaleAsync(double.NaN);
        Assert.Equal(AppearanceTypographyDefaults.DefaultFontScale, service.Current.FontScale);
    }

    [Fact]
    public async Task SetVibePackAsync_ShouldCoerceTheme_WhenVibePackOnlySupportsDarkMode()
    {
        var darkOnlyPack = new VibePackDefinition(
            Id: "midnight",
            DisplayName: "Midnight",
            Description: "Solo modo oscuro.",
            CssAttributeValue: "midnight",
            SupportsDarkMode: true,
            SupportsLightMode: false);

        var store = new InMemoryPreferencesStore();
        var registry = new VibePackRegistry([darkOnlyPack]);
        var service = new RafenelyAppearanceService(store, registry, new RafenelyUIOptions());

        await service.SetThemeAsync(RafenelyUIOptions.LightTheme);
        Assert.Equal(RafenelyUIOptions.LightTheme, service.Current.Theme);

        await service.SetVibePackAsync("midnight");

        Assert.Equal("midnight", service.Current.VibePackId);
        Assert.Equal(RafenelyUIOptions.DarkTheme, service.Current.Theme);
        Assert.Equal(RafenelyUIOptions.DarkTheme, store.Get(RafenelyUIOptions.ThemePreferenceKey, string.Empty));
    }

    [Fact]
    public async Task UpdateAsyncAndReload_ShouldSanitizePersistAndSyncExternalStoreUpdates()
    {
        var store = new InMemoryPreferencesStore();
        var service = new RafenelyAppearanceService(store, new VibePackRegistry(), new RafenelyUIOptions());

        var customState = new RafenelyAppearanceState(
            Theme: "LIGHT",
            VibePackId: "NINTENDO",
            FontFamily: FontFamilyPreset.Editorial,
            FontScale: 1.99,
            UiTypography: new SurfaceTypographyOverride(FontFamilyPreset.Humanist, 0.50),
            ReadingTypography: new SurfaceTypographyOverride(FontFamilyPreset.Editorial, 1.25),
            TerminalTypography: new SurfaceTypographyOverride(null, 0.90),
            NavigationLayoutMode: NavigationLayoutMode.Sidebar,
            Density: UiDensity.Compact);

        await service.UpdateAsync(customState);

        Assert.Equal("light", service.Current.Theme);
        Assert.Equal("nintendo", service.Current.VibePackId);
        Assert.Equal(1.40, service.Current.FontScale);
        Assert.Equal(0.80, service.Current.UiTypography.FontScale);

        store.Set(AppearancePreferenceKeys.Density, "comfortable");
        var reloadedEvents = 0;
        service.Changed += () => reloadedEvents++;

        service.Reload();

        Assert.Equal(1, reloadedEvents);
        Assert.Equal(UiDensity.Comfortable, service.Current.Density);
    }

    [Theory]
    [InlineData(BuiltInVibePacks.Wii3dsId, "wii-3ds", "Wii / 3DS")]
    [InlineData(BuiltInVibePacks.RetroId, "retro", "Cartucho Retro")]
    public async Task SetVibePackAsync_ShouldPersistAndReloadBuiltInWii3dsAndRetroPacks(
        string packId,
        string expectedCssValue,
        string expectedDisplayName)
    {
        var store = new InMemoryPreferencesStore();
        var registry = new VibePackRegistry();
        var options = new RafenelyUIOptions();
        var service = new RafenelyAppearanceService(store, registry, options);

        var changeEvents = 0;
        service.Changed += () => changeEvents++;

        await service.SetVibePackAsync(packId);

        Assert.Equal(1, changeEvents);
        Assert.Equal(packId, service.Current.VibePackId);
        Assert.Equal(expectedCssValue, service.ActiveVibePack.CssAttributeValue);
        Assert.Equal(expectedDisplayName, service.ActiveVibePack.DisplayName);
        Assert.Equal(packId, store.Get(AppearancePreferenceKeys.VibePack, string.Empty));

        await service.SetThemeAsync(RafenelyUIOptions.LightTheme);
        Assert.Equal(RafenelyUIOptions.LightTheme, service.Current.Theme);

        var reloadedService = new RafenelyAppearanceService(store, registry, options);
        Assert.Equal(packId, reloadedService.Current.VibePackId);
        Assert.Equal(expectedCssValue, reloadedService.ActiveVibePack.CssAttributeValue);
        Assert.Equal(RafenelyUIOptions.LightTheme, reloadedService.Current.Theme);
    }
}
