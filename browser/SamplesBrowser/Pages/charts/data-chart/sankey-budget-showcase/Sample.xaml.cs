// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.SankeyBudgetShowcase;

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
            xAxis.ItemsSource = this.SankeyHouseholdStages;
            sankey.XAxis = this.xAxis;
            sankey.YAxis = this.yAxis;
            sankey.ItemsSource = this.SankeyHouseholdNodes;
            sankey.LinkSource = this.SankeyHouseholdLinks;
            nodeLabels.TargetSeries = this.sankey;

        };
    }

    private SankeyHouseholdStages _sankeyHouseholdStages = null;
    public SankeyHouseholdStages SankeyHouseholdStages
    {
        get
        {
            if (_sankeyHouseholdStages == null)
            {
                _sankeyHouseholdStages = new SankeyHouseholdStages();
            }
            return _sankeyHouseholdStages;
        }
    }

    private SankeyHouseholdNodes _sankeyHouseholdNodes = null;
    public SankeyHouseholdNodes SankeyHouseholdNodes
    {
        get
        {
            if (_sankeyHouseholdNodes == null)
            {
                _sankeyHouseholdNodes = new SankeyHouseholdNodes();
            }
            return _sankeyHouseholdNodes;
        }
    }

    private SankeyHouseholdLinks _sankeyHouseholdLinks = null;
    public SankeyHouseholdLinks SankeyHouseholdLinks
    {
        get
        {
            if (_sankeyHouseholdLinks == null)
            {
                _sankeyHouseholdLinks = new SankeyHouseholdLinks();
            }
            return _sankeyHouseholdLinks;
        }
    }

}
