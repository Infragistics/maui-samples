// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.HighVolume;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Charts;
using Infragistics.Maui.Controls.Layouts;
using System;
using System.Collections.Generic;
using System.Globalization;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public MarkerTypeCollection markerTypes1 { get; } = new MarkerTypeCollection { MarkerType.None };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            chart.MarkerTypes = this.markerTypes1;

            this.CategoryChartHighVolumeOnViewInit();
        };
    }

    private ComponentRenderer _componentRenderer = null;
    public ComponentRenderer Renderer
    {
        get
        {
            if (this._componentRenderer == null)
            {
                this._componentRenderer = Infragistics.Maui.Controls.Description.ComponentRendererHelper.CreateRenderer();
                var context = this._componentRenderer.Context;
                PropertyEditorPanelDescriptionModule.Register(context);
                CategoryChartDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: System.Action
    public void CategoryChartHighVolumeOnViewInit()
    {
        var chart = this.chart;
        chart.ItemsSource = CategoryChartVolumeData.Generate(CategoryChartVolumeData.Count);
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeHighVolumeDataPoints(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        CategoryChartVolumeData.Count = System.Convert.ToInt32(args.NewValue);
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonGenerateHighVolumeData(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        chart.ItemsSource = CategoryChartVolumeData.Generate(CategoryChartVolumeData.Count);
    }
}

// The data these performance samples bind is generated rather than stored, because their whole
// subject is how many points the chart will take -- the count comes from a control, so no fixed
// data item could stand in for it. Shared by the entry points that generate the first set and the
// button that generates another.
public class CategoryChartVolumeItem
{
    public string Label { get; set; }
    public double Value { get; set; }
}

public static class CategoryChartVolumeData
{
    private static Random random = new Random();

    // How many points to generate next. The slider writes it and the button reads it, because the
    // demo deliberately keeps them apart: regenerating a million points on every step of the slider
    // would make the slider unusable, which is the opposite of what a performance sample should show.
    public static int Count = 500000;

    // A random walk: each reading steps up to two either side of the one before, which gives a line
    // that looks like a signal rather than noise, at any length.
    public static List<CategoryChartVolumeItem> Generate(int count, double startValue = 0)
    {
        // Unseeded, except that the test hosts install a seeded randomness source, so that every run on
        // every platform generates the same walk.
        Func<double> nextDouble = random.NextDouble;
        var data = new List<CategoryChartVolumeItem>();
        var value = startValue;
        for (var i = 0; i <= count; i++)
        {
            value += nextDouble() * 4.0 - 2.0;
            var item = new CategoryChartVolumeItem();
            item.Label = ToShortString(i);
            item.Value = Math.Round(value);
            data.Add(item);
        }
        return data;
    }

    // Axis labels have no room for six digits, so the count is abbreviated the way the reader of a
    // chart this size would write it.
    public static string ToShortString(double largeValue)
    {
        if (largeValue >= 1000000)
        {
            return (Math.Round(largeValue / 100000) / 10).ToString(CultureInfo.InvariantCulture) + "m";
        }
        if (largeValue >= 1000)
        {
            return (Math.Round(largeValue / 100) / 10).ToString(CultureInfo.InvariantCulture) + "k";
        }
        return Math.Round(largeValue).ToString(CultureInfo.InvariantCulture);
    }
}
