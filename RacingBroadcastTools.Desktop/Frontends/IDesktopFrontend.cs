namespace RacingBroadcastTools.Desktop.Frontends;

public interface IDesktopFrontend
{
    string ServerUrl { get; }

    void ConfigureBuilder(WebApplicationBuilder builder);

    void ConfigureApp(WebApplication app);
}
