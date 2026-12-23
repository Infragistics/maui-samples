// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalStepLineChart;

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
            yAxis.ItemsSource = this.PolicyRatesByQuarter;
            VerticalStepLineSeries1.XAxis = this.xAxis;
            VerticalStepLineSeries1.YAxis = this.yAxis;
            VerticalStepLineSeries1.ItemsSource = this.PolicyRatesByQuarter;
            VerticalStepLineSeries2.XAxis = this.xAxis;
            VerticalStepLineSeries2.YAxis = this.yAxis;
            VerticalStepLineSeries2.ItemsSource = this.PolicyRatesByQuarter;

        };
    }

    private PolicyRatesByQuarter _policyRatesByQuarter = null;
    public PolicyRatesByQuarter PolicyRatesByQuarter
    {
        get
        {
            if (_policyRatesByQuarter == null)
            {
                _policyRatesByQuarter = new PolicyRatesByQuarter();
            }
            return _policyRatesByQuarter;
        }
    }

}
