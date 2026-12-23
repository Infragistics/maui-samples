using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SamplesBrowser.Pages;
using SamplesBrowser.Services;
using Microsoft.Maui.Controls;

namespace SamplesBrowser;

/// <summary>Item bound to each card in the home "Browse by component" grid.</summary>
internal sealed class HomeComponentCardItem
{
    public string Name        { get; init; } = "";
    public string GroupName   { get; init; } = "";
    public string Description { get; init; } = "";
    /// <summary>The inverted card icon, as MAUI packages it.</summary>
    public string IconFile    { get; init; } = "";
    /// <summary>The component: tag used by the navigation logic.</summary>
    public string Tag         { get; init; } = "";
}

/// <summary>
/// One row of the navigation pane, which MAUI has no NavigationView for: the home item, a group
/// header, a component (which expands to its samples) or a sample.
/// </summary>
internal sealed class NavItem : BindableObject
{
    public enum NavItemKind { Home, Header, Component, Sample }

    public NavItemKind Kind { get; init; }
    public string Text { get; init; } = "";
    public string Tag { get; init; } = "";
    public ImageSource Icon { get; init; }
    internal TocGroup Group { get; init; }
    internal List<NavItem> Children { get; } = new();
    public bool HasChildren => Children.Count > 0;

    public static readonly BindableProperty IsExpandedProperty =
        BindableProperty.Create(nameof(IsExpanded), typeof(bool), typeof(NavItem), false,
            propertyChanged: (b, o, n) => ((NavItem)b).OnPropertyChanged(nameof(ExpanderGlyph)));

    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>A triangle pointing down when expanded, right when collapsed.</summary>
    public string ExpanderGlyph => IsExpanded ? "\u25BE" : "\u25B8";
}

/// <summary>Picks the template for a navigation row by its kind.</summary>
internal sealed class NavItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate Header { get; set; }
    public DataTemplate Top { get; set; }
    public DataTemplate Sample { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) =>
        ((NavItem)item).Kind switch
        {
            NavItem.NavItemKind.Header => Header,
            NavItem.NavItemKind.Sample => Sample,
            _ => Top,
        };
}

public sealed partial class MainPage : FlyoutPage
{
    private readonly TocService _tocService = new();
    private bool _initialized;
    private readonly ObservableCollection<NavItem> _navItems = new();

    public MainPage()
    {
        this.InitializeComponent();
        NavList.ItemsSource = _navItems;
        Loaded += NavView_Loaded;
    }

    private async void NavView_Loaded(object sender, EventArgs e)
    {
        if (_initialized) return;
        _initialized = true;
        Flyout.IsEnabled = false;
        IsGestureEnabled = false;
        try
        {
            await System.Threading.Tasks.Task.WhenAll(
                _tocService.LoadAsync(), ComponentAssemblyPreloader.Ready);
            await ComponentControlWarmup.RunAsync(WarmupHost);
            BuildNavigation();
            ShowHome();
        }
        finally
        {
            StartupProgress.IsRunning = false;
            StartupOverlay.IsVisible = false;
            Flyout.IsEnabled = true;
            IsGestureEnabled = true;
        }
    }

    private void BuildNavigation()
    {
        _navItems.Clear();
        _navItems.Add(new NavItem
        {
            Kind = NavItem.NavItemKind.Home,
            Text = "Home",
            Tag = "home",
            Icon = ImageSource.FromFile("icon_nav_home.png")
        });

        if (_tocService.Toc == null) return;

        foreach (var group in _tocService.Toc.Groups)
        {
            // Group header (e.g. "Charts", "Gauges")
            _navItems.Add(new NavItem { Kind = NavItem.NavItemKind.Header, Text = group.Name });

            foreach (var component in group.Components)
            {
                // Component item (e.g. "Category Chart") - expands to show samples
                var compItem = new NavItem
                {
                    Kind = NavItem.NavItemKind.Component,
                    Text = component.Name,
                    Tag = $"component:{group.Name}:{component.Name}",
                    Icon = ComponentIconHelper.NavIconForComponent(component.Name),
                    Group = group
                };

                foreach (var sample in component.Samples)
                {
                    if (!sample.ShowLink) continue;

                    compItem.Children.Add(new NavItem
                    {
                        Kind = NavItem.NavItemKind.Sample,
                        Text = sample.Name,
                        Tag = sample.Route,
                    });
                }

                _navItems.Add(compItem);
            }
        }
    }

