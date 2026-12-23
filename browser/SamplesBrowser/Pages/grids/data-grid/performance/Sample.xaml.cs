// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.Performance;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Grids;
using System;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Threading.Tasks;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            grid.ItemsSource = this.SalesPersonsData;
            this.PropertyChanged += (s, e) => { if (e.PropertyName == "SalesPersonsData") { grid.ItemsSource = this.SalesPersonsData; } };

            this.DataGridPerformanceTickerOnViewInit();
        };
        // What onViewInit started stops when the sample leaves the visual tree.
        this.Unloaded += (s, e) => {
            this.DataGridPerformanceTickerOnViewDestroy();
        };
    }

    private SalesPersonsData _salesPersonsData = null;
    public SalesPersonsData SalesPersonsData
    {
        get
        {
            if (_salesPersonsData == null)
            {
                SalesPersonsData.Fetch().ContinueWith((t) => {_salesPersonsData = t.Result;  OnPropertyChanged("SalesPersonsData"); }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());
            }
            return _salesPersonsData;
        }
    }

    private DataGridPerformanceTicker dataGridPerformanceTicker = new DataGridPerformanceTicker();

    private ComponentRenderer _componentRenderer = null;
    public ComponentRenderer Renderer
    {
        get
        {
            if (this._componentRenderer == null)
            {
                this._componentRenderer = Infragistics.Maui.Controls.Description.ComponentRendererHelper.CreateRenderer();
                var context = this._componentRenderer.Context;
                DataGridDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    /// <summary>Starts the sample's ticker once its grid is in place.</summary>
    //Maui: System.Action
    public void DataGridPerformanceTickerOnViewInit()
    {
        this.dataGridPerformanceTicker.Start(this.grid);
    }

    /// <summary>Stops the sample's ticker when its view is torn down; started again if the view is.</summary>
    //Maui: System.Action
    public void DataGridPerformanceTickerOnViewDestroy()
    {
        this.dataGridPerformanceTicker.Stop();
    }

    //Maui: Infragistics.Maui.Controls.Grids.CellStyleRequestedEventHandler
    public void DataGridPerformanceAvgSaleStyleKey(object sender, CellStyleRequestedEventArgs args)
    {
        var grid = this.grid;
        var row = grid.ActualDataSource.GetItemAtIndex(args.RowNumber) as SalesPerson;
        if (row != null && row.Change >= 0)
        {
            args.StyleKey = "priceShiftUp";
        }
        else
        {
            args.StyleKey = "priceShiftDown";
        }
    }

    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPerformanceAvgSaleCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = args.CellInfo.RowItem as SalesPerson;
        if (item == null) return;

        var priceShiftUp = item.Change >= 0;
        var color = priceShiftUp ? Color.FromRgba(0x4E, 0xB8, 0x62, 0xFF) : Color.FromRgba(0xFF, 0x13, 0x4A, 0xFF);

        var panel = content.Content as HorizontalStackLayout;
        Microsoft.Maui.Controls.Label priceText;
        if (panel != null)
        {
            priceText = (Microsoft.Maui.Controls.Label)panel.Children[0];
        }
        else
        {
            panel = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center };
            priceText = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13 };
            panel.Children.Add(priceText);
            content.Content = panel;
        }

        priceText.Text = "$" + System.Math.Round(System.Convert.ToDouble(args.CellInfo.Value), 2).ToString("F2");
        priceText.TextColor = color;
    }

    //Maui: Infragistics.Maui.Controls.Grids.DataBindingEventHandler
    public void DataGridPerformanceAvgSaleDataBound(object sender, DataBindingEventArgs args)
    {
        var item = args.CellInfo.RowItem as SalesPerson;
        if (item == null) return;

        if (item.AvgSaleHeat > 0)
        {
            var p = item.AvgSaleHeat;
            var r = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            var g = (byte)System.Math.Round(1.0 * 255.0);
            var b = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(r), (int)(g), (int)(b), (int)(0xFF)));
        }
        else if (item.AvgSaleHeat < 0)
        {
            var p = item.AvgSaleHeat * -1.0;
            var r = (byte)System.Math.Round(1.0 * 255.0);
            var g = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            var b = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(r), (int)(g), (int)(b), (int)(0xFF)));
        }
        else
        {
            args.CellInfo.Background = new SolidColorBrush(Colors.White);
        }
    }

    //Maui: Infragistics.Maui.Controls.Grids.CellStyleRequestedEventHandler
    public void DataGridPerformanceChangeStyleKey(object sender, CellStyleRequestedEventArgs args)
    {
        var value = System.Convert.ToDouble(args.ResolvedValue);
        if (value >= 0)
        {
            args.StyleKey = "priceAmountUp";
        }
        else
        {
            args.StyleKey = "priceAmountDown";
        }
    }

    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPerformanceChangeCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var value = System.Convert.ToDouble(args.CellInfo.Value);
        var priceShiftUp = value >= 0;
        var color = priceShiftUp ? Color.FromRgba(0x4E, 0xB8, 0x62, 0xFF) : Color.FromRgba(0xFF, 0x13, 0x4A, 0xFF);

        // The value with a coloured bar on its right edge, as the XAML heads' right-border Border draws it.
        var panel = content.Content as HorizontalStackLayout;
        Microsoft.Maui.Controls.Label text;
        BoxView edge;
        if (panel != null)
        {
            text = (Microsoft.Maui.Controls.Label)panel.Children[0];
            edge = (BoxView)panel.Children[1];
        }
        else
        {
            panel = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center, Spacing = 5 };
            text = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, VerticalOptions = LayoutOptions.Center };
            edge = new BoxView { WidthRequest = 4, VerticalOptions = LayoutOptions.Fill };
            panel.Children.Add(text);
            panel.Children.Add(edge);
            content.Content = panel;
        }

        text.Text = value.ToString("F2");
        edge.Color = color;
    }

    //Maui: Infragistics.Maui.Controls.Grids.CellStyleRequestedEventHandler
    public void DataGridPerformancePercentStyleKey(object sender, CellStyleRequestedEventArgs args)
    {
        var value = System.Convert.ToDouble(args.ResolvedValue);
        if (value >= 0)
        {
            args.StyleKey = "pricePercentUp";
        }
        else
        {
            args.StyleKey = "pricePercentDown";
        }
    }

    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPerformancePercentCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var value = System.Convert.ToDouble(args.CellInfo.Value);
        var priceShiftUp = value >= 0;
        var color = priceShiftUp ? Color.FromRgba(0x4E, 0xB8, 0x62, 0xFF) : Color.FromRgba(0xFF, 0x13, 0x4A, 0xFF);

        // The value with a coloured bar on its right edge, as the XAML heads' right-border Border draws it.
        var panel = content.Content as HorizontalStackLayout;
        Microsoft.Maui.Controls.Label text;
        BoxView edge;
        if (panel != null)
        {
            text = (Microsoft.Maui.Controls.Label)panel.Children[0];
            edge = (BoxView)panel.Children[1];
        }
        else
        {
            panel = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center, Spacing = 5 };
            text = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, VerticalOptions = LayoutOptions.Center };
            edge = new BoxView { WidthRequest = 4, VerticalOptions = LayoutOptions.Fill };
            panel.Children.Add(text);
            panel.Children.Add(edge);
            content.Content = panel;
        }

        text.Text = value.ToString("F2") + "%";
        edge.Color = color;
    }

    //Maui: Infragistics.Maui.Controls.Grids.CellStyleRequestedEventHandler
    public void DataGridPerformanceKpiStyleKey(object sender, CellStyleRequestedEventArgs args)
    {
        var value = System.Convert.ToDouble(args.ResolvedValue);
        if (value < 20.0)
        {
            args.StyleKey = "kpi_red";
        }
        else if (value > 80.0)
        {
            args.StyleKey = "kpi_green";
        }
    }

    //Maui: Infragistics.Maui.Controls.Grids.DataBindingEventHandler
    public void DataGridPerformanceKpiDataBound(object sender, DataBindingEventArgs args)
    {
        var value = System.Convert.ToDouble(args.ResolvedValue);
        if (value < 20.0)
        {
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(0xFF), (int)(0x13), (int)(0x4A), (int)(0xFF)));
        }
        else if (value > 80.0)
        {
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(0x4E), (int)(0xB8), (int)(0x62), (int)(0xFF)));
        }
    }
}

