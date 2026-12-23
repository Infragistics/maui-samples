using System;
using Microsoft.Maui.Controls;

namespace SamplesBrowser;

public partial class App : Application
{
    public App()
    {
        this.InitializeComponent();
        UserAppTheme = AppTheme.Light;

#if WINDOWS
        // The Windows head's grid is the WinUI grid, set up as the WinUI browser sets it up.
        Infragistics.Controls.Grids.XamDataGrid.IsCanvasModeDisabled = true;
#endif
        // A dashboard tile creates its content through features registered before it is
        // constructed. MAUI's tile is its head's, so it takes the head's features.
#if WINDOWS
        Infragistics.Controls.Dashboards.WinUIDataChartDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.WinUIPieChartDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.WinUIRadialGaugeDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.WinUILinearGaugeDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.WinUIGeographicMapDashboardTileFeature.Register();
#else
        Infragistics.Controls.Dashboards.DotNetDataChartDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.DotNetPieChartDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.DotNetRadialGaugeDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.DotNetLinearGaugeDashboardTileFeature.Register();
        Infragistics.Controls.Dashboards.DotNetGeographicMapDashboardTileFeature.Register();
#endif
        Services.ComponentAssemblyPreloader.Start();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        if (SmokeRunner.TryStart(this, out var smokeWindow)) return smokeWindow;

        return new Window(new MainPage()) { Title = "IG MAUI Samples" };
    }
}
