// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.MarkerTemplates;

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

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            chart.ItemsSource = this.EnergyGenerationChange;
            chart.Legend = this.legend;

        };
    }

    private EnergyGenerationChange _energyGenerationChange = null;
    public EnergyGenerationChange EnergyGenerationChange
    {
        get
        {
            if (_energyGenerationChange == null)
            {
                _energyGenerationChange = new EnergyGenerationChange();
            }
            return _energyGenerationChange;
        }
    }

    public void CategoryChartMarkerTemplateSeriesAdded(object sender, ChartSeriesEventArgs args)
    {
        // A category chart makes a series per column it is given, so there is no series in the
        // definition to hang a marker on. The chart says when it has made one, and this is where each
        // gets its marker: an svg, drawn in place of the built-in shapes. currentColor stands for the
        // series' own colors -- the fill takes the marker brush and the stroke the marker outline.
        var series = args.Series as MarkerSeries;
        if (series != null)
        {
            series.MarkerTemplateSVG = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"16\" height=\"16\" viewBox=\"0 0 24 24\"><path d=\"M12 1.5l3.1 6.3 6.9 1-5 4.9 1.2 6.9-6.2-3.3-6.2 3.3 1.2-6.9-5-4.9 6.9-1z\" fill=\"currentColor\" stroke=\"currentColor\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/></svg>";
        }
    }
}
