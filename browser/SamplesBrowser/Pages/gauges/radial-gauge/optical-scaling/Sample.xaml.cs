// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Gauges.RadialGauge.OpticalScaling;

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
using Infragistics.Maui.Controls.Gauges;
using System;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            PropertyEditor.ComponentRenderer = this.Renderer;
            PropertyEditor.Target = this.gauge;

        };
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
                RadialGaugeDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void RadialGaugeToggleOpticalScaling(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var gauge = this.gauge;
        if (gauge == null) return;
        gauge.OpticalScalingEnabled = args.NewValue is bool b && b;
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void RadialGaugeSetSize(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var gauge = this.gauge;
        if (gauge == null) return;
        var size = Convert.ToDouble(args.NewValue) * 5;
        // A MAUI view's Width/Height are its laid-out size; the size it asks for is the request.
        gauge.WidthRequest = size;
        gauge.HeightRequest = size;
    }
}
