// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.DataAggregations;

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
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
using System;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Country", "Product", "Month", "Year" };
    public string[] dropDownValues1 { get; } = new string[] { "Country", "Product", "Month", "Year" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            editor.ComponentRenderer = this.Renderer;
            editor.Target = this.chart;
            InitialGroups.DropDownNames = this.dropDownNames1;
            InitialGroups.DropDownValues = this.dropDownValues1;
            chart.ItemsSource = this.SalesData;

            this.PropertyEditorInitAggregationsOnViewInit();
        };
    }

    private SalesData _salesData = null;
    public SalesData SalesData
    {
        get
        {
            if (_salesData == null)
            {
                _salesData = new SalesData();
            }
            return _salesData;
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

    //Maui: System.Action
    public void PropertyEditorInitAggregationsOnViewInit()
    {
    	var editor = this.editor;

    	var initialSummariesDropdown = new PropertyEditorPropertyDescription();
    	var sortGroupsDropdown = new PropertyEditorPropertyDescription();
    	initialSummariesDropdown.Label = "Initial Summaries";
    	initialSummariesDropdown.ValueType = PropertyEditorValueType.EnumValue;
    	initialSummariesDropdown.ShouldOverrideDefaultEditor = true;
    	initialSummariesDropdown.DropDownNames = new string[] { "Sum(Sales) as Sales", "Avg(Sales) as Sales", "Min(Sales) as Sales", "Max(Sales) as Sales", "Count(Sales) as Sales" };
    	initialSummariesDropdown.DropDownValues = new string[] { "Sum(Sales) as Sales", "Avg(Sales) as Sales", "Min(Sales) as Sales", "Max(Sales) as Sales", "Count(Sales) as Sales" };
    	sortGroupsDropdown.Label = "Sort Groups";
    	sortGroupsDropdown.ValueType = PropertyEditorValueType.EnumValue;
    	sortGroupsDropdown.ShouldOverrideDefaultEditor = true;
    	sortGroupsDropdown.DropDownNames = new string[] { "Sales Asc", "Sales Desc" };
    	sortGroupsDropdown.DropDownValues = new string[] { "Sales Asc", "Sales Desc" };

    	editor.Properties.Add(initialSummariesDropdown);
    	editor.Properties.Add(sortGroupsDropdown);

    	initialSummariesDropdown.Changed += this.EditorChangeUpdateInitialSummaries;
    	sortGroupsDropdown.Changed += this.EditorChangeUpdateGroupSorts;
    }

    public void EditorChangeUpdateInitialSummaries(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
    	var chart = this.chart;
    	var intialSummaryVal = args.NewValue.ToString();
    	chart.InitialSummaries = intialSummaryVal;
    }

    public void EditorChangeUpdateGroupSorts(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
    	var chart = this.chart;
    	var groupSortsVal = args.NewValue.ToString();
    	chart.GroupSorts = groupSortsVal;
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeUpdateInitialGroups(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var chart = this.chart;
        var intialGroupVal = args.NewValue.ToString();
        chart.InitialGroups = null;
        chart.InitialGroups = intialGroupVal;
    }
}
