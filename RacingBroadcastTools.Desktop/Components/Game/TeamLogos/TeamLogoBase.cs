using Microsoft.AspNetCore.Components;

namespace RacingBroadcastTools.Desktop.Components.Game.TeamLogos;

public abstract class TeamLogoBase : ComponentBase
{
    [Parameter]
    public string? Color { get; set; }
}