    private void ShowHome()
    {
        _ = ContentFrame.PopToRootAsync();

        if (_tocService.Toc == null || BindableLayout.GetItemsSource(HomeComponentCards) != null) return;

        var featured = new[]
        {
            ("Category Chart",  "Charts", "Visualize trends with lines, splines, steps, waterfalls and more across a shared category axis."),
            ("Data Chart",      "Charts", "A highly composable chart supporting unlimited series combinations, annotations, and interactions."),
            ("Pie Chart",       "Charts", "Display proportional data as slices of a circle, with explode, labels, and legend support."),
            ("Sparkline",       "Charts", "Compact inline charts perfect for embedding rich data trends directly within grids and lists."),
        };

        var items = new List<HomeComponentCardItem>();
        foreach (var (compName, groupName, description) in featured)
        {
            items.Add(new HomeComponentCardItem
            {
                Name        = compName,
                GroupName   = groupName,
                Description = description,
                IconFile    = ComponentIconHelper.InvertedIconFileForComponent(compName),
                Tag         = $"component:{groupName}:{compName}"
            });
        }
        BindableLayout.SetItemsSource(HomeComponentCards, items);
    }

    private void HomeComponent_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not string tag) return;
        NavigateToComponent(tag);
    }

    private void NavigateToComponent(string tag)
    {
        if (_tocService.Toc == null) return;
        var parts = tag.Split(':', 3);
        if (parts.Length < 3) return;
        var group = _tocService.Toc.Groups.Find(g => g.Name == parts[1]);
        var comp  = group?.Components.Find(c => c.Name == parts[2]);
        if (comp == null) return;

        var param = new ComponentPageParameter
        {
            GroupName  = comp.Name,
            Components = new List<TocComponent> { comp }
        };
        ShowComponentPage(param);
    }

    private void NavItem_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not NavItem item) return;

        if (item.Kind == NavItem.NavItemKind.Home)
        {
            ShowHome();
            CloseFlyoutOnPhone();
            return;
        }

        if (item.Kind == NavItem.NavItemKind.Component && item.Group != null)
        {
            ToggleExpanded(item);
            var compName = item.Tag.Split(':')[2];
            var comp = item.Group.Components.Find(c => c.Name == compName);
            if (comp != null)
            {
                var param = new ComponentPageParameter
                {
                    GroupName  = comp.Name,
                    Components = new List<TocComponent> { comp }
                };
                ShowComponentPage(param);
            }
            return;
        }

        if (item.Kind == NavItem.NavItemKind.Sample &&
            SampleRegistry.Samples.TryGetValue(item.Tag, out var factory))
        {
            ShowSample(item.Tag, factory);
            CloseFlyoutOnPhone();
        }
    }

    // A component's samples appear below it while it is expanded, as NavigationView shows its
    // MenuItems.
    private void ToggleExpanded(NavItem item)
    {
        var index = _navItems.IndexOf(item);
        if (index < 0 || !item.HasChildren) return;
        if (item.IsExpanded)
        {
            foreach (var child in item.Children) _navItems.Remove(child);
            item.IsExpanded = false;
        }
        else
        {
            for (var i = 0; i < item.Children.Count; i++) _navItems.Insert(index + 1 + i, item.Children[i]);
            item.IsExpanded = true;
        }
    }

    private void ShowComponentPage(ComponentPageParameter param)
    {
        var page = new ComponentPage(param);
        page.SampleSelected += OnComponentPageSampleSelected;
        _ = ContentFrame.PushAsync(page);
    }

    private void OnComponentPageSampleSelected(object sender, string route)
    {
        if (SampleRegistry.Samples.TryGetValue(route, out var factory))
        {
            ShowSample(route, factory);
        }
    }

    private void ShowSample(string route, Func<object> factory)
    {
        _ = ContentFrame.PushAsync(new SampleHostPage(
            new SampleHostParameter { Route = route, Factory = factory }, GetSampleTitle(route)));
    }

    private void CloseFlyoutOnPhone()
    {
        if (DeviceInfo.Idiom == DeviceIdiom.Phone) IsPresented = false;
    }

    private string GetSampleTitle(string route)
    {
        if (_tocService.Toc == null) return route;
        foreach (var group in _tocService.Toc.Groups)
            foreach (var comp in group.Components)
                foreach (var sample in comp.Samples)
                    if (sample.Route == route)
                        return comp.Name + " - " + sample.Name;
        return route;
    }
}
