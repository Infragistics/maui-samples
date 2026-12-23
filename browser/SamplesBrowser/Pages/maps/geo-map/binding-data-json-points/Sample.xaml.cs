// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.BindingDataJsonPoints;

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
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {

            this.MapBindingDataJsonPointsOnViewInit();
        };
    }

    public class WorldPlaceJson
    {
        public string Name { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public double Pop { get; set; }
        public string Country { get; set; }
        public bool Cap { get; set; }
    }

    //Maui: System.Action
    public async void MapBindingDataJsonPointsOnViewInit()
    {
        var map = this.map;
        var url = "https://static.infragistics.com/xplatform/data/WorldCities.json";
        using var client = new HttpClient();
        var json = await client.GetStringAsync(url);
        var array = JArray.Parse(json);
        var geoLocations = new List<WorldPlaceJson>();
        foreach (var item in array)
        {
            if (item.Value<bool>("cap") == false) continue;
            geoLocations.Add(new WorldPlaceJson
            {
                Name = item.Value<string>("name"),
                Lat = item.Value<double>("lat"),
                Lon = item.Value<double>("lon"),
                Pop = item.Value<double>("pop"),
                Country = item.Value<string>("country"),
                Cap = item.Value<bool>("cap")
            });
        }
        var series = new GeographicSymbolSeries
        {
            ItemsSource = geoLocations,
            LatitudeMemberPath = "Lat",
            LongitudeMemberPath = "Lon",
            MarkerBrush = new SolidColorBrush(Color.FromRgba((int)(255), (int)(255), (int)(255), (int)(255))),
            MarkerOutline = new SolidColorBrush(Color.FromRgba((int)(135), (int)(5), (int)(255), (int)(255))),
            Thickness = 1,
            MarkerType = MarkerType.Circle
        };
        map.Series.Add(series);
    }
}
