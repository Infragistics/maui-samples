// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

// The template brings both MAUI's and Infragistics' geometry types in; the shapes take Infragistics'.

namespace SamplesBrowser.Pages.Maps.GeoMap.BindingDataModel;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls.Charts;
using Infragistics.Maui.Controls.Maps;
using System;
using System.Collections.Generic;
using System.Linq;
using Point = Infragistics.Maui.Point;
using Rect = Infragistics.Maui.Rect;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {

            this.MapBindingDataModelOnViewInit();
        };
    }

    //Maui: System.Action
    public void MapBindingDataModelOnViewInit()
    {
        var geoMap = this.geoMap;
        geoMap.UpdateZoomWindow(new Infragistics.Maui.Rect(0.2, 0.1, 0.6, 0.6));

        var CityDAL = new WorldCity() { Lat = 32.763, Lon = -96.663, Country = "US", Name = "Dallas" };
        var CitySYD = new WorldCity() { Lat = -33.889, Lon = 151.028, Country = "Australia", Name = "Sydney" };
        var CityNZL = new WorldCity() { Lat = -36.848, Lon = 174.763, Country = "New Zealand", Name = "Auckland" };
        var CityQTR = new WorldCity() { Lat = 25.285, Lon = 51.531, Country = "Qatar", Name = "Doha" };
        var CityPAN = new WorldCity() { Lat = 8.949, Lon = -79.4, Country = "Panama", Name = "Panama" };
        var CityCHL = new WorldCity() { Lat = -33.475, Lon = -70.647, Country = "Chile", Name = "Santiago" };
        var CityJAP = new WorldCity() { Lat = 35.683, Lon = 139.809, Country = "Japan", Name = "Tokyo" };
        var CityALT = new WorldCity() { Lat = 33.795, Lon = -84.349, Country = "US", Name = "Atlanta" };
        var CityJOH = new WorldCity() { Lat = -26.178, Lon = 28.004, Country = "South Africa", Name = "Johannesburg" };
        var CityNYC = new WorldCity() { Lat = 40.75, Lon = -74.0999, Country = "US", Name = "New York" };
        var CitySNG = new WorldCity() { Lat = 1.229, Lon = 104.177, Country = "Singapore", Name = "Singapore" };
        var CityMOS = new WorldCity() { Lat = 55.75, Lon = 37.7, Country = "Russia", Name = "Moscow" };
        var CityROM = new WorldCity() { Lat = 41.88, Lon = 12.52, Country = "Italy", Name = "Roma" };
        var CityLAX = new WorldCity() { Lat = 34.0, Lon = -118.25, Country = "US", Name = "Los Angeles" };

        var flights = new List<FlightInfo>() {
            new FlightInfo() { Origin = CityDAL, Dest = CitySNG, Color = "Green" },
            new FlightInfo() { Origin = CityMOS, Dest = CityNZL, Color = "Red" },
            new FlightInfo() { Origin = CityCHL, Dest = CityJAP, Color = "Blue" },
            new FlightInfo() { Origin = CityPAN, Dest = CityROM, Color = "Orange" },
            new FlightInfo() { Origin = CityALT, Dest = CityJOH, Color = "Black" },
            new FlightInfo() { Origin = CityNYC, Dest = CityQTR, Color = "Purple" },
            new FlightInfo() { Origin = CityLAX, Dest = CitySYD, Color = "Gray" }
        };

        // the route first, so that the cities at either end of it draw on top
        for (var i = 0; i < flights.Count; i++)
        {
            AddFlightRoute(geoMap, flights[i], i);
            AddFlightCities(geoMap, flights[i], i);
        }
    }

    /// <summary>The flight itself, as a great circle path between its two cities.</summary>
    public void AddFlightRoute(XamGeographicMap geoMap, FlightInfo flight, int index)
    {
        var geoOrigin = new GeoLocation() { Lat = flight.Origin.Lat, Lon = flight.Origin.Lon };
        var geoDest = new GeoLocation() { Lat = flight.Dest.Lat, Lon = flight.Dest.Lon };
        var geoDistance = WorldUtils.CalcDistance(geoOrigin, geoDest);
        var geoRoutes = new List<FlightInfo>() {
            new FlightInfo() {
                Points = WorldUtils.CalcPaths(geoOrigin, geoDest),
                Origin = flight.Origin,
                Dest = flight.Dest,
                Distance = geoDistance,
                Time = geoDistance / 850
            }
        };

        var lineSeries = new GeographicPolylineSeries();
        lineSeries.Name = "flight" + index + "Route";
        lineSeries.ItemsSource = geoRoutes;
        lineSeries.ShapeMemberPath = "Points";
        lineSeries.ShapeStrokeThickness = 9;
        lineSeries.ShapeOpacity = 0.5;
        lineSeries.ShapeStroke = BrushFromName(flight.Color);
        geoMap.Series.Add(lineSeries);
    }

    /// <summary>The cities at either end, in the flight's own colour.</summary>
    public void AddFlightCities(XamGeographicMap geoMap, FlightInfo flight, int index)
    {
        var geoLocations = new List<WorldCity>() { flight.Origin, flight.Dest };

        var symbolSeries = new GeographicSymbolSeries();
        symbolSeries.Name = "flight" + index + "Cities";
        symbolSeries.ItemsSource = geoLocations;
        symbolSeries.MarkerType = Infragistics.Maui.Controls.Charts.MarkerType.Circle;
        symbolSeries.LatitudeMemberPath = "Lat";
        symbolSeries.LongitudeMemberPath = "Lon";
        symbolSeries.MarkerBrush = BrushFromName("White");
        symbolSeries.MarkerOutline = BrushFromName(flight.Color);
        symbolSeries.Thickness = 1;
        geoMap.Series.Add(symbolSeries);
    }
    /// <summary>Flight colours are named MAUI Colors, which are its static fields.</summary>
    public static SolidColorBrush BrushFromName(string name)
    {
        var color = typeof(Colors).GetField(name)?.GetValue(null) as Color;
        return new SolidColorBrush(color ?? Colors.Gray);
    }
}

