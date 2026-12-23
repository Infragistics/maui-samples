// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalSplineAreaChart;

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
            yAxis.ItemsSource = this.WebsiteVisitsByHour;
            VerticalSplineAreaSeries1.XAxis = this.xAxis;
            VerticalSplineAreaSeries1.YAxis = this.yAxis;
            VerticalSplineAreaSeries1.ItemsSource = this.WebsiteVisitsByHour;
            VerticalSplineAreaSeries2.XAxis = this.xAxis;
            VerticalSplineAreaSeries2.YAxis = this.yAxis;
            VerticalSplineAreaSeries2.ItemsSource = this.WebsiteVisitsByHour;

        };
    }

    private WebsiteVisitsByHour _websiteVisitsByHour = null;
    public WebsiteVisitsByHour WebsiteVisitsByHour
    {
        get
        {
            if (_websiteVisitsByHour == null)
            {
                _websiteVisitsByHour = new WebsiteVisitsByHour();
            }
            return _websiteVisitsByHour;
        }
    }

}
