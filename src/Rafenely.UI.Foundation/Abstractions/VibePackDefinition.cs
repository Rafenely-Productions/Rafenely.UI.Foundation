namespace Rafenely.UI.Foundation.Abstractions;

/// <summary>
/// Immutable descriptor of a visual personality ("Vibe Pack") applied via <c>data-vibe</c> tokens.
/// </summary>
/// <param name="Id">Unique case-insensitive identifier (for example, <c>"direct"</c> or <c>"nintendo"</c>).</param>
/// <param name="DisplayName">Human-readable name shown in appearance settings.</param>
/// <param name="Description">Concise description of the visual and tactile personality.</param>
/// <param name="CssAttributeValue">Value assigned to the shell root <c>data-vibe</c> attribute.</param>
/// <param name="SupportsDarkMode">Whether this vibe pack supports <c>data-theme="dark"</c>.</param>
/// <param name="SupportsLightMode">Whether this vibe pack supports <c>data-theme="light"</c>.</param>
/// <param name="EnableTactileMotion">Whether this vibe pack enables playful press micro-motion when motion is not reduced.</param>
/// <param name="SoundProfileId">Optional sound profile identifier reserved for future audio feedback integrations.</param>
public sealed record VibePackDefinition(
    string Id,
    string DisplayName,
    string Description,
    string CssAttributeValue,
    bool SupportsDarkMode = true,
    bool SupportsLightMode = true,
    bool EnableTactileMotion = false,
    string? SoundProfileId = null);

/// <summary>
/// Built-in Vibe Pack definitions shipped out of the box with Rafenely UI Foundation.
/// </summary>
public static class BuiltInVibePacks
{
    /// <summary>
    /// Identifier of the default clean utilitarian vibe pack (<c>"direct"</c>).
    /// </summary>
    public const string DirectId = "direct";

    /// <summary>
    /// Identifier of the tactile playful Nintendo-inspired vibe pack (<c>"nintendo"</c>).
    /// </summary>
    public const string NintendoId = "nintendo";

    /// <summary>
    /// Default clean, sober, utilitarian vibe pack that preserves baseline styling for existing applications.
    /// </summary>
    public static VibePackDefinition Direct { get; } = new(
        Id: DirectId,
        DisplayName: "Directo",
        Description: "Estética limpia, sobria y utilitaria para máximo foco sin distracciones.",
        CssAttributeValue: DirectId,
        SupportsDarkMode: true,
        SupportsLightMode: true,
        EnableTactileMotion: false,
        SoundProfileId: null);

    /// <summary>
    /// Playful, tactile, high-contrast vibe pack with cartridge radii, crisp borders, and solid press feedback.
    /// </summary>
    public static VibePackDefinition Nintendo { get; } = new(
        Id: NintendoId,
        DisplayName: "Nintendo",
        Description: "Estética lúdica y táctil con bordes nítidos, sombras sólidas y micro-respuesta al presionar.",
        CssAttributeValue: NintendoId,
        SupportsDarkMode: true,
        SupportsLightMode: true,
        EnableTactileMotion: true,
        SoundProfileId: "nintendo-tactile");

    /// <summary>
    /// Gets the ordered list of built-in vibe packs.
    /// </summary>
    public static IReadOnlyList<VibePackDefinition> All { get; } = [Direct, Nintendo];
}
