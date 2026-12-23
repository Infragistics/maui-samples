// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Gauges.BulletGraph.Animation;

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
                BulletGraphDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void BulletGraphAnimateToGauge1(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var gauge = this.gauge;
        if (gauge == null) return;

        gauge.TransitionDuration = 1000;
        gauge.MinimumValue = 0;
        gauge.MaximumValue = 80;
        gauge.Value = 70;
        gauge.Interval = 20;
        gauge.LabelInterval = 10;
        gauge.LabelExtent = 0.02;
        gauge.ValueInnerExtent = 0.5;
        gauge.ValueOuterExtent = 0.7;
        gauge.ValueBrush = new SolidColorBrush(Colors.Black);
        gauge.TargetValueBrush = new SolidColorBrush(Colors.Black);
        gauge.TargetValueBreadth = 10;
        gauge.TargetValue = 60;
        gauge.MinorTickCount = 5;
        gauge.MinorTickEndExtent = 0.10;
        gauge.MinorTickStartExtent = 0.20;
        gauge.TickStartExtent = 0.20;
        gauge.TickEndExtent = 0.05;
        gauge.TickStrokeThickness = 2;
        gauge.ScaleBackgroundBrush = new SolidColorBrush(Color.FromRgba(0xDB, 0xDB, 0xDB, 0xFF));
        gauge.ScaleBackgroundOutline = new SolidColorBrush(Colors.Gray);
        gauge.ScaleStartExtent = 0.05;
        gauge.ScaleEndExtent = 0.95;
        gauge.ScaleBackgroundThickness = 0;
        gauge.BackingBrush = new SolidColorBrush(Color.FromRgba(0xF7, 0xF7, 0xF7, 0xFF));
        gauge.BackingOutline = new SolidColorBrush(Color.FromRgba(0xD1, 0xD1, 0xD1, 0xFF));
        gauge.BackingStrokeThickness = 0;

        gauge.Ranges.Clear();
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 0,  EndValue = 40, Brush = new SolidColorBrush(Color.FromRgba(0xA4, 0xBD, 0x29, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0xA4, 0xBD, 0x29, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 40, EndValue = 80, Brush = new SolidColorBrush(Color.FromRgba(0xF8, 0x62, 0x32, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0xF8, 0x62, 0x32, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void BulletGraphAnimateToGauge2(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var gauge = this.gauge;
        if (gauge == null) return;

        gauge.TransitionDuration = 1000;
        gauge.MinimumValue = 100;
        gauge.MaximumValue = 200;
        gauge.Value = 120;
        gauge.Interval = 10;
        gauge.LabelInterval = 10;
        gauge.LabelExtent = 0.02;
        gauge.ValueInnerExtent = 0.5;
        gauge.ValueOuterExtent = 0.7;
        gauge.ValueBrush = new SolidColorBrush(Colors.Black);
        gauge.TargetValueBrush = new SolidColorBrush(Colors.Black);
        gauge.TargetValueBreadth = 10;
        gauge.TargetValue = 180;
        gauge.MinorTickCount = 5;
        gauge.MinorTickEndExtent = 0.10;
        gauge.MinorTickStartExtent = 0.20;
        gauge.TickStartExtent = 0.20;
        gauge.TickEndExtent = 0.05;
        gauge.TickStrokeThickness = 2;
        gauge.ScaleBackgroundBrush = new SolidColorBrush(Color.FromRgba(0xDB, 0xDB, 0xDB, 0xFF));
        gauge.ScaleBackgroundOutline = new SolidColorBrush(Colors.Gray);
        gauge.ScaleStartExtent = 0.05;
        gauge.ScaleEndExtent = 0.95;
        gauge.ScaleBackgroundThickness = 0;
        gauge.BackingBrush = new SolidColorBrush(Color.FromRgba(0xF7, 0xF7, 0xF7, 0xFF));
        gauge.BackingOutline = new SolidColorBrush(Color.FromRgba(0xD1, 0xD1, 0xD1, 0xFF));
        gauge.BackingStrokeThickness = 0;

        gauge.Ranges.Clear();
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 100, EndValue = 150, Brush = new SolidColorBrush(Color.FromRgba(0x00, 0x78, 0xC8, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0x00, 0x78, 0xC8, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 150, EndValue = 175, Brush = new SolidColorBrush(Color.FromRgba(0x21, 0xA7, 0xFF, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0x21, 0xA7, 0xFF, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 175, EndValue = 200, Brush = new SolidColorBrush(Color.FromRgba(0x4F, 0xB9, 0xFF, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0x4F, 0xB9, 0xFF, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void BulletGraphAnimateToGauge3(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var gauge = this.gauge;
        if (gauge == null) return;

        gauge.TransitionDuration = 1000;
        gauge.MinimumValue = 0;
        gauge.MaximumValue = 120;
        gauge.Value = 70;
        gauge.Interval = 10;
        gauge.LabelInterval = 10;
        gauge.LabelExtent = 0.02;
        gauge.ValueInnerExtent = 0.5;
        gauge.ValueOuterExtent = 0.7;
        gauge.ValueBrush = new SolidColorBrush(Colors.Black);
        gauge.TargetValueBrush = new SolidColorBrush(Colors.Black);
        gauge.TargetValueBreadth = 10;
        gauge.TargetValue = 90;
        gauge.MinorTickCount = 5;
        gauge.MinorTickEndExtent = 0.10;
        gauge.MinorTickStartExtent = 0.20;
        gauge.TickStartExtent = 0.20;
        gauge.TickEndExtent = 0.05;
        gauge.TickStrokeThickness = 2;
        gauge.ScaleBackgroundBrush = new SolidColorBrush(Color.FromRgba(0xDB, 0xDB, 0xDB, 0xFF));
        gauge.ScaleBackgroundOutline = new SolidColorBrush(Colors.Gray);
        gauge.ScaleStartExtent = 0.05;
        gauge.ScaleEndExtent = 0.95;
        gauge.ScaleBackgroundThickness = 0;
        gauge.BackingBrush = new SolidColorBrush(Color.FromRgba(0xF7, 0xF7, 0xF7, 0xFF));
        gauge.BackingOutline = new SolidColorBrush(Color.FromRgba(0xD1, 0xD1, 0xD1, 0xFF));
        gauge.BackingStrokeThickness = 0;

        gauge.Ranges.Clear();
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 0,  EndValue = 40,  Brush = new SolidColorBrush(Color.FromRgba(0xFF, 0x98, 0x00, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0xFF, 0x98, 0x00, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 40, EndValue = 80,  Brush = new SolidColorBrush(Color.FromRgba(0xF9, 0x62, 0x32, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0xF9, 0x62, 0x32, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
        gauge.Ranges.Add(new LinearGraphRange { StartValue = 80, EndValue = 120, Brush = new SolidColorBrush(Color.FromRgba(0xC6, 0x28, 0x28, 0xFF)), Outline = new SolidColorBrush(Color.FromRgba(0xC6, 0x28, 0x28, 0xFF)), InnerStartExtent = 0.2, InnerEndExtent = 0.2, OuterStartExtent = 0.95, OuterEndExtent = 0.95 });
    }
}
