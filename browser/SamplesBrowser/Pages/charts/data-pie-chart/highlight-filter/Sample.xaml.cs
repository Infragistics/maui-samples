// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataPieChart.HighlightFilter;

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
            chart.ItemsSource = this.OnlineTrafficHighlightTotals;
            chart.HighlightedItemsSource = this.OnlineTrafficHighlightDesktopOnly;

        };
    }

    private OnlineTrafficHighlightTotals _onlineTrafficHighlightTotals = null;
    public OnlineTrafficHighlightTotals OnlineTrafficHighlightTotals
    {
        get
        {
            if (_onlineTrafficHighlightTotals == null)
            {
                _onlineTrafficHighlightTotals = new OnlineTrafficHighlightTotals();
            }
            return _onlineTrafficHighlightTotals;
        }
    }

    private OnlineTrafficHighlightDesktopOnly _onlineTrafficHighlightDesktopOnly = null;
    public OnlineTrafficHighlightDesktopOnly OnlineTrafficHighlightDesktopOnly
    {
        get
        {
            if (_onlineTrafficHighlightDesktopOnly == null)
            {
                _onlineTrafficHighlightDesktopOnly = new OnlineTrafficHighlightDesktopOnly();
            }
            return _onlineTrafficHighlightDesktopOnly;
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
                DataPieChartDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

}
