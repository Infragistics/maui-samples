// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.CellEditing;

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
using Infragistics.Core.Controls.DataSource.Transactions;
using Microsoft.Maui.Controls;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "None", "Cell", "CellBatch", "Row" };
    public string[] dropDownValues1 { get; } = new string[] { "None", "Cell", "CellBatch", "Row" };
    public string[] dropDownNames2 { get; } = new string[] { "SingleClick", "DoubleClick" };
    public string[] dropDownValues2 { get; } = new string[] { "SingleClick", "DoubleClick" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            PropertyEditor.ComponentRenderer = this.Renderer;
            PropertyEditor.Target = this.grid;
            EditModeEditor.DropDownNames = this.dropDownNames1;
            EditModeEditor.DropDownValues = this.dropDownValues1;
            EditModeClickActionEditor.DropDownNames = this.dropDownNames2;
            EditModeClickActionEditor.DropDownValues = this.dropDownValues2;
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

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridCommitEdits(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = this.grid;
        grid.CommitEdits();
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridUndoEdit(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = this.grid;
        grid.Undo();
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridRedoEdit(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = this.grid;
        grid.Redo();
    }

    /// <summary>A cell left empty is refused with a message; anything else is taken.</summary>
    //Maui: Infragistics.Maui.Controls.Grids.GridCellValueChanging
    public void DataGridValidateCellEdit(object sender, GridCellValueChangingEventArgs args)
    {
        var grid = this.grid;
        // NewValue is typed as object here, where the web platforms hand back the edited text
        if (args.NewValue as string == "")
        {
            grid.SetEditError(args.EditID, "Error, cell is empty");
            grid.RejectEdit(args.EditID);
        }
        else
        {
            grid.AcceptEdit(args.EditID);
        }
    }

    /// <summary>Only an update is committed; anything else the grid proposes is refused.</summary>
    //Maui: Infragistics.Maui.Controls.Grids.GridDataCommittingEventHandler
    public void DataGridCommitUpdatesOnly(object sender, GridDataCommittingEventArgs args)
    {
        var grid = this.grid;
        if (args.Changes[0].TransactionType == TransactionType.Update)
        {
            grid.AcceptCommit(args.CommitID);
        }
        else
        {
            grid.RejectCommit(args.CommitID);
        }
    }

    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridDeleteRowButtonTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var button = content.Content as Microsoft.Maui.Controls.Button;
        if (button == null)
        {
            button = new Microsoft.Maui.Controls.Button { Text = "Delete" };
            button.Clicked += (s, e) =>
            {
                var grid = this.grid;
                var row = ((Microsoft.Maui.Controls.Button)s).CommandParameter;
                if (row != null)
                {
                    grid.RemoveItem(row);
                }
            };
            content.Content = button;
        }

        button.IsEnabled = !args.CellInfo.IsDeleted;
        // The row the button deletes, as the XAML heads keep it in the button's Tag.
        button.CommandParameter = args.CellInfo.RowItem;
    }
}
