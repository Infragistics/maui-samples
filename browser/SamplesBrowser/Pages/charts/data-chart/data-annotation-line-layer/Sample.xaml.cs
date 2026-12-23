// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.DataAnnotationLineLayer;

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
            xAxis.ItemsSource = this.StockTesla;
            series1.XAxis = this.xAxis;
            series1.YAxis = this.yAxisLeft;
            series1.ItemsSource = this.StockTesla;
            Tooltip.IncludedColumns = this.includedColumns1;
            LineLayer52WeekRange.ItemsSource = this.AnnotationLineData1;
            LineLayer52WeekRange.TargetAxis = this.yAxisRight;
            LineLayerGrowthAndDecline.ItemsSource = this.AnnotationLineData2;
            LineLayerGrowthAndDecline.TargetAxis = this.xAxis;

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

    private AnnotationLineData1 _annotationLineData1 = null;
    public AnnotationLineData1 AnnotationLineData1
    {
        get
        {
            if (_annotationLineData1 == null)
            {
                _annotationLineData1 = new AnnotationLineData1();
            }
            return _annotationLineData1;
        }
    }

    private AnnotationLineData2 _annotationLineData2 = null;
    public AnnotationLineData2 AnnotationLineData2
    {
        get
        {
            if (_annotationLineData2 == null)
            {
                _annotationLineData2 = new AnnotationLineData2();
            }
            return _annotationLineData2;
        }
    }

}
