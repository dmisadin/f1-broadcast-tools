namespace RacingBroadcastTools.Application.Overlays.Layout;

public static class WidgetScale
{
    public const int Default = 100;
    public const int Min = 50;
    public const int Max = 200;
    public const int Step = 5;

    public static int Normalize(int percent)
    {
        var snapped = (int)Math.Round(percent / (double)Step, MidpointRounding.AwayFromZero) * Step;
        return Math.Clamp(snapped, Min, Max);
    }

    public static int Apply(int size, int percent) =>
        (int)Math.Round(size * percent / 100.0, MidpointRounding.AwayFromZero);
}
