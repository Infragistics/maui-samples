// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.ChartNavigation;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Alt", "Control", "Shift", "Windows", "Apple", "None" };
    public string[] dropDownValues1 { get; } = new string[] { "Alt", "Control", "Shift", "Windows", "Apple", "None" };
    public string[] dropDownNames2 { get; } = new string[] { "Alt", "Control", "Shift", "Windows", "Apple", "None" };
    public string[] dropDownValues2 { get; } = new string[] { "Alt", "Control", "Shift", "Windows", "Apple", "None" };
    public string[] dropDownNames3 { get; } = new string[] { "DragZoom", "DragPan", "None" };
    public string[] dropDownValues3 { get; } = new string[] { "DragZoom", "DragPan", "None" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            PanModifier.DropDownNames = this.dropDownNames1;
            PanModifier.DropDownValues = this.dropDownValues1;
            DragModifier.DropDownNames = this.dropDownNames2;
            DragModifier.DropDownValues = this.dropDownValues2;
            DefaultInteraction.DropDownNames = this.dropDownNames3;
            DefaultInteraction.DropDownValues = this.dropDownValues3;
            xAxis.ItemsSource = this.StockTesla;
            priceSeries.XAxis = this.xAxis;
            priceSeries.YAxis = this.yAxis;
            priceSeries.ItemsSource = this.StockTesla;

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
                DataChartCoreDescriptionModule.Register(context);
                DataChartCategoryDescriptionModule.Register(context);
                DataChartCategoryCoreDescriptionModule.Register(context);
                DataChartFinancialCoreDescriptionModule.Register(context);
                DataChartFinancialDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartPanUp(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        // The window's position is read-only here, so the window rectangle it is a shortcut to is
        // what moves. Taken as it stands rather than named, since the type it is differs by platform.
        var rect = chart.ActualWindowRect;
        rect.Y -= 0.05;
        chart.WindowRect = rect;
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartPanDown(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        // The window's position is read-only here, so the window rectangle it is a shortcut to is
        // what moves. Taken as it stands rather than named, since the type it is differs by platform.
        var rect = chart.ActualWindowRect;
        rect.Y += 0.05;
        chart.WindowRect = rect;
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartPanLeft(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        // The window's position is read-only here, so the window rectangle it is a shortcut to is
        // what moves. Taken as it stands rather than named, since the type it is differs by platform.
        var rect = chart.ActualWindowRect;
        rect.X -= 0.05;
        chart.WindowRect = rect;
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartPanRight(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        // The window's position is read-only here, so the window rectangle it is a shortcut to is
        // what moves. Taken as it stands rather than named, since the type it is differs by platform.
        var rect = chart.ActualWindowRect;
        rect.X += 0.05;
        chart.WindowRect = rect;
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartZoomIn(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        chart.ZoomIn(0.05);
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartZoomOut(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        chart.ZoomOut(0.05);
    }
}
