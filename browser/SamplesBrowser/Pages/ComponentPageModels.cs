using System.Collections.Generic;
using SamplesBrowser.Services;
using Microsoft.Maui.Controls;

namespace SamplesBrowser.Pages;

public sealed class SampleCardItem
{
    public string Name { get; init; } = "";
    public string ComponentName { get; init; } = "";
    public string Route { get; init; } = "";

    /// <summary>
    /// What the card's badge shows: the component's inverted icon. The WinUI browser shows a Segoe
    /// glyph per sample, a font MAUI's image sources cannot draw from and the mobile heads do not have.
    /// </summary>
    public ImageSource Icon => ImageSource.FromFile(ComponentIconHelper.InvertedIconFileForComponent(ComponentName));
}

public sealed class ComponentPageParameter
{
    public string GroupName { get; init; } = "";
    public List<TocComponent> Components { get; init; } = new();
}
