// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.RadialPieProportionalCategoryAngleAxis;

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
            angleAxis.ItemsSource = this.RadialProportionalData;
            RadialPieSeries1.ItemsSource = this.RadialProportionalData;
            RadialPieSeries1.AngleAxis = this.angleAxis;
            RadialPieSeries1.ValueAxis = this.radiusAxis;

        };
    }

    private RadialProportionalData _radialProportionalData = null;
    public RadialProportionalData RadialProportionalData
    {
        get
        {
            if (_radialProportionalData == null)
            {
                _radialProportionalData = new RadialProportionalData();
            }
            return _radialProportionalData;
        }
    }

}
