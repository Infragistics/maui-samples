// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Grids.DataGrid.ColumnTypes;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            grid.ItemsSource = this.EmployeesSalesData;
            comboBoxColumn1.ItemsSource = this.CountryNames;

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

    private CountryNames _countryNames = null;
    public CountryNames CountryNames
    {
        get
        {
            if (_countryNames == null)
            {
                _countryNames = new CountryNames();
            }
            return _countryNames;
        }
    }

    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridSalesGaugeTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;
        var sales = item.Sales;

        var panel = content.Content as VerticalStackLayout;
        BoxView gaugeBar;
        Microsoft.Maui.Controls.Label gaugeValue;
        if (panel != null)
        {
            var track = (Microsoft.Maui.Controls.Grid)panel.Children[0];
            gaugeBar = (BoxView)track.Children[1];
            gaugeValue = (Microsoft.Maui.Controls.Label)panel.Children[1];
        }
        else
        {
            panel = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Fill,
                Margin = new Microsoft.Maui.Thickness(16, 0, 16, 0)
            };
            // The bar is a share of the track's width: a star column of that share beside the rest.
            var track = new Microsoft.Maui.Controls.Grid { HeightRequest = 6, Margin = new Microsoft.Maui.Thickness(0, 8, 0, 0) };
            track.ColumnDefinitions.Add(new ColumnDefinition(Microsoft.Maui.GridLength.Star));
            track.ColumnDefinitions.Add(new ColumnDefinition(Microsoft.Maui.GridLength.Star));
            var gaugeTrack = new BoxView { Color = Color.FromRgba(0xDD, 0xDD, 0xDD, 0xFF), HeightRequest = 4, VerticalOptions = LayoutOptions.Center };
            Microsoft.Maui.Controls.Grid.SetColumnSpan(gaugeTrack, 2);
            gaugeBar = new BoxView { HeightRequest = 6, VerticalOptions = LayoutOptions.Center };
            track.Children.Add(gaugeTrack);
            track.Children.Add(gaugeBar);
            gaugeValue = new Microsoft.Maui.Controls.Label
            {
                FontFamily = "Verdana",
                FontSize = 13,
                HorizontalTextAlignment = Microsoft.Maui.TextAlignment.Center,
                Margin = new Microsoft.Maui.Thickness(0, 2, 0, 0)
            };
            panel.Children.Add(track);
            panel.Children.Add(gaugeValue);
            content.Content = panel;
        }

        Color active;
        if (sales < 400000) active = Color.FromRgba(211, 17, 3, 255);
        else if (sales < 650000) active = Colors.Orange;
        else active = Color.FromRgba(21, 190, 6, 255);

        gaugeValue.TextColor = active;
        gaugeBar.Color = active;

        var gaugeFraction = System.Math.Min(1.0, sales / 990000.0);
        var trackGrid = (Microsoft.Maui.Controls.Grid)gaugeBar.Parent;
        trackGrid.ColumnDefinitions[0].Width = new Microsoft.Maui.GridLength(gaugeFraction, Microsoft.Maui.GridUnitType.Star);
        trackGrid.ColumnDefinitions[1].Width = new Microsoft.Maui.GridLength(1.0 - gaugeFraction, Microsoft.Maui.GridUnitType.Star);

        gaugeValue.Text = "$" + (sales / 1000) + ",000";
    }

    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridAddressLinesTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;

        var panel = content.Content as VerticalStackLayout;
        Microsoft.Maui.Controls.Label line1;
        Microsoft.Maui.Controls.Label line2;
        if (panel != null)
        {
            line1 = (Microsoft.Maui.Controls.Label)panel.Children[0];
            line2 = (Microsoft.Maui.Controls.Label)panel.Children[1];
        }
        else
        {
            panel = new VerticalStackLayout { VerticalOptions = LayoutOptions.Center };
            line1 = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, TextColor = Color.FromRgba(24, 29, 31, 255) };
            line2 = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, TextColor = Color.FromRgba(24, 29, 31, 255) };
            panel.Children.Add(line1);
            panel.Children.Add(line2);
            content.Content = panel;
        }

        line1.Text = item.Street;
        line2.Text = item.City + ", " + item.Country;
    }

    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPhoneLinkTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;
        var phone = item.Phone;

        // A link-styled label that dials the number when tapped, as the XAML heads' hyperlink does.
        var label = content.Content as Microsoft.Maui.Controls.Label;
        if (label == null)
        {
            label = new Microsoft.Maui.Controls.Label
            {
                FontFamily = "Verdana",
                FontSize = 13,
                TextColor = Color.FromRgba(0x42, 0x86, 0xF4, 0xFF),
                TextDecorations = Microsoft.Maui.TextDecorations.Underline,
                VerticalOptions = LayoutOptions.Center,
                HorizontalTextAlignment = Microsoft.Maui.TextAlignment.Center
            };
            var tap = new TapGestureRecognizer();
            tap.Tapped += (s, e) =>
            {
                var number = ((Microsoft.Maui.Controls.Label)s).Text;
                Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new System.Uri("tel:" + number));
            };
            label.GestureRecognizers.Add(tap);
            content.Content = label;
        }

        label.Text = phone;
    }
}
