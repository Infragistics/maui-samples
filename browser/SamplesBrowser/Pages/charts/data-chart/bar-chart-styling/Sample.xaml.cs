// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.BarChartStyling;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls.Charts;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public CalloutPlacementPositionsCollection allowedPositions1 { get; } = new CalloutPlacementPositionsCollection { CalloutPlacementPositions.Right };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            yAxis.ItemsSource = this.OnlineShoppingSearches;
            BarSeries1.XAxis = this.xAxis;
            BarSeries1.YAxis = this.yAxis;
            BarSeries1.ItemsSource = this.OnlineShoppingSearches;
            CalloutLayer1.AllowedPositions = this.allowedPositions1;
            CalloutLayer1.ItemsSource = this.OnlineShoppingSearches;

        };
    }

    private OnlineShoppingSearches _onlineShoppingSearches = null;
    public OnlineShoppingSearches OnlineShoppingSearches
    {
        get
        {
            if (_onlineShoppingSearches == null)
            {
                _onlineShoppingSearches = new OnlineShoppingSearches();
            }
            return _onlineShoppingSearches;
        }
    }

}
