using F1GameDataParser.Enums;

namespace F1GameDataParser.SessionResults.Models;

public sealed record SessionResultTyreStint(TyreCompoundVisual VisualCompound, TyreCompoundActual ActualCompound, byte EndLap);
