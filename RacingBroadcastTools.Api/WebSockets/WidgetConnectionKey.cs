namespace RacingBroadcastTools.Api.WebSockets;

public static class WidgetConnectionKey
{
    private const string DemoSuffix = "#demo";

    public static string For(string widgetKey, bool demo) => demo ? widgetKey + DemoSuffix : widgetKey;

    public static (string WidgetKey, bool IsDemo) Parse(string connectionKey) =>
        connectionKey.EndsWith(DemoSuffix, StringComparison.Ordinal)
            ? (connectionKey[..^DemoSuffix.Length], true)
            : (connectionKey, false);
}