public class GeoLocation
{
    public double Lat { get; set; }
    public double Lon { get; set; }
}

public class WorldCity
{
    public double Lat { get; set; }
    public double Lon { get; set; }
    public double Pop { get; set; }
    public string Country { get; set; }
    public string Name { get; set; }
    public bool Cap { get; set; }
}

public static class WorldUtils
{
    public static List<List<Point>> CalcPaths(GeoLocation origin, GeoLocation dest)
    {
        int interval = 200;
        var paths = new List<List<Point>>() { new List<Point>() };
        int pathID = 0;
        double distance = WorldUtils.CalcDistance(origin, dest);

        if (distance <= interval)
        {
            paths[pathID].Add(new Point() { X = dest.Lon, Y = dest.Lat });
        }
        else
        {
            GeoLocation current = origin;
            GeoLocation previous = origin;

            for(int dist = interval; dist <= distance; dist += interval)
            {
                previous = current;

                paths[pathID].Add(new Point() { X = current.Lon, Y = current.Lat });

                double bearing = WorldUtils.CalcBearing(current, dest);
                current = WorldUtils.CalcDestination(current, bearing, interval);

                if (previous.Lon > 150 && current.Lon < -150)
                {
                    paths[pathID].Add(new Point() { X = 180, Y = current.Lat });
                    paths.Add(new List<Point>());
                    pathID++;
                    current = new GeoLocation() { Lon = -180, Lat = current.Lat };
                }
                else if(previous.Lon < -150 && current.Lon > 150)
                {
                    paths[pathID].Add(new Point() { X = -180, Y = current.Lat });
                    paths.Add(new List<Point>());
                    pathID++;
                    current = new GeoLocation() { Lon = 180, Lat = current.Lat };
                }
            }

            paths[pathID].Add(new Point() { X = dest.Lon, Y = dest.Lat });

        }

        return paths;

    }

    public static double CalcBearing(GeoLocation origin, GeoLocation dest)
    {
        origin = WorldUtils.ToRadianLocation(origin);
        dest = WorldUtils.ToRadianLocation(dest);

        double range = (dest.Lon - origin.Lon);

        double y = Math.Sin(range) * Math.Cos(dest.Lat);
        double x = Math.Cos(origin.Lat) * Math.Sin(dest.Lat) - Math.Sin(origin.Lat) * Math.Cos(dest.Lat) * Math.Cos(range);
        double angle = Math.Atan2(y, x);

        return WorldUtils.ToDegreesNormalized(angle);
    }

