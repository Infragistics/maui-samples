// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.DataAnnotationStripLayer;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls.Charts;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] includedColumns1 { get; } = new string[] { "High", "Low", "Open", "Close" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            xAxisBottom.ItemsSource = this.StockTesla;
            xAxisTop.ItemsSource = this.StockTesla;
            series1.XAxis = this.xAxisBottom;
            series1.YAxis = this.yAxisLeft;
            series1.ItemsSource = this.StockTesla;
            Tooltip.IncludedColumns = this.includedColumns1;
            StripLayer.ItemsSource = this.AnnotationStripData;
            StripLayer.TargetAxis = this.xAxisTop;

        };
    }

    private StockTesla _stockTesla = null;
    public StockTesla StockTesla
    {
        get
        {
            if (_stockTesla == null)
            {
                _stockTesla = new StockTesla();
            }
            return _stockTesla;
        }
    }

    private AnnotationStripData _annotationStripData = null;
    public AnnotationStripData AnnotationStripData
    {
        get
        {
            if (_annotationStripData == null)
            {
                _annotationStripData = new AnnotationStripData();
            }
            return _annotationStripData;
        }
    }

}
