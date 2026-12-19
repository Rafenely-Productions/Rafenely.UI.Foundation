using System.Diagnostics.CodeAnalysis;

namespace Rafenely.UI.Foundation.Abstractions;

/// <summary>
/// Registry exposing built-in and application-registered <see cref="VibePackDefinition"/> packs.
/// </summary>
public interface IVibePackRegistry
{
    /// <summary>
    /// Gets all available vibe packs in registration order.
    /// </summary>
    IReadOnlyList<VibePackDefinition> Packs { get; }

    /// <summary>
    /// Gets the configured default vibe pack used when no valid preference is stored.
    /// </summary>
    VibePackDefinition DefaultPack { get; }

    /// <summary>
    /// Attempts to retrieve a vibe pack by its case-insensitive identifier.
    /// </summary>
    /// <param name="id">The vibe pack identifier to look up.</param>
    /// <param name="pack">When found, receives the matching <see cref="VibePackDefinition"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if a matching vibe pack is registered; otherwise, <see langword="false"/>.</returns>
    bool TryGetById(string? id, [NotNullWhen(true)] out VibePackDefinition? pack);

    /// <summary>
    /// Resolves a vibe pack by <paramref name="id"/>, falling back to <see cref="DefaultPack"/> when unrecognized.
    /// </summary>
    /// <param name="id">The requested vibe pack identifier.</param>
    /// <returns>The matching <see cref="VibePackDefinition"/>, or <see cref="DefaultPack"/> if not found.</returns>
    VibePackDefinition ResolveOrDefault(string? id);
}
