// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.Toolbar.LayoutActionsForDataChart;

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
            LineSeries2.XAxis = this.xAxis;
            LineSeries2.YAxis = this.yAxis;
            LineSeries2.ItemsSource = this.CountryRenewableElectricity;
            LineSeries3.XAxis = this.xAxis;
            LineSeries3.YAxis = this.yAxis;
            LineSeries3.ItemsSource = this.CountryRenewableElectricity;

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
    public void ToolbarToggleAnnotations(object sender, ToolCommandEventArgs e)
    {
    	var target = (XamDataChart)((Toolbar)sender).Target;
    	bool enable = false;
        switch (e.Command.CommandId)
    	{
    		case "EnableTooltips":
    			enable = (bool)e.Command.ArgumentsList[0].Value;
    			if (enable)
    			{
    				target.Series.Add(new DataToolTipLayer());
    			}
    			else
    			{
    				Series toRemove = null;
    				foreach (var s in target.Series)
    				{
    					if (s is DataToolTipLayer)
    					{
    						toRemove = s;
    					}
    				}
    				if (toRemove != null)
    				{
    					target.Series.Remove(toRemove);
    				}
    			}
    			break;
    		case "EnableCrosshairs":
    			enable = (bool)e.Command.ArgumentsList[0].Value;
    			if (enable)
    			{
    				target.Series.Add(new CrosshairLayer());
    			}
    			else
    			{
    				Series toRemove = null;
    				foreach (var s in target.Series)
    				{
    					if (s is CrosshairLayer)
    					{
    						toRemove = s;
    					}
    				}
    				if (toRemove != null)
    				{
    					target.Series.Remove(toRemove);
    				}
    			}
    			break;
    		case "EnableFinalValues":
    			enable = (bool)e.Command.ArgumentsList[0].Value;
    			if (enable)
    			{
    				target.Series.Add(new FinalValueLayer());
    			}
    			else
    			{
    				Series toRemove = null;
    				foreach (var s in target.Series)
    				{
    					if (s is FinalValueLayer)
    					{
    						toRemove = s;
    					}
    				}
    				if (toRemove != null)
    				{
    					target.Series.Remove(toRemove);
    				}
    			}
    			break;
    	}
    }
}
