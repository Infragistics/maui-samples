// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.TrendlineLayer;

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
            legend.Target = this.chart;
            xAxis.ItemsSource = this.CountryRenewableElectricity;
            lineSeries1.XAxis = this.xAxis;
            lineSeries1.YAxis = this.yAxis;
            lineSeries1.ItemsSource = this.CountryRenewableElectricity;
            trendLine1.TargetSeries = this.lineSeries1;
            trendLine2.TargetSeries = this.lineSeries1;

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
                DataChartCategoryDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
                DataChartAnnotationDescriptionModule.Register(context);
                DataChartCategoryTrendLineDescriptionModule.Register(context);
                TrendLineLayerDescriptionModule.Register(context);
                DataLegendDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
