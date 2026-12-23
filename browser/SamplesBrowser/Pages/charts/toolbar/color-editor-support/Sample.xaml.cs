// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.Toolbar.ColorEditorSupport;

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
using Infragistics.Maui.Controls.Charts;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            toolbar.Target = this.chart;
            xAxis.ItemsSource = this.CountryRenewableElectricity;
            lineSeries1.XAxis = this.xAxis;
            lineSeries1.YAxis = this.yAxis;
            lineSeries1.ItemsSource = this.CountryRenewableElectricity;

        };
    }

    private CountryRenewableElectricity _countryRenewableElectricity = null;
    public CountryRenewableElectricity CountryRenewableElectricity
    {
        get
        {
            if (_countryRenewableElectricity == null)
            {
                _countryRenewableElectricity = new CountryRenewableElectricity();
            }
            return _countryRenewableElectricity;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.ToolCommandEventHandler
    public void ColorEditorToggleSeriesBrush(object sender, ToolCommandEventArgs e)
    {
    	var target = (XamDataChart)((Toolbar)sender).Target;
    	var color = e.Command.ArgumentsList[0].Value;
    	if (e.Command.CommandId == "ToggleSeriesBrush" && target.Series.Count != 0)
    	{
    		Series series = target.Series[0];
    		// The color editor's value is a MAUI Color, or a color string MAUI can parse.
    		series.Brush = new SolidColorBrush(color is Color c ? c : Color.Parse(color.ToString()));
    	}
    }
}
