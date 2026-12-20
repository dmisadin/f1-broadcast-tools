using RacingBroadcastTools.Domain.Constants;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Widgets.TyreStintComparison.Models;

public class TyreStint
{
    public string TyreCompound { get; set; } = string.Empty;
    public string TyreColor { get; set; } = Tyres.Colors.GetValueOrDefault(TyreCompoundVisual.Hard) ?? "#fff";
    public byte StartLap { get; set; } = 1;
    public byte? EndLap { get; set; }
    public byte Duration { get; set; }
}
