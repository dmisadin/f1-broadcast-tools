using System.Windows.Forms;

namespace RacingBroadcastTools.Desktop.Shell;

public interface IClipboardService
{
    Task SetTextAsync(string text);
}

internal sealed class ClipboardService : IClipboardService
{
    private readonly IUiDispatcher ui;

    public ClipboardService(IUiDispatcher ui)
    {
        this.ui = ui;
    }

    public Task SetTextAsync(string text) => ui.InvokeAsync(() => Clipboard.SetText(text));
}
