// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.PieChart.Animation;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Charts;
using Infragistics.Maui.Controls.Layouts;
using System;
using System.Diagnostics;
using Microsoft.Maui.Dispatching;
using Infragistics.Portable;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            chart.ItemsSource = this.EnergyMarketShare;

            this.PieChartAnimationOnViewInit();
        };
    }

    private EnergyMarketShare _energyMarketShare = null;
    public EnergyMarketShare EnergyMarketShare
    {
        get
        {
            if (_energyMarketShare == null)
            {
                _energyMarketShare = new EnergyMarketShare();
            }
            return _energyMarketShare;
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
                PieChartDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: System.Action
    public void PieChartAnimationOnViewInit()
    {
        PieChartAnimation.Start(this.chart);
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonPieChartAnimation(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        PieChartAnimation.Toggle(this.chart);
    }
}

// The animation is the pie growing from nothing to full size while it turns once, stepped by a
// timer. It lives here rather than in either entry point because both of them drive the same
// animation: the sample starts it once when the view is ready, and the button stops and restarts
// it. Two items each holding their own timer would leave the button unable to stop the one that
// started on load.
//
// The chart is handed in rather than looked up here. Asking for a description resolves, where the
// sample is generated, to the field the component was assigned to -- which only means anything
// inside the component's own instance, so the entry points do the asking and pass the answer on.
public static class PieChartAnimation
{
    // The original 360 updates at 15ms describe a 5.4-second animation.
    private const double DurationMilliseconds = 5400;
    private static XamPieChart chart;
    // The dispatcher timer driving the ticks; null while none is scheduled.
    private static IDispatcherTimer timer;

    public static bool Running
    {
        get { return timer != null; }
    }

    public static void Toggle(XamPieChart target)
    {
        if (Running)
        {
            Stop();
        }
        else
        {
            Start(target);
        }
    }

    public static void Start(XamPieChart target)
    {
        Stop();
        chart = target;
        // Leaving the sample stops the animation, so the timer does not outlive the chart.
        chart.Unloaded += Chart_Unloaded;
        chart.StartAngle = 0;
        chart.RadiusFactor = 0.1;
        var started = Stopwatch.StartNew();
        timer = chart.Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(15);
        timer.Tick += (s, e) => Tick(started.Elapsed.TotalMilliseconds);
        timer.Start();
    }

    public static void Stop()
    {
        if (timer != null)
        {
            timer.Stop();
            timer = null;
        }
        if (chart != null)
        {
            chart.Unloaded -= Chart_Unloaded;
        }
    }

    private static void Chart_Unloaded(object sender, EventArgs e)
    {
        Stop();
        chart = null;
    }

    private static void Tick(double elapsedMilliseconds)
    {
        if (chart == null)
        {
            return;
        }
        // Timer callbacks can arrive less often than requested under rendering load.
        var progress = Math.Min(1.0, elapsedMilliseconds / DurationMilliseconds);
        chart.RadiusFactor = 0.1 + 0.9 * progress;
        chart.StartAngle = 360 * progress;
        if (progress >= 1.0)
        {
            Stop();
        }
    }
}
