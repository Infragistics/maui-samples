// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.ShapeStyling;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Maps;
using System;
using Infragistics.Maui.Controls.Charts;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {

            this.ShapeFileOnViewInit();
        };
    }

    private ShapeDataSource Data;

    //Maui: System.Action
    public void ShapeFileOnViewInit()
    {
        var geoMap = this.geoMap;

        this.Data = new ShapeDataSource()
        {
            ShapefileSource = new Uri("https://static.infragistics.com/xplatform/shapes/world_countries_all.shp"),
            DatabaseSource = new Uri("https://static.infragistics.com/xplatform/shapes/world_countries_all.dbf")
        };

        var shapeSeries = (GeographicShapeSeries)geoMap.Series[0];
        shapeSeries.ShapefileDataSource = this.Data;
        geoMap.BackgroundContent = null;
    }

    //Maui: Infragistics.Maui.Controls.Charts.AssigningShapeStyleEventHandler
    public void ShapeFileStyling(object sender, AssigningShapeStyleEventArgs args)
    {
        // conditional styling based on the Continent field loaded from the DBF file. The event
        // covers a range of items rather than one, so the record is asked for by index.
        var record = args.GetItems(args.StartIndex, args.EndIndex)[0] as ShapefileRecord;
        var continent = record?.Fields["Continent"] as string;

        Color fill;
        if (continent == "Africa") {
            fill = Color.FromRgba((int)(0xEC), (int)(0xB9), (int)(0x12), (int)(0xFF));
        } else if (continent == "Asia") {
            fill = Color.FromRgba((int)(0xE1), (int)(0x1D), (int)(0x1D), (int)(0xFF));
        } else if (continent == "Europe") {
            fill = Color.FromRgba((int)(0x28), (int)(0x94), (int)(0xEC), (int)(0xFF));
        } else if (continent == "South America" || continent == "North America") {
            fill = Color.FromRgba((int)(0x0C), (int)(0xC3), (int)(0x08), (int)(0xFF));
        } else if (continent == "Australia") {
            fill = Color.FromRgba((int)(0xB4), (int)(0x2A), (int)(0xE9), (int)(0xFF));
        } else {
            fill = Colors.Gray;
        }
        args.Fill = new SolidColorBrush(fill);
        args.Stroke = new SolidColorBrush(Colors.Black);
    }
}
