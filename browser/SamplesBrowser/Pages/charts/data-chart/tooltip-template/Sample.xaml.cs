// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.TooltipTemplate;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls.Charts;
using Microsoft.Maui.Controls;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.
    // Every fuel is listed whichever column is hovered, so the reader sees the country's whole mix.
    // Which series is hovered is carried by the title, drawn in that series' own brush. One label
    // carries every line, bound to the hovered item.
    public DataTemplate DataChartProductionTooltipTemplate = new DataTemplate(() =>
    {
        var title = new Span() { FontAttributes = FontAttributes.Bold };
        title.SetBinding(Span.TextProperty, new Binding("Item.Country", stringFormat: "{0} Production"));
        var text = new FormattedString();
        text.Spans.Add(title);
        AddProductionLine(text, "Coal", "Item.Coal");
        AddProductionLine(text, "Hydro", "Item.Hydro");
        AddProductionLine(text, "Nuclear", "Item.Nuclear");
        AddProductionLine(text, "Gas", "Item.Gas");
        AddProductionLine(text, "Oil", "Item.Oil");

        var label = new Label() { Padding = new Microsoft.Maui.Thickness(5), FormattedText = text };
        label.BindingContextChanged += (sender, args) =>
        {
            var context = label.BindingContext as Infragistics.Maui.Controls.DataContext;
            var brush = context == null ? null : context.ActualItemBrush as Infragistics.Maui.SolidColorBrush;
            if (brush != null)
            {
                title.TextColor = brush.Color;
            }
        };
        return label;
    });

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            xAxis.ItemsSource = this.EnergyProductionByCountry;
            series1.XAxis = this.xAxis;
            series1.YAxis = this.yAxis;
            series1.ItemsSource = this.EnergyProductionByCountry;
            series1.ToolTipTemplate = this.DataChartProductionTooltipTemplate;
            series2.XAxis = this.xAxis;
            series2.YAxis = this.yAxis;
            series2.ItemsSource = this.EnergyProductionByCountry;
            series2.ToolTipTemplate = this.DataChartProductionTooltipTemplate;
            series3.XAxis = this.xAxis;
            series3.YAxis = this.yAxis;
            series3.ItemsSource = this.EnergyProductionByCountry;
            series3.ToolTipTemplate = this.DataChartProductionTooltipTemplate;
            series4.XAxis = this.xAxis;
            series4.YAxis = this.yAxis;
            series4.ItemsSource = this.EnergyProductionByCountry;
            series4.ToolTipTemplate = this.DataChartProductionTooltipTemplate;
            series5.XAxis = this.xAxis;
            series5.YAxis = this.yAxis;
            series5.ItemsSource = this.EnergyProductionByCountry;
            series5.ToolTipTemplate = this.DataChartProductionTooltipTemplate;

        };
    }

    private EnergyProductionByCountry _energyProductionByCountry = null;
    public EnergyProductionByCountry EnergyProductionByCountry
    {
        get
        {
            if (_energyProductionByCountry == null)
            {
                _energyProductionByCountry = new EnergyProductionByCountry();
            }
            return _energyProductionByCountry;
        }
    }

        private static void AddProductionLine(FormattedString text, string fuel, string path)
        {
            text.Spans.Add(new Span() { Text = "\n" + fuel + ": " });
            var value = new Span();
            value.SetBinding(Span.TextProperty, new Binding(path));
            text.Spans.Add(value);
        }
}
