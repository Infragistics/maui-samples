// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.AxisGridlines;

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
    public string[] dropDownNames1 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownValues1 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownNames2 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownValues2 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownNames3 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownValues3 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownNames4 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownValues4 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownNames5 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] dropDownValues5 { get; } = new string[] { "gray", "darkslategray", "salmon", "cornflowerblue", "darkgreen" };
    public string[] includedProperties1 { get; } = new string[] { "Year", "Europe", "China", "America" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            XAxisStroke.DropDownNames = this.dropDownNames1;
            XAxisStroke.DropDownValues = this.dropDownValues1;
            XAxisMajorStroke.DropDownNames = this.dropDownNames2;
            XAxisMajorStroke.DropDownValues = this.dropDownValues2;
            YAxisStroke.DropDownNames = this.dropDownNames3;
            YAxisStroke.DropDownValues = this.dropDownValues3;
            YAxisMajorStroke.DropDownNames = this.dropDownNames4;
            YAxisMajorStroke.DropDownValues = this.dropDownValues4;
            YAxisMinorStroke.DropDownNames = this.dropDownNames5;
            YAxisMinorStroke.DropDownValues = this.dropDownValues5;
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
