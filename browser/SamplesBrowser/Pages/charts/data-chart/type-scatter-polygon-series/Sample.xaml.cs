// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.TypeScatterPolygonSeries;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
using Microsoft.Maui.Controls;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.
    // A seat is identified by where it is and what it costs. The two things the plan is coloured by,
    // its cabin class and whether it is sold, are named here as well, so the colour under the pointer
    // can be read rather than guessed at from the legend. Each line is bound to the hovered item.
    public DataTemplate DataChartAirplaneSeatTooltipTemplate = new DataTemplate(() =>
    {
        var content = new VerticalStackLayout() { Padding = new Microsoft.Maui.Thickness(5) };
        var seatClass = new Label();
        seatClass.SetBinding(Label.TextProperty, new Binding("Item.Class", stringFormat: "Class: {0}"));
        content.Add(seatClass);
        var seat = new Label();
        seat.SetBinding(Label.TextProperty, new Binding("Item.Seat", stringFormat: "Seat: {0}"));
        content.Add(seat);
        var price = new Label();
        price.SetBinding(Label.TextProperty, new Binding("Item.Price", stringFormat: "Price: ${0}"));
        content.Add(price);
        var status = new Label();
        status.SetBinding(Label.TextProperty, new Binding("Item.Status", stringFormat: "Status: {0}"));
        content.Add(status);
        return content;
    });

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            airplaneShapeSeries.XAxis = this.xAxis;
            airplaneShapeSeries.YAxis = this.yAxis;
            airplaneShapeSeries.ItemsSource = this.AirplaneShape;
            this.PropertyChanged += (s, e) => { if (e.PropertyName == "AirplaneShape") { airplaneShapeSeries.ItemsSource = this.AirplaneShape; } };
            airplaneSeatSeries.XAxis = this.xAxis;
            airplaneSeatSeries.YAxis = this.yAxis;
            airplaneSeatSeries.ItemsSource = this.AirplaneSeats;
            this.PropertyChanged += (s, e) => { if (e.PropertyName == "AirplaneSeats") { airplaneSeatSeries.ItemsSource = this.AirplaneSeats; } };
            airplaneSeatSeries.ToolTipTemplate = this.DataChartAirplaneSeatTooltipTemplate;

        };
    }

    private AirplaneShape _airplaneShape = null;
    public AirplaneShape AirplaneShape
    {
        get
        {
            if (_airplaneShape == null)
            {
                AirplaneShape.Fetch().ContinueWith((t) => {_airplaneShape = t.Result;  OnPropertyChanged("AirplaneShape"); }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());
            }
            return _airplaneShape;
        }
    }

    private AirplaneSeats _airplaneSeats = null;
    public AirplaneSeats AirplaneSeats
    {
        get
        {
            if (_airplaneSeats == null)
            {
                AirplaneSeats.Fetch().ContinueWith((t) => {_airplaneSeats = t.Result;  OnPropertyChanged("AirplaneSeats"); }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());
            }
            return _airplaneSeats;
        }
    }

    //Maui: Infragistics.Maui.Controls.Charts.AssigningShapeStyleEventHandler
    public void AirplaneSeatFillStyling(object sender, AssigningShapeStyleEventArgs args)
    {
        // the event covers a range of items rather than one, so the record is asked for by index
        var record = args.GetItems(args.StartIndex, args.EndIndex)[0] as AirplaneSeatsItem;

        args.Opacity = 1.0;
        args.StrokeThickness = 0.5;
        args.Stroke = new SolidColorBrush(Colors.Black);
        args.Fill = new SolidColorBrush(Colors.White);
        if (record == null)
        {
            return;
        }
        // A seat is coloured by the cabin it is in, and a seat already sold is grey whichever cabin
        // that is -- so status is read after class rather than before it.
        switch (record.Class)
        {
            case "First": args.Fill = new SolidColorBrush(Colors.DodgerBlue); break;
            case "Business": args.Fill = new SolidColorBrush(Colors.LimeGreen); break;
            case "Premium": args.Fill = new SolidColorBrush(Colors.Orange); break;
            case "Economy": args.Fill = new SolidColorBrush(Colors.Red); break;
        }
        if (record.Status == "Sold")
        {
            args.Fill = new SolidColorBrush(Colors.Gray);
        }
    }
}
