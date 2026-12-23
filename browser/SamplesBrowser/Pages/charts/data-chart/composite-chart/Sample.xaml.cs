// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.CompositeChart;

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
            chart.Legend = this.legend;
            xAxis.ItemsSource = this.CompanyIncomeStatement;
            series1.XAxis = this.xAxis;
            series1.YAxis = this.yAxis;
            series1.ItemsSource = this.CompanyIncomeStatement;
            series2.XAxis = this.xAxis;
            series2.YAxis = this.yAxis;
            series2.ItemsSource = this.CompanyIncomeStatement;
            series3.XAxis = this.xAxis;
            series3.YAxis = this.yAxis2;
            series3.ItemsSource = this.CompanyIncomeStatement;
            revenueCallouts.ItemsSource = this.CompanyIncomeStatement;
            revenueCallouts.TargetSeries = this.series1;
            expensesCallouts.ItemsSource = this.CompanyIncomeStatement;
            expensesCallouts.TargetSeries = this.series2;
            profitCallouts.TargetSeries = this.series3;

        };
    }

    private CompanyIncomeStatement _companyIncomeStatement = null;
    public CompanyIncomeStatement CompanyIncomeStatement
    {
        get
        {
            if (_companyIncomeStatement == null)
            {
                _companyIncomeStatement = new CompanyIncomeStatement();
            }
            return _companyIncomeStatement;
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
                DataChartCoreDescriptionModule.Register(context);
                DataChartCategoryCoreDescriptionModule.Register(context);
                DataChartCategoryDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
                DataChartAnnotationDescriptionModule.Register(context);
                CalloutLayerDescriptionModule.Register(context);
                NumberAbbreviatorDescriptionModule.Register(context);
                LegendDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