/// <summary>
/// Keeps the performance grid's sales figures changing: every tick it picks rows to change, at most as
/// many as the grid has, and refreshes the rest. Started when the sample's view is ready and stopped when it
/// is torn down, so a page shows one ticker and never one left from a page before it.
/// </summary>
public class DataGridPerformanceTicker
{
    public DateTime LastDataUpdate = DateTime.Now;
    public int Interval = 100;
    public int TimerStep = 16;
    public bool IsTimerTicking = false;
    public Random Random = new Random();
    public int ToChangePerInterval = 200;

    private XamDataGrid _grid;

    /// <summary>Starts ticking the given grid's rows: the handler that starts it has the grid.</summary>
    public void Start(XamDataGrid grid)
    {
        _grid = grid;
        StartTicking();
    }

    public void Stop()
    {
        IsTimerTicking = false;
        _generation++;
        _grid = null;
    }

    private int _generation = 0;

    // A tick belongs to the start that scheduled it, so a stop and a restart in quick succession leave one
    // ticking loop rather than two.
    private void ScheduleTick()
    {
        var generation = _generation;
        Task.Delay(TimerStep).ContinueWith((t) =>
        {
            if (generation == _generation)
            {
                OnTimerTick();
            }
        }, TaskScheduler.FromCurrentSynchronizationContext());
    }

