// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.SeriesValueOverlay;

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
            xAxis.ItemsSource = this.ValueOverlayData;
            series1.XAxis = this.xAxis;
            series1.YAxis = this.yAxis;
            series1.ItemsSource = this.ValueOverlayData;
            overlay1.Axis = this.yAxis;
            overlay2.Axis = this.yAxis;
            overlay3.Axis = this.yAxis;
            overlay4.Axis = this.yAxis;
            overlay5.Axis = this.yAxis;
            overlay6.Axis = this.yAxis;
            overlay7.Axis = this.yAxis;

        };
    }

    private ValueOverlayData _valueOverlayData = null;
    public ValueOverlayData ValueOverlayData
    {
        get
        {
            if (_valueOverlayData == null)
            {
                _valueOverlayData = new ValueOverlayData();
            }
            return _valueOverlayData;
        }
    }

}
