namespace Rafenely.UI.Foundation.Abstractions;

/// <summary>
/// Controls how the primary navigation chrome is positioned within the application shell.
/// </summary>
public enum NavigationLayoutMode
{
    /// <summary>
    /// Responsive default: sidebar on wide desktop, bottom bar on mobile portrait, and compact rail on mobile landscape.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// Always render the full left navigation sidebar.
    /// </summary>
    Sidebar = 1,

    /// <summary>
    /// Always render the thumb-friendly bottom navigation bar.
    /// </summary>
    BottomBar = 2,

    /// <summary>
    /// Always render the narrow left icon rail to maximize horizontal and vertical workspace area.
    /// </summary>
    CompactRail = 3
}

/// <summary>
/// Controls overall spacing and padding compactness across Foundation surfaces and controls.
/// </summary>
public enum UiDensity
{
    /// <summary>
    /// Balanced default spacing optimized for touch and desktop readability.
    /// </summary>
    Comfortable = 0,

    /// <summary>
    /// Tighter padding and gaps optimized for information-dense screens and compact viewports.
    /// </summary>
    Compact = 1
}

/// <summary>
/// Extension methods mapping layout and density enums to their canonical HTML <c>data-*</c> attribute values.
/// </summary>
public static class AppearanceLayoutExtensions
{
    /// <summary>
    /// Converts a <see cref="NavigationLayoutMode"/> value to its CSS <c>data-nav-mode</c> attribute string.
    /// </summary>
    /// <param name="mode">The navigation layout mode.</param>
    /// <returns>The canonical kebab-case attribute value.</returns>
    public static string ToCssAttributeValue(this NavigationLayoutMode mode) => mode switch
    {
        NavigationLayoutMode.Sidebar => "sidebar",
        NavigationLayoutMode.BottomBar => "bottom-bar",
        NavigationLayoutMode.CompactRail => "compact-rail",
        _ => "auto"
    };

    /// <summary>
    /// Converts a <see cref="UiDensity"/> value to its CSS <c>data-density</c> attribute string.
    /// </summary>
    /// <param name="density">The UI density setting.</param>
    /// <returns>The canonical lowercase attribute value.</returns>
    public static string ToCssAttributeValue(this UiDensity density) => density switch
    {
        UiDensity.Compact => "compact",
        _ => "comfortable"
    };
}
