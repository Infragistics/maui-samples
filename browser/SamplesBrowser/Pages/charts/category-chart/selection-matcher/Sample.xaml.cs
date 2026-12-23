// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.SelectionMatcher;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
using System.Collections;
using System.Threading;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            chart.Legend = this.legend;
            chart.ItemsSource = this.EnergyRenewableConsumption;

            this.SelectionMatcherOnViewInit();
        };
    }

    private EnergyRenewableConsumption _energyRenewableConsumption = null;
    public EnergyRenewableConsumption EnergyRenewableConsumption
    {
        get
        {
            if (_energyRenewableConsumption == null)
            {
                _energyRenewableConsumption = new EnergyRenewableConsumption();
            }
            return _energyRenewableConsumption;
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
                LegendDescriptionModule.Register(context);
                CategoryChartDescriptionModule.Register(context);
                DataChartAnnotationDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
                DataChartCoreDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: System.Action
    public void SelectionMatcherOnViewInit()
    {
    	AddSelection();
    }

    private void AddSelection()
    {
    	// Shared by the category chart and data chart samples, which bind the same data.
    	var content = ((object)this.chart);
    	var data = this.EnergyRenewableConsumption;
    	ChartSelectedItemCollection selectedItems;
    	if (content is XamCategoryChart categoryChart)
    	{
    		selectedItems = categoryChart.SelectedSeriesItems;
    	}
    	else
    	{
    		selectedItems = ((XamDataChart)content).SelectedSeriesItems;
    	}

    	ChartSelection selection = new ChartSelection();
    	selection.Item = data[1];
    	SeriesMatcher matcher = new SeriesMatcher();
    	matcher.MemberPath = "Hydro";
    	matcher.MemberPathType = "ValueMemberPath";
    	selection.Matcher = matcher;

    	selectedItems.Add(selection);

    	SeriesMatcher matcher2 = new SeriesMatcher();
    	ChartSelection selection2 = new ChartSelection();
    	selection2.Item = data[2];
    	matcher2.MemberPath = "Wind";
    	matcher2.MemberPathType = "ValueMemberPath";

    	selection2.Matcher = matcher2;

    	selectedItems.Add(selection2);
    }
}
