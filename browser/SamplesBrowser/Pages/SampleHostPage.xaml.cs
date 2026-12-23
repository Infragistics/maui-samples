using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace SamplesBrowser.Pages;

/// <summary>Hosts a sample and lazily loads its original, Shiki-highlighted source.</summary>
public sealed partial class SampleHostPage : ContentPage
{
    private SampleHostParameter _sample;
    private WebView _webView;

    public SampleHostPage(SampleHostParameter sample, string title)
    {
        InitializeComponent();
        Title = title;
        if (Application.Current != null) Application.Current.RequestedThemeChanged += OnRequestedThemeChanged;

        _sample = sample;
        if (sample.IsEmbedded)
        {
            SampleBorder.Padding = new Thickness(0);
            ToolbarItems.Remove(SourceToggle);
        }
        var timer = System.Diagnostics.Stopwatch.StartNew();
        var content = sample.Factory();
        LogSampleLoad(sample.Route, $"created in {timer.ElapsedMilliseconds} ms");
        if (content is VisualElement element)
        {
            EventHandler loaded = null;
            loaded = (_, _) =>
            {
                element.Loaded -= loaded;
                LogSampleLoad(sample.Route, $"loaded in {timer.ElapsedMilliseconds} ms (including creation)");
            };
            element.Loaded += loaded;
        }
        SampleContent.Content = content as View;
    }

    private static void LogSampleLoad(string route, string timing)
    {
        var message = $"[SampleLoad] {route}: {timing}";
        System.Diagnostics.Debug.WriteLine(message);
        Console.WriteLine(message);
    }

    private void SourceToggle_Clicked(object sender, EventArgs e)
    {
        SetSourceVisible(!SourceContainer.IsVisible);
    }

    public void SetSourceVisible(bool visible)
    {
        if (_sample == null || _sample.IsEmbedded) return;
        SourceToggle.Text = visible ? "Sample" : "Source";
        SampleBorder.IsVisible = !visible;
        SourceContainer.IsVisible = visible;
        if (!visible || _webView != null) return;

        SourceStatus.Text = "Loading source…";
        SourceStatus.IsVisible = true;
        var sample = _sample;
        var view = _webView = new WebView();
        view.Navigated += async (_, args) =>
        {
            if (_webView != view) return;
            if (args.Result != WebNavigationResult.Success)
            {
                SourceStatus.Text = "Unable to display source.";
                SourceStatus.IsVisible = true;
                return;
            }
            SourceStatus.IsVisible = false;
            await ApplySourceThemeAsync(view);
        };
        SourceViewHost.Children.Add(view);
        _ = LoadSourceAsync(view, sample);
    }

    private async Task LoadSourceAsync(WebView view, SampleHostParameter sample)
    {
        try
        {
            // The generated source documents are packaged under Assets/Source.
            await using var stream = await FileSystem.OpenAppPackageFileAsync("Assets/Source/" + sample.Route + ".html");
            using var reader = new StreamReader(stream);
            var html = await reader.ReadToEndAsync();
            if (_webView != view || _sample != sample) return;
            view.Source = new HtmlWebViewSource { Html = html.TrimStart('﻿') };
        }
        catch (Exception ex)
        {
            if (_webView != view) return;
            SourceStatus.Text = "Unable to load source for this sample. Regenerate the source assets and check WebView availability.";
            SourceStatus.IsVisible = true;
            Console.WriteLine($"[SourceViewer] {sample.Route}: {ex}");
            SourceViewHost.Children.Clear();
            _webView = null;
        }
    }

    private async void OnRequestedThemeChanged(object sender, AppThemeChangedEventArgs args)
    {
        if (_webView != null) await ApplySourceThemeAsync(_webView);
    }

    private async Task ApplySourceThemeAsync(WebView view)
    {
        try
        {
            var theme = Application.Current?.RequestedTheme == AppTheme.Dark ? "dark" : "light";
            await view.EvaluateJavaScriptAsync("document.documentElement.dataset.theme = '" + theme + "';");
        }
        catch (Exception ex)
        {
            // A theme change can race the WebView's initial navigation or teardown.
            Console.WriteLine($"[SourceViewer] Theme: {ex.Message}");
        }
    }

    protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        base.OnNavigatedFrom(args);
        // A page another page was pushed over keeps its sample, to come back to; one taken off the
        // stack lets its sample go, as the WinUI frame does when it leaves a page.
        if (Navigation.NavigationStack.Contains(this)) return;
        if (Application.Current != null) Application.Current.RequestedThemeChanged -= OnRequestedThemeChanged;
        _sample = null;
        _webView = null;
        SourceViewHost.Children.Clear();
        SampleContent.Content = null;
    }
}
