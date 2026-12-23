// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.RadialSankeyBudgetFlow;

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
            angleAxis.ItemsSource = this.SankeyBudgetStages;
            radialSankey.AngleAxis = this.angleAxis;
            radialSankey.RadiusAxis = this.radiusAxis;
            radialSankey.ItemsSource = this.SankeyBudgetNodes;
            radialSankey.LinkSource = this.SankeyBudgetLinks;

        };
    }

    private SankeyBudgetStages _sankeyBudgetStages = null;
    public SankeyBudgetStages SankeyBudgetStages
    {
        get
        {
            if (_sankeyBudgetStages == null)
            {
                _sankeyBudgetStages = new SankeyBudgetStages();
            }
            return _sankeyBudgetStages;
        }
    }

    private SankeyBudgetNodes _sankeyBudgetNodes = null;
    public SankeyBudgetNodes SankeyBudgetNodes
    {
        get
        {
            if (_sankeyBudgetNodes == null)
            {
                _sankeyBudgetNodes = new SankeyBudgetNodes();
            }
            return _sankeyBudgetNodes;
        }
    }

    private SankeyBudgetLinks _sankeyBudgetLinks = null;
    public SankeyBudgetLinks SankeyBudgetLinks
    {
        get
        {
            if (_sankeyBudgetLinks == null)
            {
                _sankeyBudgetLinks = new SankeyBudgetLinks();
            }
            return _sankeyBudgetLinks;
        }
    }

}
