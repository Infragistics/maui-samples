// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalStepAreaChart;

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
            yAxis.ItemsSource = this.MonthlyRainfallByCity;
            VerticalStepAreaSeries1.XAxis = this.xAxis;
            VerticalStepAreaSeries1.YAxis = this.yAxis;
            VerticalStepAreaSeries1.ItemsSource = this.MonthlyRainfallByCity;
            VerticalStepAreaSeries2.XAxis = this.xAxis;
            VerticalStepAreaSeries2.YAxis = this.yAxis;
            VerticalStepAreaSeries2.ItemsSource = this.MonthlyRainfallByCity;

        };
    }

    private MonthlyRainfallByCity _monthlyRainfallByCity = null;
    public MonthlyRainfallByCity MonthlyRainfallByCity
    {
        get
        {
            if (_monthlyRainfallByCity == null)
            {
                _monthlyRainfallByCity = new MonthlyRainfallByCity();
            }
            return _monthlyRainfallByCity;
        }
    }

}
