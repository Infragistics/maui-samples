// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.ColumnSorting;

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
    public string[] dropDownNames1 { get; } = new string[] { "SortByMultipleColumns", "SortByMultipleColumnsTriState", "SortByOneColumnOnly", "SortByOneColumnOnlyTriState" };
    public string[] dropDownValues1 { get; } = new string[] { "SortByMultipleColumns", "SortByMultipleColumnsTriState", "SortByOneColumnOnly", "SortByOneColumnOnlyTriState" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            PropertyEditor.ComponentRenderer = this.Renderer;
            PropertyEditor.Target = this.grid;
            HeaderClickActionEditor.DropDownNames = this.dropDownNames1;
            HeaderClickActionEditor.DropDownValues = this.dropDownValues1;
            grid.ItemsSource = this.RealEstateData;

        };
    }

    private RealEstateData _realEstateData = null;
    public RealEstateData RealEstateData
    {
        get
        {
            if (_realEstateData == null)
            {
                _realEstateData = new RealEstateData();
            }
            return _realEstateData;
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
