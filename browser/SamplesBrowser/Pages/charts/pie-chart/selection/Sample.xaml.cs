// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.PieChart.Selection;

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
            chart.ItemsSource = this.EnergyMarketShare;
            chart.Legend = this.legend;

        };
    }

    private EnergyMarketShare _energyMarketShare = null;
    public EnergyMarketShare EnergyMarketShare
    {
        get
        {
            if (_energyMarketShare == null)
            {
                _energyMarketShare = new EnergyMarketShare();
            }
            return _energyMarketShare;
        }
    }

    //Maui: Infragistics.Maui.Controls.Charts.SliceClickEventHandler
    public void PieChartSelectionSliceClick(object sender, SliceClickEventArgs e)
    {
        // Selecting a slice also moves it out of the pie, so that the selection the chart is
        // tracking is visible from the shape as well as from the styling.
        e.IsExploded = !e.IsExploded;
        e.IsSelected = true;
    }
}
