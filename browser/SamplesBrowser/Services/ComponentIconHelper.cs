using Microsoft.Maui.Controls;
namespace SamplesBrowser.Services;

/// <summary>Shared icon/brush helpers used by both MainPage and ComponentPage.</summary>
internal static class ComponentIconHelper
{
    /// <summary>
    /// A navigation item's icon: the drawn icon of the components that have one (as the WinUI
    /// browser's path icons, here Assets/icons/components/nav), otherwise the component's line icon.
    /// The WinUI browser draws the others as Segoe glyphs, a font MAUI's image sources cannot draw
    /// from and the mobile heads do not have, so the browser's own icons serve every head.
    /// </summary>
    public static ImageSource NavIconForComponent(string name)
    {
        var n = name.ToLowerInvariant();
        if (n.Contains("sparkline"))
            return ImageSource.FromFile("icon_nav_sparkline.png");

        if (n.Contains("bullet"))
            return ImageSource.FromFile("icon_nav_bulletgraph.png");

        if (n.Contains("radial gauge") || n.Contains("radialgauge"))
            return ImageSource.FromFile("icon_nav_radialgauge.png");

        if (n.Contains("linear gauge") || n.Contains("lineargauge"))
            return ImageSource.FromFile("icon_nav_lineargauge.png");

        return ImageSource.FromFile(LineIconFileForComponent(name));
    }

    public static string LineIconFileForComponent(string name) => name.ToLowerInvariant() switch
    {
        var n when n.Contains("category chart") => "icon_categorychart_line.png",
        var n when n.Contains("dashboard")      => "icon_dashboard_line.png",
        var n when n.Contains("data pie")       => "icon_pie_line.png",
        var n when n.Contains("data chart")     => "icon_datachart_line.png",
        var n when n.Contains("doughnut")       => "icon_doughnut_line.png",
        var n when n.Contains("pie")            => "icon_pie_line.png",
        var n when n.Contains("sparkline")      => "icon_sparkline_line.png",
        var n when n.Contains("bullet")         => "icon_bulletgraph_line.png",
        var n when n.Contains("linear gauge")   => "icon_lineargauge_line.png",
        var n when n.Contains("radial gauge")   => "icon_radialgauge_line.png",
        var n when n.Contains("toolbar")        => "icon_toolbar_line.png",
        var n when n.Contains("tree")           => "icon_treemap_line.png",
        var n when n.Contains("geo map")        => "icon_geomap_line.png",
        var n when n.Contains("color")          => "icon_color_line.png",
        var n when n.Contains("data grid")      => "icon_datagrid_line.png",
        _                                       => "icon_component_line.png"
    };

    public static string InvertedIconFileForComponent(string name) => name.ToLowerInvariant() switch
    {
        var n when n.Contains("category chart") => "icon_categorychart_inverted.png",
        var n when n.Contains("dashboard")      => "icon_dashboard_inverted.png",
        var n when n.Contains("data pie")       => "icon_pie_inverted.png",
        var n when n.Contains("data chart")     => "icon_datachart_inverted.png",
        var n when n.Contains("doughnut")       => "icon_doughnut_inverted.png",
        var n when n.Contains("pie")            => "icon_pie_inverted.png",
        var n when n.Contains("sparkline")      => "icon_sparkline_inverted.png",
        var n when n.Contains("bullet")         => "icon_bulletgraph_inverted.png",
        var n when n.Contains("radial gauge")   => "icon_radialgauge_inverted.png",
        var n when n.Contains("linear gauge")   => "icon_lineargauge_inverted.png",
        var n when n.Contains("toolbar")        => "icon_toolbar_inverted.png",
        var n when n.Contains("tree")           => "icon_treemap_inverted.png",
        var n when n.Contains("geo map")        => "icon_geomap_inverted.png",
        var n when n.Contains("color")          => "icon_color_inverted.png",
        var n when n.Contains("data grid")      => "icon_datagrid_inverted.png",
        _                                       => "icon_component_inverted.png"
    };
}
