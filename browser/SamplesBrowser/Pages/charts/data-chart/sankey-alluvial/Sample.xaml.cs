// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.SankeyAlluvial;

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
    public string[] dimensionMemberPaths1 { get; } = new string[] { "Region", "Product", "Channel" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            xAxis.ItemsSource = this.SankeyOrderStages;
            sankey.XAxis = this.xAxis;
            sankey.YAxis = this.yAxis;
            sankeyLayoutAdapter1.LinkItemsSource = this.SankeyOrderChannels;
            sankeyLayoutAdapter1.DimensionMemberPaths = this.dimensionMemberPaths1;
            nodeLabels.TargetSeries = this.sankey;

        };
    }

    private SankeyOrderStages _sankeyOrderStages = null;
    public SankeyOrderStages SankeyOrderStages
    {
        get
        {
            if (_sankeyOrderStages == null)
            {
                _sankeyOrderStages = new SankeyOrderStages();
            }
            return _sankeyOrderStages;
        }
    }

    private SankeyOrderChannels _sankeyOrderChannels = null;
    public SankeyOrderChannels SankeyOrderChannels
    {
        get
        {
            if (_sankeyOrderChannels == null)
            {
                _sankeyOrderChannels = new SankeyOrderChannels();
            }
            return _sankeyOrderChannels;
        }
    }

}
