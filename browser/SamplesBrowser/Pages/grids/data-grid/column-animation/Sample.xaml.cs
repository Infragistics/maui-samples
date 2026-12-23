// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.ColumnAnimation;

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
using System;
using System.Collections.Generic;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Auto", "None", "SlideFromLeft", "SlideFromRight", "SlideFromTop", "SlideFromBottom", "FadeIn", "SlideFromLeftAndFadeIn", "SlideFromRightAndFadeIn", "SlideFromTopAndFadeIn", "SlideFromBottomAndFadeIn" };
    public string[] dropDownValues1 { get; } = new string[] { "Auto", "None", "SlideFromLeft", "SlideFromRight", "SlideFromTop", "SlideFromBottom", "FadeIn", "SlideFromLeftAndFadeIn", "SlideFromRightAndFadeIn", "SlideFromTopAndFadeIn", "SlideFromBottomAndFadeIn" };
    public string[] dropDownNames2 { get; } = new string[] { "Auto", "None", "SlideToLeft", "SlideToRight", "SlideToTop", "SlideToBottom", "Crossfade", "SlideToLeftAndCrossfade", "SlideToRightAndCrossfade", "SlideToTopAndCrossfade", "SlideToBottomAndCrossfade" };
    public string[] dropDownValues2 { get; } = new string[] { "Auto", "None", "SlideToLeft", "SlideToRight", "SlideToTop", "SlideToBottom", "Crossfade", "SlideToLeftAndCrossfade", "SlideToRightAndCrossfade", "SlideToTopAndCrossfade", "SlideToBottomAndCrossfade" };
    public string[] dropDownNames3 { get; } = new string[] { "Auto", "None", "SlideToLeft", "SlideToRight", "SlideToTop", "SlideToBottom", "FadeOut", "SlideToLeftAndFadeOut", "SlideToRightAndFadeOut", "SlideToTopAndFadeOut", "SlideToBottomAndFadeOut" };
    public string[] dropDownValues3 { get; } = new string[] { "Auto", "None", "SlideToLeft", "SlideToRight", "SlideToTop", "SlideToBottom", "FadeOut", "SlideToLeftAndFadeOut", "SlideToRightAndFadeOut", "SlideToTopAndFadeOut", "SlideToBottomAndFadeOut" };
    public string[] dropDownNames4 { get; } = new string[] { "Auto", "None", "Interpolate", "InterpolateDeep" };
    public string[] dropDownValues4 { get; } = new string[] { "Auto", "None", "Interpolate", "InterpolateDeep" };
    public string[] dropDownNames5 { get; } = new string[] { "Auto", "None", "SlideOver" };
    public string[] dropDownValues5 { get; } = new string[] { "Auto", "None", "SlideOver" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            PropertyEditor.ComponentRenderer = this.Renderer;
            PropertyEditor.Target = this.grid;
            ColumnShowingAnimationModeEditor.DropDownNames = this.dropDownNames1;
            ColumnShowingAnimationModeEditor.DropDownValues = this.dropDownValues1;
            ColumnExchangingAnimationModeEditor.DropDownNames = this.dropDownNames2;
            ColumnExchangingAnimationModeEditor.DropDownValues = this.dropDownValues2;
            ColumnHidingAnimationModeEditor.DropDownNames = this.dropDownNames3;
            ColumnHidingAnimationModeEditor.DropDownValues = this.dropDownValues3;
            ColumnPropertyUpdatingAnimationModeEditor.DropDownNames = this.dropDownNames4;
            ColumnPropertyUpdatingAnimationModeEditor.DropDownValues = this.dropDownValues4;
            ColumnMovingAnimationModeEditor.DropDownNames = this.dropDownNames5;
            ColumnMovingAnimationModeEditor.DropDownValues = this.dropDownValues5;
            grid.ItemsSource = this.EmployeesSalesData;

            this.DataGridColumnAnimationOnViewInit();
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

    //Maui: System.Action
    public void DataGridColumnAnimationOnViewInit()
    {
        var grid = this.grid;
        grid.ColumnAddingAnimationMode = ColumnShowingAnimationMode.SlideFromLeft;
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridHideFirstVisibleColumn(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = this.grid;
        for (var i = 0; i < grid.ActualColumns.Count; i++)
        {
            var col = grid.ActualColumns[i];
            if (!col.IsHidden)
            {
                col.IsHidden = true;
                break;
            }
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridShowLastHiddenColumn(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = this.grid;
        for (var i = grid.ActualColumns.Count - 1; i >= 0; i--)
        {
            var col = grid.ActualColumns[i];
            if (col.IsHidden)
            {
                col.IsHidden = false;
                break;
            }
        }
    }

    public Random _random = new Random();

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridReloadSalaryData(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = this.grid;
        var data = (List<EmployeesSalesDataItem>)grid.ItemsSource;
        for (var i = 0; i < data.Count; i++)
        {
            var item = data[i];
            var oldItem = item;
            item.Salary = Math.Round(60000 + (_random.NextDouble() * 140000));
            grid.NotifySetItem(i, oldItem, item);
        }
    }
}
