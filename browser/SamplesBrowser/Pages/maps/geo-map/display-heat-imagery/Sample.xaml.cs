// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.DisplayHeatImagery;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
using Infragistics.Maui.Controls.Maps;
using System;
using System.Collections.Generic;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {

            this.MapDisplayHeatImageryOnViewInit();
        };
    }

    //Maui: System.Action
    public void MapDisplayHeatImageryOnViewInit()
    {
        var map = this.map;
        map.ZoomToGeographic(new Infragistics.Maui.Rect(-134.5, 16.0, 70.0, 37.0));

        var root = "https://static.infragistics.com/xplatform/shapes/";

        var sds = new ShapeDataSource();
        sds.ImportCompleted += (s, e) =>
        {
                if (e.Error != null) throw e.Error;
                var latitudes = new List<double>();
                var longitudes = new List<double>();
                var populations = new List<double>();
                // parsing shapefile data and creating geographic locations
                foreach (var record in sds)
                {
                    for (int j = 0; j < record.Points.Count; j++)
                    {
                        var pointsList = record.Points[j];
                        for (int k = 0; k < pointsList.Count; k++)
                        {
                            latitudes.Add(pointsList[k].Y);
                            longitudes.Add(pointsList[k].X);
                        }
                    }
                    // using field/column names from .DBF file
                    var value = (double)record.Fields["POP2010"];
                    populations.Add(value >= 0 ? value : 0);
                }

                // the heat map's tiles are generated from the three parallel arrays: where each reading
                // is, and how large it is
                // generating heat map imagery tiles
                var gen = new HeatTileGenerator();
                gen.XValues = longitudes.ToArray();
                gen.YValues = latitudes.ToArray();
                gen.Values = populations.ToArray();
                gen.BlurRadius = 6;
                gen.MaxBlurRadius = 20;
                gen.UseBlurRadiusAdjustedForZoom = true;
                gen.MinimumColor = Color.FromRgba(100, 255, 0, 128);
                gen.MaximumColor = Color.FromRgba(255, 255, 0, 128);
                gen.UseGlobalMinMax = true;
                gen.UseGlobalMinMaxAdjustedForZoom = true;
                gen.UseLogarithmicScale = true;
                gen.ScaleColors = new Color[]
                {
                    Color.FromRgba(0, 0, 255, 64),
                    Color.FromRgba(0, 255, 255, 96),
                    Color.FromRgba(50, 205, 50, 68),
                    Color.FromRgba(255, 255, 0, 180),
                    Color.FromRgba(255, 0, 0, 200)
                };

                var tileImagery = new TileGeneratorMapImagery();
                tileImagery.TileGenerator = gen;

                // Bind the imagery to the series declared in the sample JSON.
                var series = (GeographicTileSeries)map.Series[0];
                series.TileImagery = tileImagery;
        };
        sds.ShapefileSource = new Uri(root + "AmericanCities.shp");
        sds.DatabaseSource = new Uri(root + "AmericanCities.dbf");
    }
}
