// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.PieChart.Explosion;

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
    public IndexCollection explodedSlices1 { get; } = new IndexCollection { 1, 2 };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            chart.ExplodedSlices = this.explodedSlices1;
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
    public void PieChartExplosionSliceClick(object sender, SliceClickEventArgs e)
    {
        // Explosion is state the chart keeps for each slice, so a click toggles what the slice
        // already has rather than assigning the chart's exploded list. Selection is cleared so
        // that moving out is the only thing the click does.
        e.IsExploded = !e.IsExploded;
        e.IsSelected = false;
    }
}
