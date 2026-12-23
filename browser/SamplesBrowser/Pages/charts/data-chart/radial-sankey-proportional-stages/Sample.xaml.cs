// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.RadialSankeyProportionalStages;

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
            angleAxis.ItemsSource = this.SankeyIncomeStageWeights;
            radialSankey.AngleAxis = this.angleAxis;
            radialSankey.RadiusAxis = this.radiusAxis;
            radialSankey.LinkSource = this.SankeyIncomeFlow;

        };
    }

    private SankeyIncomeStageWeights _sankeyIncomeStageWeights = null;
    public SankeyIncomeStageWeights SankeyIncomeStageWeights
    {
        get
        {
            if (_sankeyIncomeStageWeights == null)
            {
                _sankeyIncomeStageWeights = new SankeyIncomeStageWeights();
            }
            return _sankeyIncomeStageWeights;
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
