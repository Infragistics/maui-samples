// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalChartCombined;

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
            yAxis.ItemsSource = this.RegionalSalesTargets;
            BarSeries1.XAxis = this.xAxis;
            BarSeries1.YAxis = this.yAxis;
            BarSeries1.ItemsSource = this.RegionalSalesTargets;
            VerticalLineSeries2.XAxis = this.xAxis;
            VerticalLineSeries2.YAxis = this.yAxis;
            VerticalLineSeries2.ItemsSource = this.RegionalSalesTargets;

        };
    }

    private RegionalSalesTargets _regionalSalesTargets = null;
    public RegionalSalesTargets RegionalSalesTargets
    {
        get
        {
            if (_regionalSalesTargets == null)
            {
                _regionalSalesTargets = new RegionalSalesTargets();
            }
            return _regionalSalesTargets;
        }
    }

}
