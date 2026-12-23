// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.

namespace SamplesBrowser.Pages.Charts.DoughnutChart.Rings;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            series1.ItemsSource = this.CalendarSeasons;
            series2.ItemsSource = this.CalendarMonths;

        };
    }

    private CalendarSeasons _calendarSeasons = null;
    public CalendarSeasons CalendarSeasons
    {
        get
        {
            if (_calendarSeasons == null)
            {
                _calendarSeasons = new CalendarSeasons();
            }
            return _calendarSeasons;
        }
    }

    private CalendarMonths _calendarMonths = null;
    public CalendarMonths CalendarMonths
    {
        get
        {
            if (_calendarMonths == null)
            {
                _calendarMonths = new CalendarMonths();
            }
            return _calendarMonths;
        }
    }

}
