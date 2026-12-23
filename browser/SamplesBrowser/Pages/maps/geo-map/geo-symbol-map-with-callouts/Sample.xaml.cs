// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Maps.GeoMap.GeoSymbolMapWithCallouts;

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
            GeoMap.Legend = this.legend;
            GeographicSymbolSeries1.ItemsSource = this.WorldCapitals2M;
            CalloutLayer1.ItemsSource = this.WorldCapitals2M;

        };
    }

    private WorldCapitals2M _worldCapitals2M = null;
    public WorldCapitals2M WorldCapitals2M
    {
        get
        {
            if (_worldCapitals2M == null)
            {
                _worldCapitals2M = new WorldCapitals2M();
            }
            return _worldCapitals2M;
        }
    }

}
