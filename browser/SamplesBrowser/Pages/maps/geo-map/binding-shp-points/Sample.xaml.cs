// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.BindingShpPoints;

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

            this.MapBindingShpPointsLoad();
        };
    }

    private MapMultipleShapesReaders mapMultipleShapesReaders = new MapMultipleShapesReaders();

    /// <summary>
    /// A shapefile is fetched and parsed asynchronously, so the source is given the method that turns
    /// its records into data when they arrive — a method of the supporting item this one requires.
    /// </summary>
    //Maui: System.Action
    public void MapBindingShpPointsLoad()
    {
        var root = "https://static.infragistics.com/xplatform/shapes/";
        var readers = this.mapMultipleShapesReaders;
        var map = this.map;

        var sds = new ShapeDataSource();
        sds.ImportCompleted += (sender, args) =>
        {
                if (args.Error != null) throw args.Error;
                readers.ReadPoints(sender, args, map);
        };
        sds.ShapefileSource = new Uri(root + "WorldCities.shp");
        sds.DatabaseSource = new Uri(root + "WorldCities.dbf");
    }
}

/// <summary>
/// What each of the three shapefiles becomes once it has loaded: records turned into data, bound to
/// the series that draws them.
///
/// These are handlers for a shapefile converter's ImportCompleted, and the converter is created in
/// code by the item that requires this one — so there is nothing in a description to bind them to,
/// and they are not initializers either. A supporting item is what they are: a type asked for by
/// name, whose methods the loader wires up.
/// </summary>
public class MapMultipleShapesReaders
{
    /// <summary>Country shapes, with the fields the tooltip shows taken from the .DBF file.</summary>
    public void ReadPolygons(object sender, AsyncCompletedEventArgs e, XamGeographicMap map)
    {
        var sds = sender as ShapeDataSource;
        var geoPolygons = new List<object>();
        // parsing shapefile data and creating geo-polygons
        foreach (var record in sds)
        {
            // using field/column names from .DBF file
            geoPolygons.Add(new
            {
                points = record.Points,
                name = record.Fields["NAME"],
                gdp = record.Fields["GDP"],
                population = record.Fields["POPULATION"]
            });
        }

        var polygonSeries = map.Series[0] as GeographicShapeSeries;
        polygonSeries.ItemsSource = geoPolygons;
    }

    /// <summary>Connections between places, each record one path.</summary>
    public void ReadPolylines(object sender, AsyncCompletedEventArgs e, XamGeographicMap map)
    {
        var sds = sender as ShapeDataSource;
        var geoPolylines = new List<object>();
        // parsing shapefile data and creating geo-polylines
        foreach (var record in sds)
        {
            // using field/column names from .DBF file
            geoPolylines.Add(new
            {
                points = record.Points,
                name = record.Fields["Name"],
                capacity = record.Fields["CapacityG"],
                distance = record.Fields["DistanceKM"],
                // a route whose in-service year is blank has no InService field at all
                service = record.Fields.ContainsKey("InService") ? record.Fields["InService"] : null
            });
        }

        var lineSeries = map.Series[1] as GeographicPolylineSeries;
        lineSeries.ItemsSource = geoPolylines;
    }

    /// <summary>Cities with a known population, one point per record.</summary>
    public void ReadPoints(object sender, AsyncCompletedEventArgs e, XamGeographicMap map)
    {
        var sds = sender as ShapeDataSource;
        var geoLocations = new List<object>();
        // parsing shapefile data and creating geo-locations
        foreach (var record in sds)
        {
            var pop = (double)record.Fields["POPULATION"];
            if (pop > 0)
            {
                // each of these records holds a single point
                // using field/column names from .DBF file
                geoLocations.Add(new
                {
                    latitude = record.Points[0][0].Y,
                    longitude = record.Points[0][0].X,
                    city = record.Fields["NAME"],
                    population = pop
                });
            }
        }

        for (var i = 0; i < map.Series.Count; i++)
        {
            var symbolSeries = map.Series[i] as GeographicSymbolSeries;
            if (symbolSeries != null && symbolSeries.Name == "symbolSeries")
            {
                symbolSeries.ItemsSource = geoLocations;
                return;
            }
        }
        throw new InvalidOperationException("No geographic symbol series named symbolSeries.");
    }
}
