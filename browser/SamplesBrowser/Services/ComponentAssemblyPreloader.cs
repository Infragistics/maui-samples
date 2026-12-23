using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;

namespace SamplesBrowser.Services;

/// <summary>Loads the component assemblies during startup without constructing UI controls.</summary>
public static class ComponentAssemblyPreloader
{
    private static readonly Lazy<Task> Loading = new(LoadAsync);

    public static Task Ready => Loading.Value;

    public static void Start() => _ = Ready;

    private static async Task LoadAsync()
    {
        await Task.Run(LoadAssemblies);
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026",
        Justification = "Best-effort warmup of statically referenced controls. References removed by trimming need no preloading.")]
    private static void LoadAssemblies()
    {
        // Static type references preserve the roots for trimming/AOT. Resolve each root
        // separately so a missing optional component cannot prevent the browser opening.
        Func<Assembly>[] roots =
        [
            () => typeof(Infragistics.Maui.Controls.Charts.XamCategoryChart).Assembly,
            () => typeof(Infragistics.Maui.Controls.Charts.XamDataChart).Assembly,
            () => typeof(Infragistics.Maui.Controls.Charts.XamPieChart).Assembly,
            () => typeof(Infragistics.Maui.Controls.Charts.XamDoughnutChart).Assembly,
            () => typeof(Infragistics.Maui.Controls.Charts.XamDataPieChart).Assembly,
            () => typeof(Infragistics.Maui.Controls.Charts.XamSparkline).Assembly,
            () => typeof(Infragistics.Maui.Controls.Charts.Treemap).Assembly,
            () => typeof(Infragistics.Maui.Controls.Gauges.XamRadialGauge).Assembly,
            () => typeof(Infragistics.Maui.Controls.Gauges.XamLinearGauge).Assembly,
            () => typeof(Infragistics.Maui.Controls.Gauges.XamBulletGraph).Assembly,
            () => typeof(Infragistics.Maui.Controls.Grids.XamDataGrid).Assembly,
            () => typeof(Infragistics.Maui.Controls.Inputs.XamColorEditor).Assembly,
            () => typeof(Infragistics.Maui.Controls.Layouts.PropertyEditorPanel).Assembly,
            () => typeof(Infragistics.Maui.Controls.Layouts.Toolbar).Assembly,
            () => typeof(Infragistics.Maui.Controls.Maps.XamGeographicMap).Assembly,
            () => typeof(Infragistics.Maui.Controls.Dashboards.XamDashboardTile).Assembly,
        ];
        var timer = Stopwatch.StartNew();
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Queue<Assembly>();
        foreach (var root in roots)
        {
            try { pending.Enqueue(root()); }
            catch (Exception ex) { Console.WriteLine($"[ComponentPreload] {ex.Message}"); }
        }
        while (pending.Count > 0)
        {
            var assembly = pending.Dequeue();
            if (!visited.Add(assembly.FullName ?? assembly.GetName().Name ?? "")) continue;
            try
            {
                foreach (var reference in assembly.GetReferencedAssemblies())
                {
                    if (reference.Name?.StartsWith("Infragistics.", StringComparison.Ordinal) != true ||
                        visited.Contains(reference.FullName)) continue;
                    try { pending.Enqueue(Assembly.Load(reference)); }
                    catch (Exception ex) { Console.WriteLine($"[ComponentPreload] {reference.Name}: {ex.Message}"); }
                }
            }
            catch (Exception ex) { Console.WriteLine($"[ComponentPreload] {assembly.GetName().Name}: {ex.Message}"); }
        }
        Console.WriteLine($"[ComponentPreload] Loaded {visited.Count} assemblies in {timer.ElapsedMilliseconds} ms.");
    }
}
