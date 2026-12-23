// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.ChartSynchronization;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            xAxis1.ItemsSource = this.StockGoogle;
            series1.XAxis = this.xAxis1;
            series1.YAxis = this.yAxis1;
            series1.ItemsSource = this.StockGoogle;
            xAxis2.ItemsSource = this.StockAmazon;
            series2.XAxis = this.xAxis2;
            series2.YAxis = this.yAxis2;
            series2.ItemsSource = this.StockAmazon;

        };
    }

    private StockGoogle _stockGoogle = null;
    public StockGoogle StockGoogle
    {
        get
        {
            if (_stockGoogle == null)
            {
                _stockGoogle = new StockGoogle();
            }
            return _stockGoogle;
        }
    }

    private StockAmazon _stockAmazon = null;
    public StockAmazon StockAmazon
    {
        get
        {
            if (_stockAmazon == null)
            {
                _stockAmazon = new StockAmazon();
            }
            return _stockAmazon;
        }
    }

}
