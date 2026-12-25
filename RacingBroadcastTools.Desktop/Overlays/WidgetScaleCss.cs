using System.Globalization;

namespace RacingBroadcastTools.Desktop.Overlays;

public static class WidgetScaleCss
{
    public static string Zoom(int percent) => (percent / 100m).ToString("0.##", CultureInfo.InvariantCulture);
}
