using System.Windows.Forms;
using RacingBroadcastTools.Application.Overlays.Layout;

namespace RacingBroadcastTools.Desktop.Shell;

internal sealed class OverlayWindowController : IDisposable
{
    private readonly IOverlayLayout layout;
    private readonly IUiDispatcher ui;
    private readonly IWebViewEnvironmentProvider environments;

    private OverlayForm? overlay;
    private bool wasEditing;

    public OverlayWindowController(IOverlayLayout layout, IUiDispatcher ui, IWebViewEnvironmentProvider environments)
    {
        this.layout = layout;
        this.ui = ui;
        this.environments = environments;
    }

    public void Start() => layout.Changed += OnLayoutChanged;

    public void Dispose()
    {
        layout.Changed -= OnLayoutChanged;
        overlay?.Close();
        overlay?.Dispose();
        overlay = null;
    }

    private void OnLayoutChanged() => ui.Post(Apply);

    private void Apply()
    {
        if (!layout.AnyVisible)
        {
            overlay?.Hide();
            wasEditing = false;
            return;
        }

        overlay ??= new OverlayForm(environments, Screen.PrimaryScreen!);
        overlay.SetInteractive(layout.IsEditing);

        if (!overlay.Visible)
            overlay.Show();

        if (layout.IsEditing && !wasEditing)
            overlay.Activate();

        wasEditing = layout.IsEditing;
    }
}
