// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.BindingDataCsv;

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
using System.Globalization;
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

            this.MapBindingDataCsvOnViewInit();
        };
    }

    public class WorldPlaceCsv
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Population { get; set; }
    }

    //Maui: System.Action
    public async void MapBindingDataCsvOnViewInit()
    {
        var map = this.map;
        var url = "https://static.infragistics.com/xplatform/data/UsaCitiesPopulation.csv";
            using (var client = new HttpClient())
            {
                var csv = await client.GetStringAsync(url);
                var csvLines = csv.Split('\n');
                var geoLocations = new List<WorldPlaceCsv>();
                // parsing CSV data and creating geographic locations
                for (int i = 1; i < csvLines.Length; i++)
                {
                    var columns = csvLines[i].Split(',');
                    if (columns.Length < 4) continue;
                    geoLocations.Add(new WorldPlaceCsv
                    {
                        Name = columns[0],
                        Latitude = double.Parse(columns[1], CultureInfo.InvariantCulture),
                        Longitude = double.Parse(columns[2], CultureInfo.InvariantCulture),
                        Population = double.Parse(columns[3], CultureInfo.InvariantCulture)
                    });
                }
                // creating the series with the loaded data
                var series = new GeographicHighDensityScatterSeries
                {
                    Name = "hdSeries",
                    ItemsSource = geoLocations,
                    LatitudeMemberPath = "Latitude",
                    LongitudeMemberPath = "Longitude",
                    HeatMaximumColor = Colors.Red,
                    HeatMinimumColor = Colors.Black,
                    HeatMinimum = 0,
                    HeatMaximum = 5,
                    PointExtent = 1,
                    MouseOverEnabled = true
                };
                if (geoLocations.Count == 0) throw new InvalidOperationException("The CSV contained no geographic locations.");
                var rendered = new TaskCompletionSource<bool>();
                // MAUI raises the series' PropertyChanged for its read-only ProgressiveStatus as the native series reports it.
                System.ComponentModel.PropertyChangedEventHandler progressChanged = (sender, e) =>
                {
                    if (e.PropertyName == "ProgressiveStatus" && series.ProgressiveStatus == 100) rendered.TrySetResult(true);
                };
                series.PropertyChanged += progressChanged;
                try
                {
                    // adding the series to the geographic map
                    map.Series.Add(series);

                    var geoBounds = new Infragistics.Maui.Rect(-130, 15, Math.Abs(-130 + 65), Math.Abs(50 - 15));
                    // zooming to the bounds of the lower 48 states
                    map.ZoomToGeographic(geoBounds);
                    await rendered.Task;
                }
                finally
                {
                    series.PropertyChanged -= progressChanged;
                }
            }
    }
}
