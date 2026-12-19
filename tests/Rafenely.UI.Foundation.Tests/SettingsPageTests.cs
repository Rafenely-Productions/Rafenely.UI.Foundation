using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Rafenely.UI.Foundation;
using Rafenely.UI.Foundation.Abstractions;
using Rafenely.UI.Foundation.Configuration;
using Rafenely.UI.Foundation.Layout;
using Rafenely.UI.Foundation.Pages;

namespace Rafenely.UI.Foundation.Tests;

public sealed class SettingsPageTests : BunitContext
{
    [Fact]
    public void SettingsPage_ShouldPersistThemeChangesViaPreferencesStore()
    {
        var preferences = Substitute.For<IPreferencesStore>();
        preferences
            .Get(RafenelyUIOptions.ThemePreferenceKey, RafenelyUIOptions.DarkTheme)
            .Returns(RafenelyUIOptions.DarkTheme);

        Services.AddSingleton(preferences);
        Services.AddRafenelyUI();

        var cut = Render<SettingsPage>();

        var darkButton = cut.Find("[data-theme-option='dark']");
        var lightButton = cut.Find("[data-theme-option='light']");

        Assert.Equal("true", darkButton.GetAttribute("aria-pressed"));
        Assert.Equal("false", lightButton.GetAttribute("aria-pressed"));

        lightButton.Click();

        preferences.Received(1).Set(RafenelyUIOptions.ThemePreferenceKey, RafenelyUIOptions.LightTheme);
        Assert.Equal("true", cut.Find("[data-theme-option='light']").GetAttribute("aria-pressed"));
        Assert.Equal("false", cut.Find("[data-theme-option='dark']").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void SettingsPage_ShouldRenderRegisteredSettingSectionsInOrder()
    {
        Services.AddRafenelyUI(options => options
            .AddSettingsSection<SecondSettingSection>()
            .AddSettingsSection<FirstSettingSection>());

        var cut = Render<SettingsPage>();

        var sectionElements = cut.FindAll("[data-setting-section]");
        Assert.Equal(2, sectionElements.Count);
        Assert.Equal("First Section", sectionElements[0].GetAttribute("data-setting-section"));
        Assert.Equal("Second Section", sectionElements[1].GetAttribute("data-setting-section"));

        Assert.Contains("First dynamic component rendered", sectionElements[0].TextContent);
        Assert.Contains("First description", sectionElements[0].TextContent);
        Assert.Contains("Second dynamic component rendered", sectionElements[1].TextContent);
    }

    [Fact]
    public void SettingsPage_ShouldUpdateVibeScaleSurfaceOverridesLayoutDensityAndReset()
    {
        Services.AddRafenelyUI(options => options
            .AddVibePack("studio", "Studio", "Vibe personalizado de prueba.")
            .AddSettingsSection<FirstSettingSection>());

        var appearance = Services.GetRequiredService<IRafenelyAppearanceService>();
        var store = Services.GetRequiredService<IPreferencesStore>();

        var cut = Render<SettingsPage>();

        // Verify built-in + custom vibe packs and custom ISettingSection render
        Assert.NotNull(cut.Find("[data-vibe-option='direct']"));
        Assert.NotNull(cut.Find("[data-vibe-option='nintendo']"));
        Assert.NotNull(cut.Find("[data-vibe-option='wii-3ds']"));
        Assert.NotNull(cut.Find("[data-vibe-option='retro']"));
        Assert.NotNull(cut.Find("[data-vibe-option='studio']"));
        Assert.Single(cut.FindAll("[data-setting-section]"));

        // Verify each vibe pack card renders a live self-styled swatch with explicit data-vibe and data-theme
        foreach (var expectedVibe in new[] { "direct", "nintendo", "wii-3ds", "retro", "studio" })
        {
            var swatch = cut.Find($"[data-vibe-option='{expectedVibe}'] .rf-vibe-swatch");
            Assert.Equal(expectedVibe, swatch.GetAttribute("data-vibe"));
            Assert.Equal("dark", swatch.GetAttribute("data-theme"));
        }

        // Verify live 1-line previews exist for all three surfaces
        Assert.Contains("rafenely-surface-ui", cut.Find("[data-surface-preview='ui']").ClassName ?? string.Empty);
        Assert.Contains("rafenely-surface-reading", cut.Find("[data-surface-preview='reading']").ClassName ?? string.Empty);
        Assert.Contains("rafenely-surface-terminal", cut.Find("[data-surface-preview='terminal']").ClassName ?? string.Empty);

        // Select Nintendo vibe pack
        cut.Find("[data-vibe-option='nintendo']").Click();
        Assert.Equal("nintendo", appearance.Current.VibePackId);
        Assert.Equal("true", cut.Find("[data-vibe-option='nintendo']").GetAttribute("aria-pressed"));

        // Change global font family and scale
        cut.Find("[data-font-family-option='humanist']").Click();
        cut.Find("[data-font-scale-option='large']").Click();
        Assert.Equal(FontFamilyPreset.Humanist, appearance.Current.FontFamily);
        Assert.Equal(1.15, appearance.Current.FontScale);
        Assert.Equal("115%", cut.Find("[data-current-scale]").TextContent.Trim());

        // Override Reading font & scale, and Terminal scale independently
        cut.Find("[data-surface-font='reading']").Change("editorial");
        cut.Find("[data-surface-scale='reading']").Change("1.25");
        cut.Find("[data-surface-scale='terminal']").Change("0.90");

        Assert.Equal(FontFamilyPreset.Editorial, appearance.Current.ReadingTypography.FontFamily);
        Assert.Equal(1.25, appearance.Current.ReadingTypography.FontScale);
        Assert.Null(appearance.Current.TerminalTypography.FontFamily);
        Assert.Equal(0.90, appearance.Current.TerminalTypography.FontScale);

        // Change navigation layout mode and density
        cut.Find("[data-nav-mode-option='compact-rail']").Click();
        cut.Find("[data-density-option='compact']").Click();
        Assert.Equal(NavigationLayoutMode.CompactRail, appearance.Current.NavigationLayoutMode);
        Assert.Equal(UiDensity.Compact, appearance.Current.Density);
        Assert.Equal("true", cut.Find("[data-nav-mode-option='compact-rail']").GetAttribute("aria-pressed"));
        Assert.Equal("true", cut.Find("[data-density-option='compact']").GetAttribute("aria-pressed"));

        // Reset Terminal scale back to inherit global
        cut.Find("[data-surface-scale='terminal']").Change(string.Empty);
        Assert.Null(appearance.Current.TerminalTypography.FontScale);

        // Reset all appearance settings
        cut.Find("[data-action='reset-appearance']").Click();

        Assert.Equal(RafenelyAppearanceState.Default, appearance.Current);
        Assert.Equal("true", cut.Find("[data-vibe-option='direct']").GetAttribute("aria-pressed"));
        Assert.Equal("true", cut.Find("[data-font-scale-option='normal']").GetAttribute("aria-pressed"));
        Assert.Equal("true", cut.Find("[data-nav-mode-option='auto']").GetAttribute("aria-pressed"));
        Assert.Equal("true", cut.Find("[data-density-option='comfortable']").GetAttribute("aria-pressed"));
        Assert.False(store.ContainsKey(AppearancePreferenceKeys.VibePack));
        Assert.Single(cut.FindAll("[data-setting-section]"));
    }

    [Fact]
    public void SettingsPage_InsideMainLayout_ShouldPropagateVibeScaleAndLayoutChangesLive()
    {
        Services.AddRafenelyUI(options => options.AddSettingsSection<FirstSettingSection>());

        var cut = Render<RafenelyMainLayout>(parameters => parameters
            .Add(p => p.Body, (RenderFragment)(builder =>
            {
                builder.OpenComponent<SettingsPage>(0);
                builder.CloseComponent();
            })));

        cut.Find("[data-vibe-option='nintendo']").Click();
        cut.Find("[data-font-scale-option='extra-large']").Click();
        cut.Find("[data-surface-scale='terminal']").Change("0.90");
        cut.Find("[data-nav-mode-option='bottom-bar']").Click();
        cut.Find("[data-density-option='compact']").Click();

        cut.WaitForAssertion(() =>
        {
            var shell = cut.Find(".rf-shell");
            Assert.Equal("nintendo", shell.GetAttribute("data-vibe"));
            Assert.Equal("bottom-bar", shell.GetAttribute("data-nav-mode"));
            Assert.Equal("compact", shell.GetAttribute("data-density"));

            var style = shell.GetAttribute("style") ?? string.Empty;
            Assert.Contains("--rafenely-font-scale: 1.25;", style);
            Assert.Contains("--rafenely-scale-terminal: 0.90;", style);
        });

        cut.Find("[data-action='reset-appearance']").Click();

        cut.WaitForAssertion(() =>
        {
            var shell = cut.Find(".rf-shell");
            Assert.Equal("direct", shell.GetAttribute("data-vibe"));
            Assert.Equal("auto", shell.GetAttribute("data-nav-mode"));
            Assert.Equal("comfortable", shell.GetAttribute("data-density"));
            Assert.Contains("--rafenely-font-scale: 1.00;", shell.GetAttribute("style") ?? string.Empty);
        });
    }

    [Fact]
    public void SettingsPage_ShouldRenderAllFourBuiltInVibeSwatchesAndSwitchBetweenWii3dsAndRetroLive()
    {
        Services.AddRafenelyUI(options => options.AddSettingsSection<FirstSettingSection>());
        var preferences = Services.GetRequiredService<IPreferencesStore>();

        var cut = Render<RafenelyMainLayout>(parameters => parameters
            .Add(p => p.Body, (RenderFragment)(builder =>
            {
                builder.OpenComponent<SettingsPage>(0);
                builder.CloseComponent();
            })));

        var vibeCards = cut.FindAll("[data-vibe-option]");
        Assert.Equal(4, vibeCards.Count);
        Assert.Equal(
            ["direct", "nintendo", "wii-3ds", "retro"],
            vibeCards.Select(c => c.GetAttribute("data-vibe-option") ?? string.Empty).ToArray());

        var swatches = cut.FindAll(".rf-vibe-swatch");
        Assert.Equal(4, swatches.Count);
        Assert.Equal(
            ["direct", "nintendo", "wii-3ds", "retro"],
            swatches.Select(s => s.GetAttribute("data-vibe") ?? string.Empty).ToArray());
        Assert.All(swatches, s => Assert.Equal("dark", s.GetAttribute("data-theme")));

        // Switch to Wii / 3DS and verify shell, persistence, and setting section preservation
        cut.Find("[data-vibe-option='wii-3ds']").Click();
        cut.WaitForAssertion(() =>
        {
            Assert.Equal("wii-3ds", cut.Find(".rf-shell").GetAttribute("data-vibe"));
            Assert.Equal("true", cut.Find("[data-vibe-option='wii-3ds']").GetAttribute("aria-pressed"));
            Assert.Equal("wii-3ds", preferences.Get(AppearancePreferenceKeys.VibePack, string.Empty));
        });

        // Switch to Light theme and verify every swatch reflects data-theme="light"
        cut.Find("[data-theme-option='light']").Click();
        cut.WaitForAssertion(() =>
        {
            Assert.Equal("light", cut.Find(".rf-shell").GetAttribute("data-theme"));
            Assert.All(cut.FindAll(".rf-vibe-swatch"), s => Assert.Equal("light", s.GetAttribute("data-theme")));
        });

        // Switch to Cartucho Retro and verify shell, persistence, and ISettingSection stay intact
        cut.Find("[data-vibe-option='retro']").Click();
        cut.WaitForAssertion(() =>
        {
            Assert.Equal("retro", cut.Find(".rf-shell").GetAttribute("data-vibe"));
            Assert.Equal("true", cut.Find("[data-vibe-option='retro']").GetAttribute("aria-pressed"));
            Assert.Equal("false", cut.Find("[data-vibe-option='wii-3ds']").GetAttribute("aria-pressed"));
            Assert.Equal("retro", preferences.Get(AppearancePreferenceKeys.VibePack, string.Empty));
            Assert.Single(cut.FindAll("[data-setting-section]"));
        });
    }

    private sealed class FirstSettingSection : ISettingSection
    {
        public string Title => "First Section";
        public string? Description => "First description";
        public int Order => 10;
        public Type ComponentType => typeof(FirstSectionComponent);
    }

    private sealed class SecondSettingSection : ISettingSection
    {
        public string Title => "Second Section";
        public string? Description => null;
        public int Order => 20;
        public Type ComponentType => typeof(SecondSectionComponent);
    }

    private sealed class FirstSectionComponent : ComponentBase
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "p");
            builder.AddContent(1, "First dynamic component rendered");
            builder.CloseElement();
        }
    }

    private sealed class SecondSectionComponent : ComponentBase
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "p");
            builder.AddContent(1, "Second dynamic component rendered");
            builder.CloseElement();
        }
    }
}
