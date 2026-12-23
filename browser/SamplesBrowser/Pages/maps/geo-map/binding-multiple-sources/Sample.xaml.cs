// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Maps.GeoMap.BindingMultipleSources;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            lineSeries.ItemsSource = this.WorldFlights;
            gridSeries.ItemsSource = this.WorldGridlines;
            symbolSeries.ItemsSource = this.WorldAirports;

        };
    }

    private WorldFlights _worldFlights = null;
    public WorldFlights WorldFlights
    {
        get
        {
            if (_worldFlights == null)
            {
                _worldFlights = new WorldFlights();
            }
            return _worldFlights;
        }
    }

    private WorldGridlines _worldGridlines = null;
    public WorldGridlines WorldGridlines
    {
        get
        {
            if (_worldGridlines == null)
            {
                _worldGridlines = new WorldGridlines();
            }
            return _worldGridlines;
        }
    }

    private WorldAirports _worldAirports = null;
    public WorldAirports WorldAirports
    {
        get
        {
            if (_worldAirports == null)
            {
                _worldAirports = new WorldAirports();
            }
            return _worldAirports;
        }
    }

}
