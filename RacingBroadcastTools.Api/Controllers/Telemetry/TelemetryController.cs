using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Telemetry.GameSwitch;

namespace RacingBroadcastTools.Api.Controllers.Telemetry;

[ApiController]
[Route("api/telemetry")]
public class TelemetryController : ControllerBase
{
    private readonly IGameManager gameManager;

    public TelemetryController(IGameManager gameManager)
    {
        this.gameManager = gameManager;
    }

    [HttpGet("status")]
    public TelemetryStatusDto Status() => TelemetryStatusDto.From(gameManager.Status);

    [HttpPost("retry")]
    public TelemetryRetryResult Retry()
    {
        var retried = gameManager.Retry();
        return new TelemetryRetryResult(retried, TelemetryStatusDto.From(gameManager.Status));
    }
}

public sealed record TelemetryStatusDto(string State, string? Game, int Port, string? Error)
{
    public static TelemetryStatusDto From(TelemetryStatus status) => new(
        status.State.ToString(),
        status.Format is { } format ? $"F1 {(int)format % 100}" : null,
        status.Port,
        status.Error);
}

public sealed record TelemetryRetryResult(bool Retried, TelemetryStatusDto Status);
