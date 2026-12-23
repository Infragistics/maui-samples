// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalAreaChart;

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
            yAxis.ItemsSource = this.PopulationByAgeGroup;
            VerticalAreaSeries1.XAxis = this.xAxis;
            VerticalAreaSeries1.YAxis = this.yAxis;
            VerticalAreaSeries1.ItemsSource = this.PopulationByAgeGroup;
            VerticalAreaSeries2.XAxis = this.xAxis;
            VerticalAreaSeries2.YAxis = this.yAxis;
            VerticalAreaSeries2.ItemsSource = this.PopulationByAgeGroup;

        };
    }

    private PopulationByAgeGroup _populationByAgeGroup = null;
    public PopulationByAgeGroup PopulationByAgeGroup
    {
        get
        {
            if (_populationByAgeGroup == null)
            {
                _populationByAgeGroup = new PopulationByAgeGroup();
            }
            return _populationByAgeGroup;
        }
    }

}
