// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.ColumnFilterOperands;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls.Grids;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            grid.ItemsSource = this.EmployeesSalesData;

            this.DataGridRegisterCountryFilterOnViewInit();
            this.DataGridRegisterCustomAgeFilterOnViewInit();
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

    //Maui: System.Action
    public void DataGridRegisterCountryFilterOnViewInit()
    {
        var grid = this.grid;
        var operand = new FilterOperand
        {
            EditorType = EditorType.Text,
            DisplayName = "(Custom) In Code Filter"
        };
        operand.FilterRequested += OnFilter;
        grid.ActualColumns[0].FilterOperands.Add(operand);
    }

    private void OnFilter(object sender, GridCustomFilterRequestedEventArgs args)
    {
        var prop = args.FilterFactory.Property(args.Column.Field);
        args.Expression = prop.IsEqualTo("France");
    }

    //Maui: System.Action
    public void DataGridRegisterCustomAgeFilterOnViewInit()
    {
        var grid = this.grid;
        grid.ActualColumns[1].FilterOperands.Add(new CustomAgeFilter());
        var salesFilter = new FilterOperand {
            EditorType = EditorType.Numeric,
            IsInputRequired = false,
            DisplayName = "(Custom) In-Line Filter"
        };
        salesFilter.FilterRequested += (sender, args) => {
            args.Expression = args.FilterFactory.Property("Sales").IsLessThanOrEqualTo(300000);
        };
        grid.ActualColumns[2].FilterOperands.Add(salesFilter);
    }

    public class CustomAgeFilter : FilterOperand
    {
        public CustomAgeFilter()
        {
            DisplayName = "Filter As Class";
            IsInputRequired = false;
            EditorType = EditorType.Numeric;
            FilterRequested += OnFilter;
        }

        private void OnFilter(object sender, GridCustomFilterRequestedEventArgs args)
        {
            var prop = args.FilterFactory.Property(args.Column.Field);
            args.Expression = prop.IsEqualTo(30);
        }
    }
}
