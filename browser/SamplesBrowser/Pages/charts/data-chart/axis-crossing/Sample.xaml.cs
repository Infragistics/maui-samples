// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.AxisCrossing;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            xAxis.CrossingAxis = this.yAxis;
            yAxis.CrossingAxis = this.xAxis;
            sinSeries.XAxis = this.xAxis;
            sinSeries.YAxis = this.yAxis;
            sinSeries.ItemsSource = this.ScatterWaveData;
            cosSeries.XAxis = this.xAxis;
            cosSeries.YAxis = this.yAxis;
            cosSeries.ItemsSource = this.ScatterWaveData;

        };
    }

    private ScatterWaveData _scatterWaveData = null;
    public ScatterWaveData ScatterWaveData
    {
        get
        {
            if (_scatterWaveData == null)
            {
                _scatterWaveData = new ScatterWaveData();
            }
            return _scatterWaveData;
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
                DataChartScatterCoreDescriptionModule.Register(context);
                DataChartScatterDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
