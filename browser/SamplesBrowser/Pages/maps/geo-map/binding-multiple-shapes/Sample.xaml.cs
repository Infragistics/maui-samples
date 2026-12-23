// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.BindingMultipleShapes;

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
            symbolSeries.ItemsSource = this.WorldCities;

            this.MapMultipleShapesLoad();
        };
    }

    private WorldCities _worldCities = null;
    public WorldCities WorldCities
    {
        get
        {
            if (_worldCities == null)
            {
                _worldCities = new WorldCities();
            }
            return _worldCities;
        }
    }

    private MapMultipleShapesReaders mapMultipleShapesReaders = new MapMultipleShapesReaders();

    /// <summary>
    /// Three shapefiles, each read into the series that draws it. A shapefile is fetched and parsed
    /// asynchronously, so each source is given the method that turns its records into data when it
    /// arrives — those methods belong to the supporting item this one requires.
    /// </summary>
    //Maui: System.Action
    public void MapMultipleShapesLoad()
    {
        var root = "https://static.infragistics.com/xplatform/shapes/";
        var readers = this.mapMultipleShapesReaders;
        var map = this.geoMap;

        var sdsPolygons = new ShapeDataSource();
        sdsPolygons.ImportCompleted += (s, e) => readers.ReadPolygons(s, e, map);
        sdsPolygons.ShapefileSource = new Uri(root + "WorldCountries.shp");
        sdsPolygons.DatabaseSource = new Uri(root + "WorldCountries.dbf");

        var sdsPolylines = new ShapeDataSource();
        sdsPolylines.ImportCompleted += (s, e) => readers.ReadPolylines(s, e, map);
        sdsPolylines.ShapefileSource = new Uri(root + "WorldCableRoutes.shp");
        sdsPolylines.DatabaseSource = new Uri(root + "WorldCableRoutes.dbf");

        var sdsLocations = new ShapeDataSource();
        sdsLocations.ImportCompleted += (s, e) => readers.ReadPoints(s, e, map);
        sdsLocations.ShapefileSource = new Uri(root + "WorldCities.shp");
        sdsLocations.DatabaseSource = new Uri(root + "WorldCities.dbf");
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
