// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.ChartHighlightFilterMultipleSeries;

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
            PropertyEditor.ComponentRenderer = this.Renderer;
            PropertyEditor.Target = this.chart;
            xAxis.ItemsSource = this.CountryRenewableElectricity;
            ColumnSeries1.XAxis = this.xAxis;
            ColumnSeries1.YAxis = this.yAxis;
            ColumnSeries1.ItemsSource = this.CountryRenewableElectricity;
            ColumnSeries1.HighlightedItemsSource = this.CountryRenewableElectricityFiltered;
            ColumnSeries2.XAxis = this.xAxis;
            ColumnSeries2.YAxis = this.yAxis;
            ColumnSeries2.ItemsSource = this.CountryRenewableElectricity;
            ColumnSeries2.HighlightedItemsSource = this.CountryRenewableElectricityFiltered;
            ColumnSeries3.XAxis = this.xAxis;
            ColumnSeries3.YAxis = this.yAxis;
            ColumnSeries3.ItemsSource = this.CountryRenewableElectricity;
            ColumnSeries3.HighlightedItemsSource = this.CountryRenewableElectricityFiltered;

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

    private CountryRenewableElectricityFiltered _countryRenewableElectricityFiltered = null;
    public CountryRenewableElectricityFiltered CountryRenewableElectricityFiltered
    {
        get
        {
            if (_countryRenewableElectricityFiltered == null)
            {
                _countryRenewableElectricityFiltered = new CountryRenewableElectricityFiltered();
            }
            return _countryRenewableElectricityFiltered;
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
                DataChartCategoryDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
