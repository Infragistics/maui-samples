// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalWaterfallChart;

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
            yAxis.ItemsSource = this.ProfitBridge;
            VerticalWaterfallSeries1.XAxis = this.xAxis;
            VerticalWaterfallSeries1.YAxis = this.yAxis;
            VerticalWaterfallSeries1.ItemsSource = this.ProfitBridge;

        };
    }

    private ProfitBridge _profitBridge = null;
    public ProfitBridge ProfitBridge
    {
        get
        {
            if (_profitBridge == null)
            {
                _profitBridge = new ProfitBridge();
            }
            return _profitBridge;
        }
    }

}
