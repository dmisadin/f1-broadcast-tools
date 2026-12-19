using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.Widgets.WeatherForecast.Models;

namespace RacingBroadcastTools.Application.Widgets.WeatherForecast;

public class WeatherForecastWidget : IWidget<WeatherForecastViewModel>
{
    public const string WidgetKey = "weather-forecast";

    private readonly SessionState sessionState;

    public WeatherForecastWidget(SessionState sessionState)
    {
        this.sessionState = sessionState;
    }

    public string Key => WidgetKey;

    public WeatherForecastViewModel? GetViewModel()
    {
        var sessionState = this.sessionState?.State;

        if (sessionState == null)
            return null;

        var timeOfDayInHours = sessionState.TimeOfDay / 60.0f;

        return new WeatherForecastViewModel
        {
            Samples = sessionState.WeatherForecastSamples
                        .Take(sessionState.NumWeatherForecastSamples)
                        .Select(s => new WeatherForecastSample
                        {
                            SessionType = s.SessionType,
                            TimeOffset = s.TimeOffset,
                            Weather = s.Weather,
                            RainPercentage = s.RainPercentage
                        }),
            IsNightRace = (timeOfDayInHours >= 18 && timeOfDayInHours < 24) || (timeOfDayInHours >= 0 &&  timeOfDayInHours < 6)
        };
    }
}
