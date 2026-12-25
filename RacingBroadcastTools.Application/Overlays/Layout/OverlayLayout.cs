namespace RacingBroadcastTools.Application.Overlays.Layout;

internal sealed class OverlayLayout : IOverlayLayout
{
    private readonly Lock sync = new();
    private WidgetPlacement[] widgets = WidgetCatalog.All
        .Select(descriptor => new WidgetPlacement(descriptor, descriptor.DefaultX, descriptor.DefaultY, IsVisible: false))
        .ToArray();
    private bool isEditing;

    public event Action? Changed;

    public IReadOnlyList<WidgetPlacement> Widgets => widgets;

    public bool AnyVisible => widgets.Any(widget => widget.IsVisible);

    public bool IsEditing => isEditing;

    public WidgetPlacement? Find(string widgetKey) => Array.Find(widgets, widget => widget.Key == widgetKey);

    public void SetVisible(string widgetKey, bool visible)
    {
        Update(widgetKey, placement => placement with { IsVisible = visible });

        if (!AnyVisible)
            SetEditing(false);
    }

    public void MoveTo(string widgetKey, int x, int y)
    {
        Update(widgetKey, placement => KeepOnStage(placement with { X = x, Y = y }));
    }

    public void SetScale(string widgetKey, int scale)
    {
        Update(widgetKey, placement => KeepOnStage(placement with { Scale = WidgetScale.Normalize(scale) }));
    }

    public void Reset(string widgetKey)
    {
        Update(widgetKey, placement => placement with
        {
            X = placement.Descriptor.DefaultX,
            Y = placement.Descriptor.DefaultY,
            Scale = WidgetScale.Default,
        });
    }

    public void SetEditing(bool editing)
    {
        lock (sync)
        {
            var value = editing && widgets.Any(widget => widget.IsVisible);
            if (value == isEditing)
                return;

            isEditing = value;
        }

        Changed?.Invoke();
    }

    private static WidgetPlacement KeepOnStage(WidgetPlacement placement) => placement with
    {
        X = Math.Clamp(placement.X, 0, Math.Max(0, WidgetCatalog.StageWidth - placement.Width)),
        Y = Math.Clamp(placement.Y, 0, Math.Max(0, WidgetCatalog.StageHeight - placement.Height)),
    };

    private void Update(string widgetKey, Func<WidgetPlacement, WidgetPlacement> change)
    {
        lock (sync)
        {
            var index = Array.FindIndex(widgets, widget => widget.Key == widgetKey);
            if (index < 0)
                return;

            var updated = change(widgets[index]);
            if (updated == widgets[index])
                return;

            var copy = (WidgetPlacement[])widgets.Clone();
            copy[index] = updated;
            widgets = copy;
        }

        Changed?.Invoke();
    }
}
