using System;
using System.Collections.Generic;
using SamplesBrowser.Services;
using Microsoft.Maui.Controls;

namespace SamplesBrowser.Pages;

public sealed partial class ComponentPage : ContentPage
{
    public ComponentPage(ComponentPageParameter param)
    {
        this.InitializeComponent();

        HeroTitle.Text = param.GroupName;
        HeroSubtitle.Text = $"Browse all {param.GroupName.ToLowerInvariant()} samples";

        HeroIconImage.Source = ImageSource.FromFile(ComponentIconHelper.InvertedIconFileForComponent(param.GroupName));

        var items = new List<SampleCardItem>();
        foreach (var comp in param.Components)
            foreach (var sample in comp.Samples)
                if (sample.ShowLink)
                    items.Add(new SampleCardItem
                    {
                        Name = sample.Name,
                        ComponentName = comp.Name,
                        Route = sample.Route
                    });

        BindableLayout.SetItemsSource(SampleCards, items);
    }

    private void SampleCard_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is string route)
            SampleSelected?.Invoke(this, route);
    }

    public event EventHandler<string> SampleSelected;
}
