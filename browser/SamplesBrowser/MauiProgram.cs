using Microsoft.Maui.Controls;
namespace SamplesBrowser;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
#if WINDOWS
        // The controls draw through SkiaSharp on Windows, as in the WinUI browser. Activated before
        // any Infragistics control is constructed.
        Infragistics.Maui.SkiaSharpRenderer.Use(Infragistics.Maui.SkiaTargets.Windows);
#endif
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            // The handlers of the whole MAUI product, as the project references the whole product.
            .UseInfragisticsDataVisualization()
            .UseInfragisticsCharts()
            .UseInfragisticsSparkline()
            .UseInfragisticsTreeMap()
            .UseInfragisticsGauges()
            .UseInfragisticsInputs()
            .UseInfragisticsLayouts()
            .UseInfragisticsGrids()
            .UseInfragisticsMaps()
            .UseInfragisticsDashboards()
            .UseInfragisticsZoomSlider()
            .ConfigureFonts(fonts => fonts.AddFont("DMSans.ttf", "DMSans"));

        return builder.Build();
    }
}
