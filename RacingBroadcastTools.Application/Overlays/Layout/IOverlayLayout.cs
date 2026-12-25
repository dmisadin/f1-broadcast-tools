namespace RacingBroadcastTools.Application.Overlays.Layout;

public sealed record WidgetPlacement(WidgetDescriptor Descriptor, int X, int Y, bool IsVisible, int Scale = WidgetScale.Default)
{
    public string Key => Descriptor.Key;

    public int Width => WidgetScale.Apply(Descriptor.Width, Scale);

    public int Height => WidgetScale.Apply(Descriptor.Height, Scale);
}

public interface IOverlayLayout
{
    event Action? Changed;

    IReadOnlyList<WidgetPlacement> Widgets { get; }
    bool AnyVisible { get; }
    bool IsEditing { get; }

    WidgetPlacement? Find(string widgetKey);
    void SetVisible(string widgetKey, bool visible);
    void MoveTo(string widgetKey, int x, int y);
    void SetScale(string widgetKey, int scale);
    void Reset(string widgetKey);
    void SetEditing(bool editing);
}
