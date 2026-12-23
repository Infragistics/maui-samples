// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.FormatSpecifiers;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            legend.Target = this.chart;
            var numberFormatSpecifier2 = new NumberFormatSpecifier();
            numberFormatSpecifier2.Style = "currency";
            numberFormatSpecifier2.MaximumFractionDigits = 2;
            numberFormatSpecifier2.MinimumFractionDigits = 2;
            legend.ValueFormatSpecifiers = new object[] { numberFormatSpecifier2 };
            chart.ItemsSource = this.HighestGrossingMovies;
            var numberFormatSpecifier4 = new NumberFormatSpecifier();
            numberFormatSpecifier4.Style = "currency";
            numberFormatSpecifier4.MaximumFractionDigits = 2;
            numberFormatSpecifier4.MinimumFractionDigits = 2;
            chart.DataToolTipValueFormatSpecifiers = new object[] { numberFormatSpecifier4 };
            var numberFormatSpecifier6 = new NumberFormatSpecifier();
            numberFormatSpecifier6.Style = "currency";
            numberFormatSpecifier6.MinimumFractionDigits = 0;
            chart.YAxisLabelFormatSpecifiers = new object[] { numberFormatSpecifier6 };

        };
    }

    private HighestGrossingMovies _highestGrossingMovies = null;
    public HighestGrossingMovies HighestGrossingMovies
    {
        get
        {
            if (_highestGrossingMovies == null)
            {
                _highestGrossingMovies = new HighestGrossingMovies();
            }
            return _highestGrossingMovies;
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
                DataLegendDescriptionModule.Register(context);
                CategoryChartDescriptionModule.Register(context);
                NumberFormatSpecifierDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
