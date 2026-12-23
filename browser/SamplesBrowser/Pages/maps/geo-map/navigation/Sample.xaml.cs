// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.Navigation;

using System.ComponentModel;
using Infragistics.Maui;
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Maps;
using System;
using System.Collections.Generic;


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "Australia", "Caribbean", "Egypt", "European", "Hawaii", "Japan", "Poland", "SouthAfrica", "UnitedKingdom", "UnitedStates", "Uruguay" };
    public string[] dropDownValues1 { get; } = new string[] { "Australia", "Caribbean", "Egypt", "European", "Hawaii", "Japan", "Poland", "SouthAfrica", "UnitedKingdom", "UnitedStates", "Uruguay" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            editor.ComponentRenderer = this.Renderer;
            editor.Target = this.map;
            MapRegion.DropDownNames = this.dropDownNames1;
            MapRegion.DropDownValues = this.dropDownValues1;

            this.MapNavigationOnViewInit();
        };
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
                PropertyEditorPanelDescriptionModule.Register(context);
                DataChartInteractivityDescriptionModule.Register(context);
                GeographicMapDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: System.Action
    public void MapNavigationOnViewInit()
    {
        var map = this.map;
        var region = new Infragistics.Maui.Rect(-134.5, 16.0, 70.0, 37.0);
        map.ZoomToGeographic(region);
    }

    public Dictionary<string, Infragistics.Maui.Rect> MapRegions = new Dictionary<string, Infragistics.Maui.Rect>
    {
        { "Australia", new Infragistics.Maui.Rect(81.5, -52.0, 98.0, 56.0) },
        { "Caribbean", new Infragistics.Maui.Rect(-92.9, 5.4, 35.1, 25.8) },
        { "Egypt", new Infragistics.Maui.Rect(19.3, 19.9, 19.3, 13.4) },
        { "European", new Infragistics.Maui.Rect(-36.0, 31.0, 98.0, 38.0) },
        { "Hawaii", new Infragistics.Maui.Rect(-161.2, 18.5, 6.6, 4.8) },
        { "Japan", new Infragistics.Maui.Rect(122.7, 29.4, 27.5, 17.0) },
        { "Poland", new Infragistics.Maui.Rect(13.0, 48.0, 11.0, 9.0) },
        { "SouthAfrica", new Infragistics.Maui.Rect(9.0, -37.1, 26.0, 17.8) },
        { "UnitedKingdom", new Infragistics.Maui.Rect(-15.0, 49.5, 22.5, 8.0) },
        { "UnitedStates", new Infragistics.Maui.Rect(-134.5, 16.0, 70.0, 37.0) },
        { "Uruguay", new Infragistics.Maui.Rect(-62.1, -35.7, 10.6, 7.0) }
    };

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeMapRegion(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = this.map;
        var name = args.NewValue.ToString();
        if (this.MapRegions.TryGetValue(name, out var region))
        {
            map.ZoomToGeographic(region);
        }
    }
}
