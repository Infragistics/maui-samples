// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.AxisRange;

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
using Infragistics.Maui.Controls;
using System;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "0", "10", "20", "30", "40", "50", "60", "70", "80", "90", "100" };
    public string[] dropDownValues1 { get; } = new string[] { "0", "10", "20", "30", "40", "50", "60", "70", "80", "90", "100" };
    public string[] dropDownNames2 { get; } = new string[] { "100", "110", "120", "130", "140", "150", "160", "170", "180", "190", "200" };
    public string[] dropDownValues2 { get; } = new string[] { "100", "110", "120", "130", "140", "150", "160", "170", "180", "190", "200" };
    public string[] includedProperties1 { get; } = new string[] { "Year", "Europe", "China", "America" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            YAxisMinimumValue.DropDownNames = this.dropDownNames1;
            YAxisMinimumValue.DropDownValues = this.dropDownValues1;
            YAxisMaximumValue.DropDownNames = this.dropDownNames2;
            YAxisMaximumValue.DropDownValues = this.dropDownValues2;
            chart.ItemsSource = this.CountryRenewableElectricity;
            chart.IncludedProperties = this.includedProperties1;
            chart.Legend = this.legend;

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
                LegendDescriptionModule.Register(context);
                CategoryChartDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeUpdateYAxisMinimumValue(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var yAxisMinimumVal = args.NewValue;
        var chart = this.chart;
        chart.YAxisMinimumValue = Convert.ToDouble(yAxisMinimumVal);
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeUpdateYAxisMaximumValue(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var yAxisMaximumVal = args.NewValue;
        var chart = this.chart;
        chart.YAxisMaximumValue = Convert.ToDouble(yAxisMaximumVal);
    }
}
