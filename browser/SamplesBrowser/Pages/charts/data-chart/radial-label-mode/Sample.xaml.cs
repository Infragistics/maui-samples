// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.RadialLabelMode;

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


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Auto", "Center", "ClosestPoint" };
    public string[] dropDownValues1 { get; } = new string[] { "Auto", "Center", "ClosestPoint" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            LabelMode.DropDownNames = this.dropDownNames1;
            LabelMode.DropDownValues = this.dropDownValues1;
            chart.Legend = this.legend;
            angleAxis.ItemsSource = this.FootballPlayerStats;
            RadialColumnSeries1.ItemsSource = this.FootballPlayerStats;
            RadialColumnSeries1.AngleAxis = this.angleAxis;
            RadialColumnSeries1.ValueAxis = this.radiusAxis;
            RadialColumnSeries2.ItemsSource = this.FootballPlayerStats;
            RadialColumnSeries2.AngleAxis = this.angleAxis;
            RadialColumnSeries2.ValueAxis = this.radiusAxis;

        };
    }

    private FootballPlayerStats _footballPlayerStats = null;
    public FootballPlayerStats FootballPlayerStats
    {
        get
        {
            if (_footballPlayerStats == null)
            {
                _footballPlayerStats = new FootballPlayerStats();
            }
            return _footballPlayerStats;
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
                DataChartRadialDescriptionModule.Register(context);
                DataChartRadialCoreDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
                DataChartAnnotationDescriptionModule.Register(context);
                LegendDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
