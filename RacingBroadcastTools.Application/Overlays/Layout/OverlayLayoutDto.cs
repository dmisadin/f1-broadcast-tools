namespace RacingBroadcastTools.Application.Overlays.Layout;

public sealed record OverlayLayoutDto(
    int StageWidth,
    int StageHeight,
    int ScaleMin,
    int ScaleMax,
    int ScaleStep,
    int ScaleDefault,
    bool IsEditing,
    bool AnyVisible,
    IReadOnlyList<WidgetPlacementDto> Widgets)
{
    public static OverlayLayoutDto From(IOverlayLayout layout) => new(
        WidgetCatalog.StageWidth,
        WidgetCatalog.StageHeight,
        WidgetScale.Min,
        WidgetScale.Max,
        WidgetScale.Step,
        WidgetScale.Default,
        layout.IsEditing,
        layout.AnyVisible,
        layout.Widgets.Select(WidgetPlacementDto.From).ToList());
}

public sealed record WidgetPlacementDto(
    string Key,
    string DisplayName,
    int BaseWidth,
    int BaseHeight,
    int Width,
    int Height,
    int X,
    int Y,
    int Scale,
    bool IsVisible)
{
    public static WidgetPlacementDto From(WidgetPlacement placement) => new(
        placement.Key,
        placement.Descriptor.DisplayName,
        placement.Descriptor.Width,
        placement.Descriptor.Height,
        placement.Width,
        placement.Height,
        placement.X,
        placement.Y,
        placement.Scale,
        placement.IsVisible);
}
