using F1GameDataParser.Enums;
using F1GameDataParser.ViewModels.Enums;

namespace F1GameDataParser.Widgets.Stopwatch.Models
{
    public class StopwatchCar
    {
        public byte VehicleIdx { get; set; }
        public byte Position { get; set; } // Lap
        public string LastLapTime { get; set; } // SessionHistory.LapHistory
        public string CurrentTime { get; set; } // SessionHistory.LapHistory
        public bool IsLapValid { get; set; } // SessionHistory.LapHistory
        public int LapProgress { get; set; } // Lap
        public string TyreCompoundVisual { get; set; } // CarStatus

        public SectorTimeStatus? Sector1TimeStatus { get; set; } 
        public SectorTimeStatus? Sector2TimeStatus { get; set; }
        public SectorTimeStatus? Sector3TimeStatus { get; set; }
        public SectorTimeStatus? LapTimeStatus { get; set; }

        public string? Sector1GapToLeader { get; set; }
        public SectorTimeStatus ? Sector1TimeStatusRelativeToPole { get; set; }
        public string? Sector2GapToLeader { get; set; }
        public SectorTimeStatus? Sector2TimeStatusRelativeToPole { get; set; }
        public string? Sector3GapToLeader { get; set; }
        public string? LapGapToLeader { get; set; }
        public SectorTimeStatus? LapTimeStatusRelativeToPole { get; set; }
    }
}
