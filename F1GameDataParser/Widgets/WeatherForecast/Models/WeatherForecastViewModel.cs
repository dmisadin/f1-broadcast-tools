namespace F1GameDataParser.Widgets.WeatherForecast.Models;

public class WeatherForecastViewModel
{
    public IEnumerable<WeatherForecastSample> Samples { get; set; } = new List<WeatherForecastSample>();
    public bool IsNightRace { get; set; }
}
