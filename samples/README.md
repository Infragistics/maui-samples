# MAUI Samples

This folder contains individual MAUI samples. Each sub-folder is an independently buildable .NET MAUI application.

## Structure

```
samples/
├── charts/
│   └── category-chart/
│       ├── overview/
│       └── animation/
├── gauges/
│   └── radial-gauge/
│       └── overview/
└── ...
```

Each sample folder contains:
- `Sample.csproj` – standalone project file
- `App.xaml` / `App.xaml.cs` – application entry point
- `MainPage.xaml` / `MainPage.xaml.cs` – page that hosts the sample
- `MauiProgram.cs` – registers the Infragistics MAUI handlers
- `Sample.xaml` / `Sample.xaml.cs` – the sample ContentView (the actual content)
- `Platforms/` – the Android, iOS, Mac Catalyst and Windows heads

## Running a Sample Independently

1. Open the `Sample.csproj` file in Visual Studio
2. Choose a target (Windows Machine, an Android emulator, an iOS simulator) and press F5 to build and run

## Adding Samples to the Browser

Run the ingest script from the `scripts/` folder to add all samples to the combined browser app:

```powershell
cd scripts
.\ingest-samples.ps1
```

Then open and build `SamplesBrowser.sln` at the repository root.
