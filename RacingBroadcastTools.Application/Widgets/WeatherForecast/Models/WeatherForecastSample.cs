using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Widgets.WeatherForecast.Models;

public class WeatherForecastSample
{
    public SessionType SessionType { get; set; }
    public byte TimeOffset { get; set; }
    public Weather Weather { get; set; }
    public byte RainPercentage { get; set; }
}
