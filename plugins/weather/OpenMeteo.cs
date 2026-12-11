// The weather service: Open-Meteo (open-meteo.com), free for non-commercial use with no key, its data under CC BY 4.0
// (the view credits it). Plain HTTP, so no certificate authorities are needed on the console. The answers are read
// with Silverdash's JsonReader (the app has no System.Text.Json) into the plain records below; Forecast.cs turns
// them into what the view shows.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using Silverdash360.Core;
using System.Threading;
using System.Threading.Tasks;

using Json = System.Collections.Generic.IDictionary<string, object>;

namespace WeatherPlugin;

/// <summary>A place to show the weather for.</summary>
public sealed record City(string Name, string Country, double Latitude, double Longitude);

/// <summary>The weather now, one hour, or one day: what Open-Meteo sends, in its units (°C, km/h, %).</summary>
public sealed record Reading(DateTime Time, int Code, bool IsDay, double Temperature, int RainChance);

public sealed record DayReading(DateTime Date, int Code, double High, double Low, int RainChance, DateTime Sunrise,
    DateTime Sunset);

public sealed record Report(City City, DateTime LocalTime, Reading Now, double FeelsLike, int Humidity, double Wind,
    double WindDirection, IReadOnlyList<Reading> Hours, IReadOnlyList<DayReading> Days);

public static class OpenMeteo
{
    static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    /// <summary>The weather now, the next 24 hours and the next 7 days at a place, in the place's own time.</summary>
    public static async Task<Report> ForecastAsync(City city, CancellationToken cancel = default)
    {
        string address = FormattableString.Invariant(
            $"http://api.open-meteo.com/v1/forecast?latitude={city.Latitude:0.####}&longitude={city.Longitude:0.####}") +
            "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,wind_direction_10m,weather_code,is_day" +
            "&hourly=temperature_2m,weather_code,precipitation_probability,is_day&forecast_hours=24" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,sunrise,sunset" +
            "&forecast_days=7&timezone=auto";
        return Parse(city, await GetAsync(address, cancel));
    }

    /// <summary>The best match for a place's name, or null when there's none.</summary>
    public static async Task<City> FindAsync(string name, CancellationToken cancel = default)
    {
        string address = "http://geocoding-api.open-meteo.com/v1/search?count=1&format=json&name=" +
            Uri.EscapeDataString(name.Trim());
        Json root = await GetAsync(address, cancel);
        if (!root.TryGetValue("results", out object found) || found is not List<object> results || results.Count == 0)
            return null;
        var place = (Json)results[0];
        return new City(JsonReader.String(place, "name"), JsonReader.String(place, "country") ?? "",
            JsonReader.Number(place, "latitude", 0), JsonReader.Number(place, "longitude", 0));
    }

    static async Task<Json> GetAsync(string address, CancellationToken cancel)
    {
        string text = await Http.GetStringAsync(address, cancel);
        return JsonReader.Parse(text) as Json ?? throw new FormatException("not a JSON object");
    }

    /// <summary>Reads a forecast answer.</summary>
    public static Report Parse(City city, Json root)
    {
        Json now = Block(root, "current");
        DateTime time = Time(now["time"]);

        Json hourly = Block(root, "hourly");
        List<object> hourTimes = List(hourly, "time");
        var hours = new List<Reading>(hourTimes.Count);
        for (int i = 0; i < hourTimes.Count; i++)
            hours.Add(new Reading(Time(hourTimes[i]), Int(hourly, "weather_code", i), Int(hourly, "is_day", i) == 1,
                Double(hourly, "temperature_2m", i), Int(hourly, "precipitation_probability", i)));

        Json daily = Block(root, "daily");
        List<object> dates = List(daily, "time");
        var days = new List<DayReading>(dates.Count);
        for (int i = 0; i < dates.Count; i++)
            days.Add(new DayReading(Time(dates[i]), Int(daily, "weather_code", i), Double(daily, "temperature_2m_max", i),
                Double(daily, "temperature_2m_min", i), Int(daily, "precipitation_probability_max", i),
                Time(List(daily, "sunrise")[i]), Time(List(daily, "sunset")[i])));

        var reading = new Reading(time, (int)JsonReader.Number(now, "weather_code", 0), JsonReader.Number(now, "is_day", 1) == 1,
            JsonReader.Number(now, "temperature_2m", 0), hours.Count > 0 ? hours[0].RainChance : 0);
        return new Report(city, time, reading, JsonReader.Number(now, "apparent_temperature", 0),
            (int)JsonReader.Number(now, "relative_humidity_2m", 0), JsonReader.Number(now, "wind_speed_10m", 0),
            JsonReader.Number(now, "wind_direction_10m", 0), hours, days);
    }

    static Json Block(Json json, string name) =>
        json.TryGetValue(name, out object value) && value is Json block ? block : throw new FormatException("no " + name);

    static List<object> List(Json json, string name) =>
        json.TryGetValue(name, out object value) && value is List<object> list ? list : throw new FormatException("no " + name);

    // Times come as the place's local time, "2026-12-10T23:30", or a date, "2026-12-10".
    static DateTime Time(object e) =>
        DateTime.Parse((string)e, CultureInfo.InvariantCulture, DateTimeStyles.None);

    // A value the service has no figure for is null: 0 then.
    static double Double(Json block, string name, int i) => List(block, name)[i] is double d ? d : 0;

    static int Int(Json block, string name, int i) => (int)Math.Round(Double(block, name, i));
}
