// The Weather plugin's page (from the ADK's WeatherApp sample): the code behind MainView.axaml. It makes the model, sets it as the DataContext the bindings read,
// and turns the controller's buttons into the model's changes: LB and RB (or the D-pad) go through the cities, A
// fetches again, Y finds a city by name. Each city's forecast is kept for ten minutes, so going back to one shows it
// at once.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Adk360.Controls;
using Adk360.Input;
using Adk360.Platform;
using Avalonia.Controls;
using Avalonia.Threading;

namespace WeatherPlugin;

public sealed partial class MainView : UserControl
{
    internal static readonly City[] Cities =
    {
        new("Tokyo", "Japan", 35.6895, 139.6917),
        new("New York", "United States", 40.7143, -74.006),
        new("London", "United Kingdom", 51.5085, -0.1257),
        new("Sydney", "Australia", -33.8679, 151.2073),
        new("Reykjavík", "Iceland", 64.1355, -21.8954),
        new("Cairo", "Egypt", 30.0626, 31.2497),
        new("Rio de Janeiro", "Brazil", -22.9064, -43.1822),
        new("Vancouver", "Canada", 49.2497, -123.1193),
    };

    static readonly TimeSpan KeptFor = TimeSpan.FromMinutes(10);

    readonly WeatherModel model = new(Cities);
    readonly Dictionary<City, (Forecast Forecast, DateTime At)> kept = new();
    CancellationTokenSource fetching;
    bool finding;

    public MainView() : this(0)
    {
    }

    public MainView(int first)
    {
        InitializeComponent();
        IconConverter.Owner = this;
        DataContext = model;
        AddHandler(GamePad.ButtonDownEvent, (object _, GamePadButtonEventArgs e) =>
        {
            switch (e.Button)
            {
                case GamePadButton.LeftShoulder or GamePadButton.DPadLeft: Show(model.Index - 1); break;
                case GamePadButton.RightShoulder or GamePadButton.DPadRight: Show(model.Index + 1); break;
                case GamePadButton.A: _ = Fetch(); break;
                case GamePadButton.Y: _ = Find(); break;
                default: return;
            }
            e.Handled = true;
        });
        Focusable = true;
        FocusHelper.Focus(this);

        if (first > 0 && first < Cities.Length)
            Show(first);
        else
            _ = Fetch();
    }

    /// <summary>Goes to a city: its kept forecast at once, if there is one, and a fresh one if that's old.</summary>
    void Show(int index)
    {
        model.Index = index;
        bool fresh = kept.TryGetValue(model.City, out var k) && DateTime.UtcNow - k.At < KeptFor;
        model.Forecast = k.Forecast;
        model.Status = "";
        FadeIn();
        if (!fresh)
            _ = Fetch();
    }

    /// <summary>Fetches the city's forecast; a fetch for a city left meanwhile is dropped.</summary>
    async Task Fetch()
    {
        fetching?.Cancel();
        var mine = fetching = new CancellationTokenSource();
        City city = model.City;
        model.IsBusy = true;
        model.Status = model.HasForecast ? "Updating…" : $"Fetching the weather for {city.Name}…";
        try
        {
            Report report = await OpenMeteo.ForecastAsync(city, mine.Token);
            var forecast = new Forecast(report);
            kept[city] = (forecast, DateTime.UtcNow);
            if (mine.IsCancellationRequested || model.City != city)
                return;
            bool first = !model.HasForecast;
            model.Forecast = forecast;
            model.Status = "";
            if (first)
                FadeIn();
        }
        catch (Exception e) when (!mine.IsCancellationRequested)
        {
            model.Status = model.HasForecast
                ? "Couldn't update: A tries again."
                : $"Couldn't fetch the weather for {city.Name}: {e.GetBaseException().Message}\nA tries again.";
        }
        catch (Exception)
        {
        }
        finally
        {
            if (fetching == mine)
                model.IsBusy = false;
        }
    }

    /// <summary>Asks for a city's name on the console's keyboard, looks it up and goes to it.</summary>
    async Task Find()
    {
        if (finding || !Guide.IsAvailable)
            return;
        finding = true;
        try
        {
            string name = await Guide.ShowKeyboardAsync("Find a city", "Type the name of a city or a town.", "", 60);
            if (string.IsNullOrWhiteSpace(name))
                return;
            model.Status = $"Looking for {name}…";
            City city = await OpenMeteo.FindAsync(name);
            if (city is null)
            {
                model.Status = $"No place called \"{name}\" was found.";
                return;
            }
            model.Go(city);
            Show(model.Index);
        }
        catch (Exception e)
        {
            model.Status = "Couldn't look it up: " + e.GetBaseException().Message;
        }
        finally
        {
            finding = false;
        }
    }

    void FadeIn()
    {
        ForecastPanel.Opacity = 0;
        Dispatcher.UIThread.Post(() => ForecastPanel.Opacity = 1, DispatcherPriority.Background);
    }
}
