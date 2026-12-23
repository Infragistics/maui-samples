// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.


namespace SamplesBrowser.Pages.Maps.GeoMap.DisplayAllImagery;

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


public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    public string[] dropDownNames1 { get; } = new string[] { "OpenStreetMaps", "WorldStreetMap (ESRI)", "WorldTopographicMap (ESRI)", "WorldImageryMap (ESRI)", "WorldOceansMap (ESRI)", "WorldNationalGeoMap (ESRI)", "WorldTerrainMap (ESRI)", "WorldLightGrayMap (ESRI)", "WorldShadedReliefMap (ESRI)", "WorldPhysicalMap (ESRI)" };
    public string[] dropDownValues1 { get; } = new string[] { "OpenStreetMaps", "https://services.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/World_Topo_Map/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/Ocean_Basemap/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/NatGeo_World_Map/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/World_Terrain_Base/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/Canvas/World_Light_Gray_Base/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/World_Shaded_Relief/MapServer", "https://services.arcgisonline.com/ArcGIS/rest/services/World_Physical_Map/MapServer" };

    // The sample's templates: MAUI's library templates are DataTemplates built in code.

    public Sample()
    {

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
            editor.ComponentRenderer = this.Renderer;
            editor.Target = this.map;
            ImagerySource.DropDownNames = this.dropDownNames1;
            ImagerySource.DropDownValues = this.dropDownValues1;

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
                ArcGISOnlineMapImageryDescriptionModule.Register(context);
            }
        return this._componentRenderer;
        }
    }

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeImagerySource(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = this.map;
        var name = args.NewValue.ToString();
        if (name == "OpenStreetMaps")
        {
            map.BackgroundContent = new OpenStreetMapImagery();
        }
        else
        {
            var imagery = new ArcGISOnlineMapImagery();
            imagery.MapServerUri = name;
            map.BackgroundContent = imagery;
        }
    }
}
