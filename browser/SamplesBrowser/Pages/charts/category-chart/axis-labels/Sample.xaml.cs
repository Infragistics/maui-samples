// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.AxisLabels;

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
    public string[] dropDownNames1 { get; } = new string[] { "0", "45", "90", "135", "180", "225", "270" };
    public string[] dropDownValues1 { get; } = new string[] { "0", "45", "90", "135", "180", "225", "270" };
    public string[] dropDownNames2 { get; } = new string[] { "-90", "-45", "0", "45", "90" };
    public string[] dropDownValues2 { get; } = new string[] { "-90", "-45", "0", "45", "90" };
    public string[] dropDownNames3 { get; } = new string[] { "red", "green" };
    public string[] dropDownValues3 { get; } = new string[] { "red", "green" };
    public string[] includedProperties1 { get; } = new string[] { "Year", "Europe", "China", "America" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            XAxisLabelAngleEditor.DropDownNames = this.dropDownNames1;
            XAxisLabelAngleEditor.DropDownValues = this.dropDownValues1;
            YAxisLabelAngleEditor.DropDownNames = this.dropDownNames2;
            YAxisLabelAngleEditor.DropDownValues = this.dropDownValues2;
            XAxisLabelTextColorEditor.DropDownNames = this.dropDownNames3;
            XAxisLabelTextColorEditor.DropDownValues = this.dropDownValues3;
            chart.ItemsSource = this.CountryRenewableElectricity;
            chart.IncludedProperties = this.includedProperties1;
            chart.Legend = this.legend;

        };
    }

    private CountryRenewableElectricity _countryRenewableElectricity = null;
    public CountryRenewableElectricity CountryRenewableElectricity
    {
        get
        {
            if (_countryRenewableElectricity == null)
            {
                _countryRenewableElectricity = new CountryRenewableElectricity();
            }
            return _countryRenewableElectricity;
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
