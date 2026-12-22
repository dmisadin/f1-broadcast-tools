namespace RacingBroadcastTools.Desktop.Hosting;

public static class DesktopEndpoints
{
    public const string BaseUrl = "http://localhost:5100";

    public static Uri Home => new(BaseUrl + "/");

    public static string Widget(string widgetKey) => $"{BaseUrl}/widgets/{widgetKey}";

    public static string Overlay => $"{BaseUrl}/overlay";
}
