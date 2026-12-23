// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.SankeyMonthlyFlow;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
using System;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "July", "August", "September" };
    public string[] dropDownValues1 { get; } = new string[] { "July", "August", "September" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            editor.ComponentRenderer = this.Renderer;
            editor.Target = this.chart;
            MonthEditor.DropDownNames = this.dropDownNames1;
            MonthEditor.DropDownValues = this.dropDownValues1;
            xAxis.ItemsSource = this.SankeyBudgetStages;
            sankey.XAxis = this.xAxis;
            sankey.YAxis = this.yAxis;
            sankey.ItemsSource = this.SankeyBudgetNodes;
            sankey.LinkSource = this.SankeyBudgetMonths;
            nodeLabels.TargetSeries = this.sankey;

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

    private SankeyBudgetMonths _sankeyBudgetMonths = null;
    public SankeyBudgetMonths SankeyBudgetMonths
    {
        get
        {
            if (_sankeyBudgetMonths == null)
            {
                _sankeyBudgetMonths = new SankeyBudgetMonths();
            }
            return _sankeyBudgetMonths;
        }
    }

    private ComponentRenderer _componentRenderer = null;
    public ComponentRenderer Renderer
    {
        get
        {
            if (this._componentRenderer == null)
            {
                this._componentRenderer = Infragistics.Maui.Controls.Description.ComponentRendererHelper.CreateRenderer();
                var context = this._componentRenderer.Context;
                PropertyEditorPanelDescriptionModule.Register(context);
                DataChartCoreDescriptionModule.Register(context);
                DataChartCategoryCoreDescriptionModule.Register(context);
                DataChartFlowDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
                DataChartAnnotationDescriptionModule.Register(context);
                AnnotationLayerProxyDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeSankeyMonth(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var chart = this.chart;
        var month = args.NewValue.ToString();
        var series = chart.Series;
        for (var i = 0; i < series.Count; i++)
        {
            var sankey = series[i] as SankeySeries;
            if (sankey != null)
            {
                // The links carry one value column per month; reading another column animates the
                // flows to that month's values (ShouldAnimateOnDataSourceSwap + TransitionDuration).
                sankey.LinkValueMemberPath = month;
            }
        }
    }
}
