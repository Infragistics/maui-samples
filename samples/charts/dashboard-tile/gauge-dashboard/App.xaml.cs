using Microsoft.Maui.Controls;

namespace Sample;

public partial class App : Application
{
    public App()
    {
        #if WINDOWS
        Infragistics.Controls.Dashboards.WinUIDataChartDashboardTileFeature.Register();
        #else
        Infragistics.Controls.Dashboards.DotNetDataChartDashboardTileFeature.Register();
        #endif
        #if WINDOWS
        Infragistics.Controls.Dashboards.WinUIGeographicMapDashboardTileFeature.Register();
        #else
        Infragistics.Controls.Dashboards.DotNetGeographicMapDashboardTileFeature.Register();
        #endif
        #if WINDOWS
        Infragistics.Controls.Dashboards.WinUILinearGaugeDashboardTileFeature.Register();
        #else
        Infragistics.Controls.Dashboards.DotNetLinearGaugeDashboardTileFeature.Register();
        #endif
        #if WINDOWS
        Infragistics.Controls.Dashboards.WinUIPieChartDashboardTileFeature.Register();
        #else
        Infragistics.Controls.Dashboards.DotNetPieChartDashboardTileFeature.Register();
        #endif
        #if WINDOWS
        Infragistics.Controls.Dashboards.WinUIRadialGaugeDashboardTileFeature.Register();
        #else
        Infragistics.Controls.Dashboards.DotNetRadialGaugeDashboardTileFeature.Register();
        #endif

        this.InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new MainPage()) { Title = "Sample" };
    }
}
