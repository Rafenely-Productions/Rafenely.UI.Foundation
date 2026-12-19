using System.Diagnostics.CodeAnalysis;
using Rafenely.UI.Foundation.Abstractions;

namespace Rafenely.UI.Foundation.Services;

/// <summary>
/// Immutable registry of built-in and application-defined <see cref="VibePackDefinition"/> instances.
/// </summary>
public sealed class VibePackRegistry : IVibePackRegistry
{
    private readonly IReadOnlyList<VibePackDefinition> _packs;
    private readonly Dictionary<string, VibePackDefinition> _packsById;

    /// <summary>
    /// Initializes a new instance of <see cref="VibePackRegistry"/> seeded with built-in vibe packs
    /// (<see cref="BuiltInVibePacks.Direct"/>, <see cref="BuiltInVibePacks.Nintendo"/>,
    /// <see cref="BuiltInVibePacks.Wii3ds"/>, and <see cref="BuiltInVibePacks.Retro"/>) plus optional custom packs.
    /// </summary>
    /// <param name="customPacks">Optional application-defined vibe packs to register or override.</param>
    /// <param name="defaultVibePackId">Optional default vibe pack identifier. Falls back to <see cref="BuiltInVibePacks.DirectId"/>.</param>
    public VibePackRegistry(
        IEnumerable<VibePackDefinition>? customPacks = null,
        string? defaultVibePackId = null)
    {
        var orderedPacks = new List<VibePackDefinition>();
        var indexById = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var builtIn in BuiltInVibePacks.All)
        {
            RegisterPack(orderedPacks, indexById, builtIn);
        }

        if (customPacks is not null)
        {
            foreach (var custom in customPacks)
            {
                RegisterPack(orderedPacks, indexById, custom);
            }
        }

        _packs = orderedPacks.AsReadOnly();
        _packsById = orderedPacks.ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(defaultVibePackId) &&
            _packsById.TryGetValue(defaultVibePackId.Trim(), out var configuredDefault))
        {
            DefaultPack = configuredDefault;
        }
        else
        {
            DefaultPack = _packsById[BuiltInVibePacks.DirectId];
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<VibePackDefinition> Packs => _packs;

    /// <inheritdoc />
    public VibePackDefinition DefaultPack { get; }

    /// <inheritdoc />
    public bool TryGetById(string? id, [NotNullWhen(true)] out VibePackDefinition? pack)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            pack = null;
            return false;
        }

        return _packsById.TryGetValue(id.Trim(), out pack);
    }

    /// <inheritdoc />
    public VibePackDefinition ResolveOrDefault(string? id)
    {
        return TryGetById(id, out var pack) ? pack : DefaultPack;
    }

    internal static VibePackDefinition ValidateAndNormalize(VibePackDefinition pack)
    {
        ArgumentNullException.ThrowIfNull(pack);
        ArgumentException.ThrowIfNullOrWhiteSpace(pack.Id);
        ArgumentException.ThrowIfNullOrWhiteSpace(pack.DisplayName);
        ArgumentException.ThrowIfNullOrWhiteSpace(pack.CssAttributeValue);

        if (!pack.SupportsDarkMode && !pack.SupportsLightMode)
        {
            throw new ArgumentException(
                $"Vibe pack '{pack.Id}' must support at least dark mode or light mode.",
                nameof(pack));
        }

        var normalizedId = pack.Id.Trim().ToLowerInvariant();
        var normalizedCss = pack.CssAttributeValue.Trim().ToLowerInvariant();
        var normalizedDisplayName = pack.DisplayName.Trim();
        var normalizedDescription = pack.Description?.Trim() ?? string.Empty;
        var normalizedSound = string.IsNullOrWhiteSpace(pack.SoundProfileId)
            ? null
            : pack.SoundProfileId.Trim();

        return new VibePackDefinition(
            Id: normalizedId,
            DisplayName: normalizedDisplayName,
            Description: normalizedDescription,
            CssAttributeValue: normalizedCss,
            SupportsDarkMode: pack.SupportsDarkMode,
            SupportsLightMode: pack.SupportsLightMode,
            EnableTactileMotion: pack.EnableTactileMotion,
            SoundProfileId: normalizedSound);
    }

    private static void RegisterPack(
        List<VibePackDefinition> orderedPacks,
        Dictionary<string, int> indexById,
        VibePackDefinition candidate)
    {
        var normalized = ValidateAndNormalize(candidate);
        if (indexById.TryGetValue(normalized.Id, out var existingIndex))
        {
            orderedPacks[existingIndex] = normalized;
        }
        else
        {
            indexById[normalized.Id] = orderedPacks.Count;
            orderedPacks.Add(normalized);
        }
    }
}