    public static GeoLocation CalcDestination(GeoLocation origin, double bearing, double distance)
    {
        double radius = 6371.0;

        origin = WorldUtils.ToRadianLocation(origin);
        bearing = WorldUtils.ToRadians(bearing);

        distance = distance / radius;

        double lat = Math.Asin(Math.Sin(origin.Lat) * Math.Cos(distance) +
           Math.Cos(origin.Lat) * Math.Sin(distance) * Math.Cos(bearing));
        double x = Math.Sin(bearing) * Math.Sin(distance) * Math.Cos(origin.Lat);
        double y = Math.Cos(distance) - Math.Sin(origin.Lat) * Math.Sin(origin.Lat);
        double lon = origin.Lon + Math.Atan2(x, y);
        // normalize lon to coordinate between -180º and +180º
        lon = (lon + 3 * Math.PI) % (2 * Math.PI) - Math.PI;

        lon = WorldUtils.ToDegrees(lon);
        lat = WorldUtils.ToDegrees(lat);

        return new GeoLocation() { Lat = lat, Lon = lon };
    }

    public static double CalcDistance(GeoLocation origin, GeoLocation dest)
    {
        origin = WorldUtils.ToRadianLocation(origin);
        dest = WorldUtils.ToRadianLocation(dest);

        double sinProd = Math.Sin(origin.Lat) * Math.Sin(dest.Lat);
        double cosProd = Math.Cos(origin.Lat) * Math.Cos(dest.Lat);
        double lonDelta = (dest.Lon - origin.Lon);

        double angle = Math.Acos(sinProd + cosProd * Math.Cos(lonDelta));
        double distance = angle * 6371.0;
        return distance;
    }

    public static GeoLocation ToRadianLocation(GeoLocation geoPoint)
    {
        double x = WorldUtils.ToRadians(geoPoint.Lon);
        double y = WorldUtils.ToRadians(geoPoint.Lat);

        return new GeoLocation() { Lon = x, Lat = y };
    }

    public static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }

    public static double ToDegrees(double radians)
    {
        return (radians * 180.0 / Math.PI);
    }

    public static double ToDegreesNormalized(double radians)
    {
        double degrees = WorldUtils.ToDegrees(radians);
        degrees = (degrees + 360) % 360;
        return degrees;
    }

    public static string ToStringLat(double latitude)
    {
        string str = Math.Abs(latitude) + "°";
        return latitude > 0 ? str + "N" : str + "S";
    }

    public static string ToStringLon(double coordinate)
    {
        double val = Math.Abs(coordinate);
        string str = val.ToString();
        return coordinate > 0 ? str + "°E" : str + "°W";
    }

    public static string ToStringAbbr(double value)
    {
        if (value > 1000000000000)
        {
            return (value / 1000000000000).ToString("N1") + " T";
    }
        else if (value > 1000000000)
        {
            return (value / 1000000000).ToString("N1") + " B";
      }
        else if (value > 1000000)
        {
            return (value / 1000000).ToString("N1") + " M";
      }
        else if (value > 1000)
        {
            return (value / 1000).ToString("N1") + " K";
      }
        return value.ToString("N0");
    }

    public static double GetLongitude(GeoLocation location)
    {
        return location.Lon;
    }

    public static double GetLatitude(GeoLocation location)
    {
        return location.Lat;
    }

    public static Rect GetBounds(List<GeoLocation> locations)
    {
        double minLat = 90;
        double maxLat = -90;
        double minLon = 180;
        double maxLon = -180;

        foreach(GeoLocation gl in locations)
        {
            double curLon = WorldUtils.GetLongitude(gl);
            double curLat = WorldUtils.GetLatitude(gl);

            if (!double.IsNaN(curLon))
            {
                minLon = Math.Min(minLon, curLon);
                maxLon = Math.Max(maxLon, curLon);
            }

            if (!double.IsNaN(curLat))
            {
                minLat = Math.Min(minLat, curLat);
                maxLat = Math.Min(maxLat, curLat);
            }
        }

        Infragistics.Maui.Rect geoBounds = new Infragistics.Maui.Rect(minLon, minLat, Math.Abs(maxLon - minLon), Math.Abs(maxLat - minLat));
        return geoBounds;
    }

    public static List<Point> GetNightShapes()
    {
        List<Point> line = new List<Point>();

        for(int lon = -180; lon <= 180; lon += 1)
        {
            double x = lon;
            double y = 75 * Math.Cos(lon * Math.PI / 180);
            line.Add(new Point(x, y));
        }

        return line;
    }
}

public class FlightInfo
{
    public WorldCity Origin { get; set; }
    public WorldCity Dest { get; set; }
    public double Distance { get; set; }
    public double Time { get; set; }
    public List<List<Point>> Points { get; set; }
    public string Color { get; set; }
}
