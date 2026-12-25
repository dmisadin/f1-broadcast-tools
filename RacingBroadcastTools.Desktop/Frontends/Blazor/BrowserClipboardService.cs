using Microsoft.JSInterop;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Frontends.Blazor;

internal sealed class BrowserClipboardService : IClipboardService
{
    private readonly IJSRuntime js;

    public BrowserClipboardService(IJSRuntime js)
    {
        this.js = js;
    }

    public async Task<bool> TrySetTextAsync(string text)
    {
        try
        {
            await js.InvokeVoidAsync("navigator.clipboard.writeText", text);
            return true;
        }
        catch (JSException)
        {
            return false;
        }
    }
}
