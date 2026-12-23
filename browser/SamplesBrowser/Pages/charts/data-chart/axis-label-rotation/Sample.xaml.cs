// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.AxisLabelRotation;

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
    public string[] dropDownNames1 { get; } = new string[] { "None", "SizeChanging", "SizeChangingAndZoom" };
    public string[] dropDownValues1 { get; } = new string[] { "None", "SizeChanging", "SizeChangingAndZoom" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            AutoMarginAndAngleUpdateMode.DropDownNames = this.dropDownNames1;
            AutoMarginAndAngleUpdateMode.DropDownValues = this.dropDownValues1;
            xAxis.ItemsSource = this.TemperatureAverageDataLongLabels;
            colSeries1.XAxis = this.xAxis;
            colSeries1.YAxis = this.yAxis;
            colSeries1.ItemsSource = this.TemperatureAverageDataLongLabels;

        };
    }

    private TemperatureAverageDataLongLabels _temperatureAverageDataLongLabels = null;
    public TemperatureAverageDataLongLabels TemperatureAverageDataLongLabels
    {
        get
        {
            if (_temperatureAverageDataLongLabels == null)
            {
                _temperatureAverageDataLongLabels = new TemperatureAverageDataLongLabels();
            }
            return _temperatureAverageDataLongLabels;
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
                DataChartCategoryDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
