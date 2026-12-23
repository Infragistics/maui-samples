// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.Sparkline.NormalRange;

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
    public string[] dropDownNames2 { get; } = new string[] { "0", "10", "15", "20", "25", "30" };
    public string[] dropDownValues2 { get; } = new string[] { "0", "10", "15", "20", "25", "30" };
    public string[] dropDownNames3 { get; } = new string[] { "0", "10", "15", "20", "25", "30" };
    public string[] dropDownValues3 { get; } = new string[] { "0", "10", "15", "20", "25", "30" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            NormalRangeVisibilityEditor.DropDownNames = this.dropDownNames1;
            NormalRangeVisibilityEditor.DropDownValues = this.dropDownValues1;
            NormalRangeMinimumEditor.DropDownNames = this.dropDownNames2;
            NormalRangeMinimumEditor.DropDownValues = this.dropDownValues2;
            NormalRangeMaximumEditor.DropDownNames = this.dropDownNames3;
            NormalRangeMaximumEditor.DropDownValues = this.dropDownValues3;
            chart.ItemsSource = this.SparklineMixedData;

        };
    }

    private SparklineMixedData _sparklineMixedData = null;
    public SparklineMixedData SparklineMixedData
    {
        get
        {
            if (_sparklineMixedData == null)
            {
                _sparklineMixedData = new SparklineMixedData();
            }
            return _sparklineMixedData;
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
