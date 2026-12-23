// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.BarChartOverlapping;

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
    public CalloutPlacementPositionsCollection allowedPositions2 { get; } = new CalloutPlacementPositionsCollection { CalloutPlacementPositions.Right };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            Chart.Legend = this.legend;
            yAxis1.ItemsSource = this.RoadblocksToSuccess;
            yAxis2.ItemsSource = this.RoadblocksToSuccess;
            BarSeries1.XAxis = this.xAxis;
            BarSeries1.YAxis = this.yAxis1;
            BarSeries1.ItemsSource = this.RoadblocksToSuccess;
            BarSeries2.XAxis = this.xAxis;
            BarSeries2.YAxis = this.yAxis2;
            BarSeries2.ItemsSource = this.RoadblocksToSuccess;
            CalloutLayer1.AllowedPositions = this.allowedPositions1;
            CalloutLayer2.AllowedPositions = this.allowedPositions2;

        };
    }

    private RoadblocksToSuccess _roadblocksToSuccess = null;
    public RoadblocksToSuccess RoadblocksToSuccess
    {
        get
        {
            if (_roadblocksToSuccess == null)
            {
                _roadblocksToSuccess = new RoadblocksToSuccess();
            }
            return _roadblocksToSuccess;
        }
    }

}
