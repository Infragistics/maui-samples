// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.ColumnFilterExpressions;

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
using Infragistics.Maui.Controls.Grids;
using Infragistics.Core.Controls.DataSource;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Name", "Street", "City", "Country" };
    public string[] dropDownValues1 { get; } = new string[] { "Name", "Street", "City", "Country" };
    public string[] dropDownNames2 { get; } = new string[] { "Contains", "StartsWith", "EndsWith" };
    public string[] dropDownValues2 { get; } = new string[] { "Contains", "StartsWith", "EndsWith" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            PropertyEditor.ComponentRenderer = this.Renderer;
            PropertyEditor.Target = this.grid;
            FilterColumnEditor.DropDownNames = this.dropDownNames1;
            FilterColumnEditor.DropDownValues = this.dropDownValues1;
            FilterModeEditor.DropDownNames = this.dropDownNames2;
            FilterModeEditor.DropDownValues = this.dropDownValues2;
            grid.ItemsSource = this.EmployeesSalesData;

        };
    }

    private EmployeesSalesData _employeesSalesData = null;
    public EmployeesSalesData EmployeesSalesData
    {
        get
        {
            if (_employeesSalesData == null)
            {
                _employeesSalesData = new EmployeesSalesData();
            }
            return _employeesSalesData;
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
                DataGridDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void DataGridApplyFilterExpressions(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var factory = new FilterFactory();
        var grid = this.grid;
        var columnEditor = this.FilterColumnEditor;
        var modeEditor = this.FilterModeEditor;
        var textEditor = this.FilterTextEditor;

        var filterColumn = columnEditor.PrimitiveValue as string;
        var filterMode = modeEditor.PrimitiveValue as string;
        var filterText = (textEditor.PrimitiveValue as string) ?? "";

        grid.FilterExpressions.Clear();
        if (filterText == "")
        {
            return;
        }

        var expression = filterText.ToUpper();
        var column = factory.Property(filterColumn).ToUpper();

        FilterExpression filter;
        switch (filterMode)
        {
            case "Contains":   filter = column.Contains(expression);   break;
            case "StartsWith": filter = column.StartsWith(expression); break;
            case "EndsWith":   filter = column.EndsWith(expression);   break;
            default:           filter = column.Contains(expression);   break;
        }

        grid.FilterExpressions.Add(filter);
    }
}
