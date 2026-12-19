using RacingBroadcastTools.Domain.Telemetry.Event;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Event;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Telemetry.F1.F125.ModelFactories
{
    public class EventModelFactory : ModelFactoryBase<EventPacket, Event>
    {
        public override Expression<Func<EventPacket, Event>> ToModelExpression()
        {
            return packet => new Event
            {
                Header = HeaderExpressionCompiled.Invoke(packet.header),
                EventStringCode = NullTerminatedASCIIToString(packet.eventStringCode), // is this optimized ?
                EventDetails = EventDetailsExpression(NullTerminatedASCIIToString(packet.eventStringCode)).Compile().Invoke(packet.eventDetails),
            };
        }

        public Expression<Func<EventData, EventDetails<IEvent>>> EventDetailsExpression(string eventCode)
        {
            return packet => new EventDetails<IEvent>
            {
                Details =
                    eventCode == EventCodes.FastestLap
                        ? new Domain.Telemetry.Event.FastestLap
                        {
                            VehicleIdx = packet.fastestLap.vehicleIdx,
                            LapTime = packet.fastestLap.lapTime
                        }
                    : eventCode == EventCodes.Retirement
                        ? new Domain.Telemetry.Event.Retirement
                        {
                            VehicleIdx = packet.retirement.vehicleIdx,
                            Reason = packet.retirement.reason,
                        }
                    : eventCode == EventCodes.TeamMateInPits
                        ? new Domain.Telemetry.Event.TeamMateInPits
                        {
                            VehicleIdx = packet.teamMateInPits.vehicleIdx
                        }
                    : eventCode == EventCodes.RaceWinner
                        ? new Domain.Telemetry.Event.RaceWinner
                        {
                            VehicleIdx = packet.raceWinner.vehicleIdx
                        }
                    : eventCode == EventCodes.PenaltyIssued
                        ? new Domain.Telemetry.Event.Penalty
                        {
                            PenaltyType = packet.penalty.penaltyType,
                            InfringementType = packet.penalty.infringementType,
                            VehicleIdx = packet.penalty.vehicleIdx,
                            OtherVehicleIdx = packet.penalty.otherVehicleIdx,
                            Time = packet.penalty.time,
                            LapNum = packet.penalty.lapNum,
                            PlacesGained = packet.penalty.placesGained
                        }
                    : eventCode == EventCodes.SpeedTrapTriggered
                        ? new Domain.Telemetry.Event.SpeedTrap
                        {
                            VehicleIdx = packet.speedTrap.vehicleIdx,
                            Speed = packet.speedTrap.speed,
                            IsOverallFastestInSession = packet.speedTrap.isOverallFastestInSession,
                            IsDriverFastestInSession = packet.speedTrap.isDriverFastestInSession,
                            FastestVehicleIdxInSession = packet.speedTrap.fastestVehicleIdxInSession,
                            FastestSpeedInSession = packet.speedTrap.fastestSpeedInSession
                        }
                    : eventCode == EventCodes.StartLights
                        ? new Domain.Telemetry.Event.StartLights
                        {
                            NumLights = packet.startLights.numLights
                        }
                    : eventCode == EventCodes.DriveThroughServed
                        ? new Domain.Telemetry.Event.DriveThroughPenaltyServed
                        {
                            VehicleIdx = packet.driveThroughPenaltyServed.vehicleIdx
                        }
                    : eventCode == EventCodes.StopGoServed
                        ? new Domain.Telemetry.Event.StopGoPenaltyServed
                        {
                            VehicleIdx = packet.stopGoPenaltyServed.vehicleIdx
                        }
                    : eventCode == EventCodes.Flashback
                        ? new Domain.Telemetry.Event.Flashback
                        {
                            FlashbackFrameIdentifier = packet.flashback.flashbackFrameIdentifier,
                            FlashbackSessionTime = packet.flashback.flashbackSessionTime
                        }
                    : eventCode == EventCodes.ButtonStatus
                        ? new Domain.Telemetry.Event.Buttons
                        {
                            ButtonStatus = packet.buttons.buttonStatus
                        }
                    : eventCode == EventCodes.Overtake
                        ? new Domain.Telemetry.Event.Overtake
                        {
                            OvertakingVehicleIdx = packet.overtake.overtakingVehicleIdx,
                            BeingOvertakenVehicleIdx = packet.overtake.beingOvertakenVehicleIdx
                        }
                    : eventCode == EventCodes.DrsDisabled
                        ? new Domain.Telemetry.Event.DrsDisabled
                        {
                            DRSDisabledReason = packet.drsDisabled.reason
                        }
                    : eventCode == EventCodes.SafetyCar 
                        ? new Domain.Telemetry.Event.SafetyCar
                        {
                            SafetyCarType = packet.safetyCar.safetyCarType,
                            EventType = packet.safetyCar.eventType
                        }
                    : null
            };
        }
    }
}
