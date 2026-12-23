// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.ColumnSummaries;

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


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Root", "Groups", "Both", "None" };
    public string[] dropDownValues1 { get; } = new string[] { "Root", "Groups", "Both", "None" };
    public string[] dropDownNames2 { get; } = new string[] { "List", "Cells", "RowTop", "RowBottom", "None" };
    public string[] dropDownValues2 { get; } = new string[] { "List", "Cells", "RowTop", "RowBottom", "None" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            PropertyEditor.ComponentRenderer = this.Renderer;
            PropertyEditor.Target = this.grid;
            SummaryScopeEditor.DropDownNames = this.dropDownNames1;
            SummaryScopeEditor.DropDownValues = this.dropDownValues1;
            GroupSummaryDisplayModeEditor.DropDownNames = this.dropDownNames2;
            GroupSummaryDisplayModeEditor.DropDownValues = this.dropDownValues2;
            grid.ItemsSource = this.ProductOrders;

        };
    }

    private ProductOrders _productOrders = null;
    public ProductOrders ProductOrders
    {
        get
        {
            if (_productOrders == null)
            {
                _productOrders = new ProductOrders();
            }
            return _productOrders;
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

}
