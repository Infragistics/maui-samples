// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.BindingShpFile;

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
using System.Collections.Generic;
using System.ComponentModel;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {

            this.MapBindingShpFileLoad();
        };
    }

    private MapShpFileReaders mapShpFileReaders = new MapShpFileReaders();

    /// <summary>
    /// A shapefile is fetched and parsed asynchronously, so the source is given the method that turns
    /// its records into data when they arrive — a method of the supporting item this one requires.
    /// </summary>
    //Maui: System.Action
    public void MapBindingShpFileLoad()
    {
        var root = "https://static.infragistics.com/xplatform/shapes/";
        var readers = this.mapShpFileReaders;
        var map = this.map;

        var sds = new ShapeDataSource();
        sds.ImportCompleted += (s, e) => readers.ReadRoutes(s, e, map);
        sds.ShapefileSource = new Uri(root + "WorldCableRoutes.shp");
        sds.DatabaseSource = new Uri(root + "WorldCableRoutes.dbf");
    }
}

/// <summary>
/// What the shapefile becomes once it has loaded: records turned into routes, bound to the series
/// that draws them.
///
/// A handler for the shapefile converter's ImportCompleted, and the converter is created in code by
/// the item that requires this one — so there is nothing in a description to bind it to, and it is
/// not an initializer either.
/// </summary>
public class MapShpFileReaders
{
    /// <summary>Each record is one cable route, with the fields the database holds beside it.</summary>
    public void ReadRoutes(object sender, AsyncCompletedEventArgs e, XamGeographicMap map)
    {
        var sds = sender as ShapeDataSource;
        var geoRoutes = new List<object>();
        // parsing shapefile data and creating geo-locations
        foreach (var record in sds)
        {
            // using field/column names from .DBF file
            geoRoutes.Add(new
            {
                points = record.Points,
                name = record.Fields["Name"],
                capacity = record.Fields["CapacityG"],
                distance = record.Fields["DistanceKM"]
            });
        }

        var lineSeries = map.Series[0] as GeographicPolylineSeries;
        lineSeries.ItemsSource = geoRoutes;
    }
}
