// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.CategoryChart.CustomSelection;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls.Charts;
using System.Collections;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            legend.Target = this.chart;
            chart.ItemsSource = this.SelectableData;

        };
    }

    private SelectableData _selectableData = null;
    public SelectableData SelectableData
    {
        get
        {
            if (_selectableData == null)
            {
                _selectableData = new SelectableData();
            }
            return _selectableData;
        }
    }

    //Maui: Infragistics.Maui.Controls.Charts.DomainChartSeriesPointerEventHandler
    public void CategoryChartCustomSelectionPointerDown(object sender, DomainChartSeriesPointerEventArgs args)
    {
        var chart = this.chart;
        var selectableData = (SelectableData)chart.ItemsSource;
        var selectedItem = args.Item as SelectableDataItem;
        if (selectedItem == null) return;

        var selectedIndex = -1;
        for (var i = 0; i < selectableData.Count; i++)
        {
            if (selectedItem.Category == selectableData[i].Category)
            {
                selectedIndex = i; break;
            }
        }

        if (selectedItem.SelectedValue == selectedItem.DataValue)
            selectedItem.SelectedValue = double.NaN;
        else
            selectedItem.SelectedValue = selectedItem.DataValue;

        chart.NotifySetItem(selectableData, selectedIndex, selectedItem, selectedItem);
    }
}
