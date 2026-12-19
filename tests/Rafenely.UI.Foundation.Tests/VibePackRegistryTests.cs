using Microsoft.Extensions.DependencyInjection;
using Rafenely.UI.Foundation;
using Rafenely.UI.Foundation.Abstractions;
using Rafenely.UI.Foundation.Services;

namespace Rafenely.UI.Foundation.Tests;

public sealed class VibePackRegistryTests
{
    [Fact]
    public void AddRafenelyUI_ShouldRegisterBuiltInDirectAndNintendoVibePacks()
    {
        var services = new ServiceCollection();
        services.AddRafenelyUI();

        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<IVibePackRegistry>();

        Assert.Equal(2, registry.Packs.Count);
        Assert.Equal(BuiltInVibePacks.DirectId, registry.DefaultPack.Id);

        Assert.True(registry.TryGetById("direct", out var direct));
        Assert.Equal("Directo", direct.DisplayName);
        Assert.Equal("direct", direct.CssAttributeValue);
        Assert.True(direct.SupportsDarkMode);
        Assert.True(direct.SupportsLightMode);
        Assert.False(direct.EnableTactileMotion);

        Assert.True(registry.TryGetById("NINTENDO", out var nintendo));
        Assert.Equal("Nintendo", nintendo.DisplayName);
        Assert.Equal("nintendo", nintendo.CssAttributeValue);
        Assert.True(nintendo.SupportsDarkMode);
        Assert.True(nintendo.SupportsLightMode);
        Assert.True(nintendo.EnableTactileMotion);
        Assert.Equal("nintendo-tactile", nintendo.SoundProfileId);
    }

    [Fact]
    public void AddRafenelyUI_ShouldSupportCustomVibePackRegistrationAndCustomDefault()
    {
        var services = new ServiceCollection();
        services.AddRafenelyUI(options => options
            .AddVibePack(
                id: "arcade",
                displayName: "Arcade",
                description: "Alto contraste retro con sensación táctil.",
                cssAttributeValue: "arcade-crt",
                supportsDarkMode: true,
                supportsLightMode: false,
                enableTactileMotion: true,
                soundProfileId: "arcade-blip")
            .WithDefaultVibePack("arcade"));

        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<IVibePackRegistry>();

        Assert.Equal(3, registry.Packs.Count);
        Assert.Equal("arcade", registry.DefaultPack.Id);
        Assert.Equal("arcade-crt", registry.DefaultPack.CssAttributeValue);
        Assert.Equal("arcade-blip", registry.DefaultPack.SoundProfileId);
        Assert.True(registry.DefaultPack.SupportsDarkMode);
        Assert.False(registry.DefaultPack.SupportsLightMode);
    }

    [Fact]
    public void VibePackRegistry_ShouldOverrideBuiltInPackWithoutDuplicates_WhenIdMatches()
    {
        var customNintendo = new VibePackDefinition(
            Id: "nintendo",
            DisplayName: "Nintendo Custom",
            Description: "Versión extendida por app.",
            CssAttributeValue: "nintendo",
            SupportsDarkMode: true,
            SupportsLightMode: true,
            EnableTactileMotion: true,
            SoundProfileId: "custom-sfx");

        var registry = new VibePackRegistry([customNintendo]);

        Assert.Equal(2, registry.Packs.Count);
        Assert.True(registry.TryGetById("nintendo", out var resolved));
        Assert.Equal("Nintendo Custom", resolved.DisplayName);
        Assert.Equal("custom-sfx", resolved.SoundProfileId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("unknown-pack")]
    public void ResolveOrDefault_ShouldReturnDefaultPack_WhenIdIsMissingOrUnknown(string? unknownId)
    {
        var registry = new VibePackRegistry();

        var resolved = registry.ResolveOrDefault(unknownId);

        Assert.Equal(BuiltInVibePacks.DirectId, resolved.Id);
        Assert.False(registry.TryGetById(unknownId, out _));
    }

    [Fact]
    public void VibePackRegistry_ShouldThrow_WhenPackSupportsNeitherDarkNorLightMode()
    {
        var invalidPack = new VibePackDefinition(
            Id: "broken",
            DisplayName: "Broken",
            Description: "Invalid mode support",
            CssAttributeValue: "broken",
            SupportsDarkMode: false,
            SupportsLightMode: false);

        Assert.Throws<ArgumentException>(() => new VibePackRegistry([invalidPack]));
    }
}
