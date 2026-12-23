// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalLineChart;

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
            chart.Legend = this.legend;
            yAxis.ItemsSource = this.OceanTemperatureByDepth;
            VerticalLineSeries1.XAxis = this.xAxis;
            VerticalLineSeries1.YAxis = this.yAxis;
            VerticalLineSeries1.ItemsSource = this.OceanTemperatureByDepth;
            VerticalLineSeries2.XAxis = this.xAxis;
            VerticalLineSeries2.YAxis = this.yAxis;
            VerticalLineSeries2.ItemsSource = this.OceanTemperatureByDepth;

        };
    }

    private OceanTemperatureByDepth _oceanTemperatureByDepth = null;
    public OceanTemperatureByDepth OceanTemperatureByDepth
    {
        get
        {
            if (_oceanTemperatureByDepth == null)
            {
                _oceanTemperatureByDepth = new OceanTemperatureByDepth();
            }
            return _oceanTemperatureByDepth;
        }
    }

}
