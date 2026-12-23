// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalSplineChart;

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
            yAxis.ItemsSource = this.AtmosphereTemperatureByAltitude;
            VerticalSplineSeries1.XAxis = this.xAxis;
            VerticalSplineSeries1.YAxis = this.yAxis;
            VerticalSplineSeries1.ItemsSource = this.AtmosphereTemperatureByAltitude;
            VerticalSplineSeries2.XAxis = this.xAxis;
            VerticalSplineSeries2.YAxis = this.yAxis;
            VerticalSplineSeries2.ItemsSource = this.AtmosphereTemperatureByAltitude;

        };
    }

    private AtmosphereTemperatureByAltitude _atmosphereTemperatureByAltitude = null;
    public AtmosphereTemperatureByAltitude AtmosphereTemperatureByAltitude
    {
        get
        {
            if (_atmosphereTemperatureByAltitude == null)
            {
                _atmosphereTemperatureByAltitude = new AtmosphereTemperatureByAltitude();
            }
            return _atmosphereTemperatureByAltitude;
        }
    }

}
