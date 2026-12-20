using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.SessionResults.Models;

public sealed record SessionResultTyreStint(TyreCompoundVisual VisualCompound, TyreCompoundActual ActualCompound, byte EndLap);
