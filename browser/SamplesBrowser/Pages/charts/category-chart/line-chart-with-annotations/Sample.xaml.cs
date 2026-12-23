// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.LineChartWithAnnotations;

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
    public string[] dropDownNames1 { get; } = new string[] { "Both", "Horizontal", "Vertical", "None" };
    public string[] dropDownValues1 { get; } = new string[] { "Both", "Horizontal", "Vertical", "None" };
    public string[] includedProperties1 { get; } = new string[] { "Year", "America" };
    public MarkerTypeCollection markerTypes1 { get; } = new MarkerTypeCollection { MarkerType.Circle };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            CrosshairsDisplayMode.DropDownNames = this.dropDownNames1;
            CrosshairsDisplayMode.DropDownValues = this.dropDownValues1;
            chart.ItemsSource = this.EnergyRenewableGeneration;
            chart.IncludedProperties = this.includedProperties1;
            chart.MarkerTypes = this.markerTypes1;

        };
    }

    private EnergyRenewableGeneration _energyRenewableGeneration = null;
    public EnergyRenewableGeneration EnergyRenewableGeneration
    {
        get
        {
            if (_energyRenewableGeneration == null)
            {
                _energyRenewableGeneration = new EnergyRenewableGeneration();
            }
            return _energyRenewableGeneration;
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
                CategoryChartDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