    public void StartTicking()
    {
        if (!IsTimerTicking)
        {
            IsTimerTicking = true;
            ScheduleTick();
        }
    }

    public void OnTimerTick()
    {
        if (!IsTimerTicking) return;

        var grid = _grid;
        if (grid == null)
        {
            ScheduleTick();
            return;
        }

        var data = grid.ItemsSource as List<SalesPerson>;
        if (data == null)
        {
            ScheduleTick();
            return;
        }

        var now = DateTime.Now;
        var intervalElapsed = (now - LastDataUpdate).TotalMilliseconds > Interval;

        var toChangeIndexes = new Dictionary<int, bool>();
        var useClear = false;

        var sortingByAvgSale = false;
        for (var i = 0; i < grid.SortDescriptions.Count; i++)
        {
            if (grid.SortDescriptions[i].Field == "AvgSale" ||
                grid.SortDescriptions[i].Field.Contains("Change"))
            {
                sortingByAvgSale = true;
            }
        }

        if (intervalElapsed)
        {
            LastDataUpdate = now;
            var toChange = Math.Min(ToChangePerInterval, data.Count);
            for (var i = 0; i < toChange; i++)
            {
                var index = (int)Math.Round(Random.NextDouble() * data.Count - 1);
                while (toChangeIndexes.ContainsKey(index))
                {
                    index = (int)Math.Round(Random.NextDouble() * data.Count - 1);
                }
                toChangeIndexes[index] = true;
            }
        }

        for (var i = 0; i < data.Count; i++)
        {
            var item = data[i];
            if (toChangeIndexes.ContainsKey(i))
            {
                if (sortingByAvgSale && !useClear)
                {
                    grid.NotifyRemoveItem(i, item);
                    var oldItem = item;
                    RandomizeItem(item);
                    grid.NotifyInsertItem(i, item);
                }
                else
                {
                    var oldItem = item;
                    RandomizeItem(item);
                    grid.NotifySetItem(i, oldItem, item);
                }

                if (item.Change > 0)
                {
                    item.AvgSaleHeat = 1;
                }
                else
                {
                    item.AvgSaleHeat = -1;
                }
            }
            else
            {
                if (item.AvgSaleHeat > 0)
                {
                    item.AvgSaleHeat -= .06;
                    if (item.AvgSaleHeat < 0) item.AvgSaleHeat = 0;
                }
                if (item.AvgSaleHeat < 0)
                {
                    item.AvgSaleHeat += .06;
                    if (item.AvgSaleHeat > 0) item.AvgSaleHeat = 0;
                }
            }
        }

        if (!sortingByAvgSale || !intervalElapsed)
        {
            grid.InvalidateVisibleRows();
        }

        ScheduleTick();
    }

    public void RandomizeItem(SalesPerson item)
    {
        item.Change = Random.NextDouble() * 40.0 - 20.0;
        var prevSale = item.AvgSale;
        item.AvgSale += item.Change;
        item.PercentChange = (item.AvgSale / prevSale) * 100.0;
    }
    }
