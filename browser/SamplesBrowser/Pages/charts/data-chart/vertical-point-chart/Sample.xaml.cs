// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.VerticalPointChart;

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
            yAxis.ItemsSource = this.FeatureSatisfactionScores;
            VerticalPointSeries1.XAxis = this.xAxis;
            VerticalPointSeries1.YAxis = this.yAxis;
            VerticalPointSeries1.ItemsSource = this.FeatureSatisfactionScores;
            VerticalPointSeries2.XAxis = this.xAxis;
            VerticalPointSeries2.YAxis = this.yAxis;
            VerticalPointSeries2.ItemsSource = this.FeatureSatisfactionScores;

        };
    }

    private FeatureSatisfactionScores _featureSatisfactionScores = null;
    public FeatureSatisfactionScores FeatureSatisfactionScores
    {
        get
        {
            if (_featureSatisfactionScores == null)
            {
                _featureSatisfactionScores = new FeatureSatisfactionScores();
            }
            return _featureSatisfactionScores;
        }
    }

}
