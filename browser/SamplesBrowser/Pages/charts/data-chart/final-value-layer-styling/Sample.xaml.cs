// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DataChart.FinalValueLayerStyling;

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
            xAxis.ItemsSource = this.EnergyRenewableGeneration;
            series1.XAxis = this.xAxis;
            series1.YAxis = this.yAxis;
            series1.ItemsSource = this.EnergyRenewableGeneration;

        };
    }

    private EnergyRenewableGeneration _energyRenewableGeneration = null;
    public EnergyRenewableGeneration EnergyRenewableGeneration
    {
        get
        {
            if (_energyRenewableGeneration == null)
            {
                _energyRenewableGeneration = new EnergyRenewableGeneration();
            }
            return _energyRenewableGeneration;
        }
    }

}
