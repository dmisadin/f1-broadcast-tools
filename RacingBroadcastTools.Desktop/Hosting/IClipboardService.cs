namespace RacingBroadcastTools.Desktop.Hosting;

public interface IClipboardService
{
    Task<bool> TrySetTextAsync(string text);
}
