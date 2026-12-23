// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.Sparkline.Markers;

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
    public string[] dropDownNames1 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownValues1 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownNames2 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownValues2 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownNames3 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownValues3 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownNames4 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownValues4 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownNames5 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownValues5 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownNames6 { get; } = new string[] { "Visible", "Collapsed" };
    public string[] dropDownValues6 { get; } = new string[] { "Visible", "Collapsed" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            FirstMarkerVisibilityEditor.DropDownNames = this.dropDownNames1;
            FirstMarkerVisibilityEditor.DropDownValues = this.dropDownValues1;
            HighMarkerVisibilityEditor.DropDownNames = this.dropDownNames2;
            HighMarkerVisibilityEditor.DropDownValues = this.dropDownValues2;
            LowMarkerVisibilityEditor.DropDownNames = this.dropDownNames3;
            LowMarkerVisibilityEditor.DropDownValues = this.dropDownValues3;
            NegativeMarkerVisibilityEditor.DropDownNames = this.dropDownNames4;
            NegativeMarkerVisibilityEditor.DropDownValues = this.dropDownValues4;
            LastMarkerVisibilityEditor.DropDownNames = this.dropDownNames5;
            LastMarkerVisibilityEditor.DropDownValues = this.dropDownValues5;
            MarkerVisibilityEditor.DropDownNames = this.dropDownNames6;
            MarkerVisibilityEditor.DropDownValues = this.dropDownValues6;
            chart.ItemsSource = this.SparklineProfitData;

        };
    }

    private SparklineProfitData _sparklineProfitData = null;
    public SparklineProfitData SparklineProfitData
    {
        get
        {
            if (_sparklineProfitData == null)
            {
                _sparklineProfitData = new SparklineProfitData();
            }
            return _sparklineProfitData;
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
