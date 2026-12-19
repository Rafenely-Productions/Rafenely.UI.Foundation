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
    /// Identifier of the modern Nintendo Switch-inspired tactile vibe pack (<c>"nintendo"</c>).
    /// </summary>
    public const string NintendoId = "nintendo";

    /// <summary>
    /// Identifier of the ceramic luminous Wii / 3DS-inspired vibe pack (<c>"wii-3ds"</c>).
    /// </summary>
    public const string Wii3dsId = "wii-3ds";

    /// <summary>
    /// Identifier of the high-contrast NES / SNES / Game Boy cartridge vibe pack (<c>"retro"</c>).
    /// </summary>
    public const string RetroId = "retro";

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
    /// Modern Switch-inspired vibe pack with dual Joy-Con red/cyan accents, luminous focus cursor, and springy tactile controls.
    /// Preserves the <c>"nintendo"</c> identifier and CSS attribute for backwards compatibility.
    /// </summary>
    public static VibePackDefinition Nintendo { get; } = new(
        Id: NintendoId,
        DisplayName: "Switch Moderno",
        Description: "Mosaicos nítidos con doble acento Joy-Con rojo/cian, foco luminoso y respuesta elástica al presionar.",
        CssAttributeValue: NintendoId,
        SupportsDarkMode: true,
        SupportsLightMode: true,
        EnableTactileMotion: true,
        SoundProfileId: "nintendo-tactile");

    /// <summary>
    /// Friendly ceramic Wii / 3DS-inspired vibe pack with micro-grid backdrop, luminous surfaces, and plump capsule buttons.
    /// </summary>
    public static VibePackDefinition Wii3ds { get; } = new(
        Id: Wii3dsId,
        DisplayName: "Wii / 3DS",
        Description: "Superficies cerámicas luminosas, micro-trama limpia y botones cápsula con relieve amigable.",
        CssAttributeValue: Wii3dsId,
        SupportsDarkMode: true,
        SupportsLightMode: true,
        EnableTactileMotion: true,
        SoundProfileId: "wii-3ds-chime");

    /// <summary>
    /// High-contrast NES / SNES / Game Boy cartridge vibe pack with crisp corners, bold borders, and zero-blur hard shadows.
    /// </summary>
    public static VibePackDefinition Retro { get; } = new(
        Id: RetroId,
        DisplayName: "Cartucho Retro",
        Description: "Esquinas rectas, bordes gruesos de alto contraste, sombras duras desplazadas y respuesta mecánica.",
        CssAttributeValue: RetroId,
        SupportsDarkMode: true,
        SupportsLightMode: true,
        EnableTactileMotion: true,
        SoundProfileId: "retro-chip");

    /// <summary>
    /// Gets the ordered list of built-in vibe packs.
    /// </summary>
    public static IReadOnlyList<VibePackDefinition> All { get; } = [Direct, Nintendo, Wii3ds, Retro];
}
