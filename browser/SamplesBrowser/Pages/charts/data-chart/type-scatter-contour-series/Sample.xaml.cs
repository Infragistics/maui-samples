// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.TypeScatterContourSeries;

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
            series.XAxis = this.xAxis1;
            series.YAxis = this.yAxis1;
            series.ItemsSource = this.ScatterMagneticFieldData;

        };
    }

    private ScatterMagneticFieldData _scatterMagneticFieldData = null;
    public ScatterMagneticFieldData ScatterMagneticFieldData
    {
        get
        {
            if (_scatterMagneticFieldData == null)
            {
                _scatterMagneticFieldData = new ScatterMagneticFieldData();
            }
            return _scatterMagneticFieldData;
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
                ScatterContourSeriesDescriptionModule.Register(context);
                ValueBrushScaleDescriptionModule.Register(context);
                LinearContourValueResolverDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
