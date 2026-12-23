// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Charts.DataChart.UserAnnotationLayer;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Charts;
using Infragistics.Maui.Controls.Inputs;
using Microsoft.Maui.Controls;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            toolbar.Target = this.chart;
            xAxis.ItemsSource = this.CountryRenewableElectricity;
            lineSeries1.XAxis = this.xAxis;
            lineSeries1.YAxis = this.yAxis;
            lineSeries1.ItemsSource = this.CountryRenewableElectricity;
            lineSeries2.XAxis = this.xAxis;
            lineSeries2.YAxis = this.yAxis;
            lineSeries2.ItemsSource = this.CountryRenewableElectricity;
            lineSeries3.XAxis = this.xAxis;
            lineSeries3.YAxis = this.yAxis;
            lineSeries3.ItemsSource = this.CountryRenewableElectricity;

        };
    }

    private CountryRenewableElectricity _countryRenewableElectricity = null;
    public CountryRenewableElectricity CountryRenewableElectricity
    {
        get
        {
            if (_countryRenewableElectricity == null)
            {
                _countryRenewableElectricity = new CountryRenewableElectricity();
            }
            return _countryRenewableElectricity;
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
                ToolbarDescriptionModule.Register(context);
                DataChartToolbarDescriptionModule.Register(context);
                DataChartCoreDescriptionModule.Register(context);
                DataChartCategoryDescriptionModule.Register(context);
                DataChartAnnotationDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
                AnnotationLayerProxyDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Charts.UserAnnotationInformationRequestedEventHandler
    // The chart asks for the annotation's label, details and colours when the reader draws one from
    // the toolbar, and draws it once the dialog answers: Done finishes the annotation with what was
    // entered, and Cancel abandons it.
    public async void DataChartUserAnnotationRequested(object sender, UserAnnotationInformationEventArgs args)
    {
        var chart = (XamDataChart)sender;
        var info = args.AnnotationInfo;

        var labelInput = new Entry { Text = "Enter Label" };
        var detailsInput = new Editor { Text = "Enter Details", HeightRequest = 64, AutoSize = EditorAutoSizeOption.Disabled };
        var badgeColorEditor = new XamColorEditor { Value = new Infragistics.Maui.SolidColorBrush(Colors.Black) };
        var mainColorEditor = new XamColorEditor { Value = new Infragistics.Maui.SolidColorBrush(Colors.Black) };
        var done = new Microsoft.Maui.Controls.Button { Text = "Done" };
        var cancel = new Microsoft.Maui.Controls.Button { Text = "Cancel" };

        var panel = new VerticalStackLayout { Spacing = 4, Padding = new Microsoft.Maui.Thickness(16) };
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Annotation", FontSize = 20 });
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Label:" });
        panel.Children.Add(labelInput);
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Details:" });
        panel.Children.Add(detailsInput);
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Badge Color:" });
        panel.Children.Add(badgeColorEditor);
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Main Color:" });
        panel.Children.Add(mainColorEditor);
        var buttons = new HorizontalStackLayout { Spacing = 8 };
        buttons.Children.Add(done);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);

        // A modal page answers as a dialog does: the task completes with the button pressed.
        var answer = new System.Threading.Tasks.TaskCompletionSource<bool>();
        var dialog = new ContentPage { Title = "Annotation", Content = panel };
        done.Clicked += (s, e) => answer.TrySetResult(true);
        cancel.Clicked += (s, e) => answer.TrySetResult(false);

        var navigation = chart.Window != null && chart.Window.Page != null ? chart.Window.Page.Navigation : null;
        if (navigation == null)
        {
            if (info.AnnotationId != null)
            {
                chart.CancelAnnotationFlow(info.AnnotationId);
            }
            return;
        }
        await navigation.PushModalAsync(dialog);
        var accepted = await answer.Task;
        await navigation.PopModalAsync();

        if (accepted)
        {
            info.Label = labelInput.Text;
            info.AnnotationData = detailsInput.Text;
            info.BadgeColor = badgeColorEditor.Value;
            info.MainColor = mainColorEditor.Value;
            chart.FinishAnnotationFlow(info);
        }
        else if (info.AnnotationId != null)
        {
            chart.CancelAnnotationFlow(info.AnnotationId);
        }
    }

    //Maui: Infragistics.Maui.Controls.Charts.UserAnnotationToolTipContentUpdatingEventHandler
    // The layer hands over the tooltip's content view each time it shows an annotation: the
    // annotation's details go in a line of text, made the first time and updated after that.
    public void DataChartUserAnnotationTooltip(object sender, UserAnnotationToolTipContentUpdatingEventArgs args)
    {
        var content = args.Content;
        var tooltipText = args.AnnotationInfo.AnnotationData;
        var line = content.Content as Microsoft.Maui.Controls.Label;
        if (line == null)
        {
            line = new Microsoft.Maui.Controls.Label { TextColor = Colors.White };
            content.Content = line;
        }
        line.Text = tooltipText;
    }
}
