using RacingBroadcastTools.Domain.Enums;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F123.Packets.Lap
{

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct LapData
    {
        public uint lastLapTimeInMS;
        public uint currentLapTimeInMS;
        public ushort sector1TimeInMS; // Sector 1 time in milliseconds
        public byte sector1TimeMinutes; // Sector 1 whole minute part
        public ushort sector2TimeInMS; // Sector 2 time in milliseconds
        public byte sector2TimeMinutes; // Sector 2 whole minute part

        public ushort deltaToCarInFrontInMS;
        public ushort deltaToRaceLeaderInMS;

        public float lapDistance; // Distance vehicle is around current lap in metres – could be negative if line hasn’t been crossed yet
        public float totalDistance; // Total distance travelled in session in metres – could be negative if line hasn’t been crossed yet
        public float safetyCarDelta;

        public byte carPosition;
        public byte currentLapNum;
        public PitStatus pitStatus;
        public byte numPitStops;
        public Sector sector;
        public LapValidity currentLapInvalid;
        public byte penalties; // Accumulated time penalties in seconds to be added
        public byte totalWarnings; // Accumulated number of warnings issued
        public byte cornerCuttingWarnings; // Accumulated number of corner cutting warnings issued
        public byte numUnservedDriveThroughPens;
        public byte numUnservedStopGoPens;
        public byte gridPosition;
        public DriverStatus driverStatus;
        public ResultStatus resultStatus;
        public ActiveState pitLaneTimerActive;
        public ushort pitLaneTimeInLaneInMS; // If active, the current time spent in the pit lane in ms
        public ushort pitStopTimerInMS; // Time of the actual pit stop in ms
        public byte pitStopShouldServePen; // Whether the car should serve a penalty at this stop
    }
}
