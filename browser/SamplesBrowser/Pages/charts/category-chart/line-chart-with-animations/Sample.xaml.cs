// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.LineChartWithAnimations;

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
    public string[] dropDownNames1 { get; } = new string[] { "Auto", "AccordionFromBottom", "AccordionFromCategoryAxisMaximum", "AccordionFromCategoryAxisMinimum", "AccordionFromLeft", "AccordionFromRight", "AccordionFromTop", "AccordionFromValueAxisMaximum", "AccordionFromValueAxisMinimum", "Expand", "FromZero", "SweepFromBottom", "SweepFromCategoryAxisMaximum", "SweepFromCategoryAxisMinimum", "SweepFromCenter", "SweepFromLeft", "SweepFromRight", "SweepFromTop", "SweepFromValueAxisMaximum", "SweepFromValueAxisMinimum" };
    public string[] dropDownValues1 { get; } = new string[] { "Auto", "AccordionFromBottom", "AccordionFromCategoryAxisMaximum", "AccordionFromCategoryAxisMinimum", "AccordionFromLeft", "AccordionFromRight", "AccordionFromTop", "AccordionFromValueAxisMaximum", "AccordionFromValueAxisMinimum", "Expand", "FromZero", "SweepFromBottom", "SweepFromCategoryAxisMaximum", "SweepFromCategoryAxisMinimum", "SweepFromCenter", "SweepFromLeft", "SweepFromRight", "SweepFromTop", "SweepFromValueAxisMaximum", "SweepFromValueAxisMinimum" };
    public string[] includedProperties1 { get; } = new string[] { "Year", "Europe", "China", "America" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            propertyEditorPanel1.ComponentRenderer = this.Renderer;
            propertyEditorPanel1.Target = this.chart;
            TransitionInMode.DropDownNames = this.dropDownNames1;
            TransitionInMode.DropDownValues = this.dropDownValues1;
            chart.ItemsSource = this.EnergyRenewableGeneration;
            chart.IncludedProperties = this.includedProperties1;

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
                CategoryChartDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeReplayTransitionInDomain(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // The editor has already written the new value onto the chart; replaying is what makes the
        // change visible, since a transition only shows while it is running.
        var chart = this.chart;
        chart.ReplayTransitionIn();
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonReplayTransitionInDomain(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = this.chart;
        chart.ReplayTransitionIn();

    }
}
