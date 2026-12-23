// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.RadialSankeyHighlightedOverlay;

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
            angleAxis.ItemsSource = this.SankeyIncomeStages;
            radialSankey.AngleAxis = this.angleAxis;
            radialSankey.RadiusAxis = this.radiusAxis;
            radialSankey.LinkSource = this.SankeyIncomeFlow;
            nodeLabels.TargetSeries = this.radialSankey;

        };
    }

    private SankeyIncomeStages _sankeyIncomeStages = null;
    public SankeyIncomeStages SankeyIncomeStages
    {
        get
        {
            if (_sankeyIncomeStages == null)
            {
                _sankeyIncomeStages = new SankeyIncomeStages();
            }
            return _sankeyIncomeStages;
        }
    }

    private SankeyIncomeFlow _sankeyIncomeFlow = null;
    public SankeyIncomeFlow SankeyIncomeFlow
    {
        get
        {
            if (_sankeyIncomeFlow == null)
            {
                _sankeyIncomeFlow = new SankeyIncomeFlow();
            }
            return _sankeyIncomeFlow;
        }
    }

}
