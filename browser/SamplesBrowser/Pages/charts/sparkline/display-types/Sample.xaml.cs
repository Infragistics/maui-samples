// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.Sparkline.DisplayTypes;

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
    public string[] dropDownNames1 { get; } = new string[] { "Line", "Area", "Column", "WinLoss" };
    public string[] dropDownValues1 { get; } = new string[] { "Line", "Area", "Column", "WinLoss" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            DisplayType.DropDownNames = this.dropDownNames1;
            DisplayType.DropDownValues = this.dropDownValues1;
            chart.ItemsSource = this.SparklineWaveData;

        };
    }

    private SparklineWaveData _sparklineWaveData = null;
    public SparklineWaveData SparklineWaveData
    {
        get
        {
            if (_sparklineWaveData == null)
            {
                _sparklineWaveData = new SparklineWaveData();
            }
            return _sparklineWaveData;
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
                SparklineDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
