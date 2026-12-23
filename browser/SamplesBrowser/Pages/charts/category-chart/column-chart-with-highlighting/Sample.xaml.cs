// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.ColumnChartWithHighlighting;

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
using Infragistics.Maui.Controls.Charts;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Auto", "Brighten", "BrightenSpecific", "FadeOthers", "FadeOthersSpecific", "None" };
    public string[] dropDownValues1 { get; } = new string[] { "Auto", "Brighten", "BrightenSpecific", "FadeOthers", "FadeOthersSpecific", "None" };
    public string[] dropDownNames2 { get; } = new string[] { "Auto", "DirectlyOver", "NearestItems", "NearestItemsAndSeries", "NearestItemsRetainMainShapes" };
    public string[] dropDownValues2 { get; } = new string[] { "Auto", "DirectlyOver", "NearestItems", "NearestItemsAndSeries", "NearestItemsRetainMainShapes" };
    public string[] dropDownNames3 { get; } = new string[] { "Auto", "MatchSeries", "None" };
    public string[] dropDownValues3 { get; } = new string[] { "Auto", "MatchSeries", "None" };
    public string[] includedProperties1 { get; } = new string[] { "Month", "HighNY", "HighLA" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            HighlightingMode.DropDownNames = this.dropDownNames1;
            HighlightingMode.DropDownValues = this.dropDownValues1;
            HighlightingBehavior.DropDownNames = this.dropDownNames2;
            HighlightingBehavior.DropDownValues = this.dropDownValues2;
            LegendHighlightingMode.DropDownNames = this.dropDownNames3;
            LegendHighlightingMode.DropDownValues = this.dropDownValues3;
            chart.ItemsSource = this.TemperatureRangeData;
            chart.IncludedProperties = this.includedProperties1;
            chart.Legend = this.legend;

        };
    }

    private TemperatureRangeData _temperatureRangeData = null;
    public TemperatureRangeData TemperatureRangeData
    {
        get
        {
            if (_temperatureRangeData == null)
            {
                _temperatureRangeData = new TemperatureRangeData();
            }
            return _temperatureRangeData;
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
                LegendDescriptionModule.Register(context);
                CategoryChartDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
