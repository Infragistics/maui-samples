// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.TooltipTemplate;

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
    // One label carries every line, the first of them in bold, bound to the hovered item.
    public DataTemplate CategoryChartTooltipTemplate = new DataTemplate(() =>
    {
        var text = new FormattedString();
        var franchise = new Span() { FontAttributes = FontAttributes.Bold };
        franchise.SetBinding(Span.TextProperty, new Binding("Item.Franchise", stringFormat: "Franchise: {0}"));
        text.Spans.Add(franchise);
        var revenue = new Span();
        revenue.SetBinding(Span.TextProperty, new Binding("Item.TotalRevenue", stringFormat: "\nRevenue of All Movies: {0}"));
        text.Spans.Add(revenue);
        var highest = new Span();
        highest.SetBinding(Span.TextProperty, new Binding("Item.HighestGrossing", stringFormat: "\nHighest Grossing Movie: ${0}"));
        text.Spans.Add(highest);
        return new Label() { Padding = new Microsoft.Maui.Thickness(5), FormattedText = text };
    });

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            chart.ItemsSource = this.MovieFranchiseRevenue;
            chart.ToolTipTemplate = this.CategoryChartTooltipTemplate;

        };
    }

    private MovieFranchiseRevenue _movieFranchiseRevenue = null;
    public MovieFranchiseRevenue MovieFranchiseRevenue
    {
        get
        {
            if (_movieFranchiseRevenue == null)
            {
                _movieFranchiseRevenue = new MovieFranchiseRevenue();
            }
            return _movieFranchiseRevenue;
        }
    }

}
