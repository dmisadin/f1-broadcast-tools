namespace RacingBroadcastTools.Desktop.Frontends;

public sealed record ShellPages(string MainUrl, string OverlayUrl, string LayoutSocketUrl);

public interface IFrontendPages
{
    Task<ShellPages> GetAsync(CancellationToken cancellationToken);
}
