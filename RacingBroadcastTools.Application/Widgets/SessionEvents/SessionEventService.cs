using RacingBroadcastTools.Application.Common.Utility;
using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.Widgets.SessionEvents.Models;
using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Telemetry.Event;

namespace RacingBroadcastTools.Application.Widgets.SessionEvents
{
    public class SessionEventService : ISessionEventService
    {
        public const string WidgetKey = "session-events";

        private readonly LapState lapState;
        private readonly IWidgetEventBroadcaster widgetEventBroadcaster;
        private readonly IDriverOverrideService driverOverrideService;

        public SessionEventService(LapState lapState,
                                IWidgetEventBroadcaster widgetEventBroadcaster,
                                IDriverOverrideService driverOverrideService)
        {
            this.lapState = lapState;
            this.widgetEventBroadcaster = widgetEventBroadcaster;
            this.driverOverrideService = driverOverrideService;
        }

        public void HandlePenaltyTracking(Penalty penalty, GameYear gameYear)
        {
            // Note: In F1 23, you can't serve 10s time penalty, only 5s. Tested in 50% race.
            if (penalty.Time != 5)
                return;

            lock (lapState.Lock)
            {
                if (!lapState.State.TryGetValue(penalty.VehicleIdx, out var driverLapData))
                    return;

                driverLapData?.UnservedPenalties.Enqueue(penalty.Time);
            }
        }

        public void HandleSessionEvents(Event sessionEvent)
        {
            var id = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            switch (sessionEvent.EventDetails.Details)
            {
                case FastestLap fastestLap:
                    HandleFastestLap(fastestLap, id);
                    break;
                case Retirement retirement:
                    HandleRetirement(retirement, id);
                    break;
                case DrsDisabled drsDisabled:
                    HandleDrsDisabled(drsDisabled, id);
                    break;
                case DriveThroughPenaltyServed driveThroughPenaltyServed:
                    HandleDriveThroughPenaltyServed(driveThroughPenaltyServed, id);
                    break;
                case StopGoPenaltyServed stopGoPenaltyServed:
                    HandleStopGoPenaltyServed(stopGoPenaltyServed, id);
                    break;
                case Penalty penalty:
                    HandlePenaltyIssued(penalty, id);
                    break;
                case SafetyCar safetyCar:
                    HandleSafetyCar(safetyCar, id);
                    break;
                default:
                    HandleSimpleEvents(sessionEvent, id);
                    break;
            }
        }

        private void HandleFastestLap(FastestLap fastestLap, long id)
        {
            var driver = driverOverrideService.GetDriverBasicDetails(fastestLap.VehicleIdx);

            if (driver is null)
                return;

            var eventModel = new SessionEventViewModel
            {
                Id = id,
                Driver = driver,
                Title = $"New Fastest Lap of the Session",
                Description = $"{driver.Name} - {TimeUtility.SecondsToTime(fastestLap.LapTime)}"
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }

        private void HandleRetirement(Retirement retirement, long id)
        {
            var driver = driverOverrideService.GetDriverBasicDetails(retirement.VehicleIdx);

            if (driver is null)
                return;

            string? description = retirement.Reason >= ResultReason.Retired ? retirement.Reason?.GetLabel() : null;

            var eventModel = new SessionEventViewModel
            {
                Id = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Driver = driver,
                Title = $"{driver.Name} retired.",
                Description = description
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }

        private void HandleDrsDisabled(DrsDisabled drsDisabled, long id)
        {
            var eventModel = new SessionEventViewModel
            {
                Id = id,
                Title = "DRS has been disabled.",
                Description = drsDisabled.DRSDisabledReason.ToString()
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }

        private void HandleDriveThroughPenaltyServed(DriveThroughPenaltyServed driveThroughPenaltyServed, long id)
        {
            var driver = driverOverrideService.GetDriverBasicDetails(driveThroughPenaltyServed.VehicleIdx);

            if (driver is null)
                return;

            var eventModel = new SessionEventViewModel
            {
                Id = id,
                Driver = driver,
                Title = $"{driver.Name} has served a Drive-Through penalty."
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }

        private void HandleStopGoPenaltyServed(StopGoPenaltyServed stopGoPenaltyServed, long id)
        {
            var driver = driverOverrideService.GetDriverBasicDetails(stopGoPenaltyServed.VehicleIdx);

            if (driver is null)
                return;

            var eventModel = new SessionEventViewModel
            {
                Id = id,
                Driver = driver,
                Title = $"{driver.Name} has served a Stop-Go penalty."
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }

        private void HandlePenaltyIssued(Penalty penalty, long id)
        {
            var driver = driverOverrideService.GetDriverBasicDetails(penalty.VehicleIdx);

            if (driver is null)
                return;

            string title = "";

            switch (penalty.PenaltyType)
            {
                case PenaltyType.DriveThrough:
                    title = $"{driver.Name} has received a drive-through penalty";
                    break;
                //case PenaltyType.StopGo: // Bugged as of: 28.10.2025.
                //    title = $"{driver.Name} has received a stop-go penalty";
                //    break;
                case PenaltyType.GridPenalty:
                    title = $"{driver.Name} has received a grid-drop penalty";
                    break;
                case PenaltyType.StopGo:
                case PenaltyType.TimePenalty:
                    title = $"{driver.Name} has received a {penalty.Time}s time penalty";
                    break;
                case PenaltyType.Disqualified:
                    title = $"{driver.Name} has been disqualified";
                    break;
                case PenaltyType.RemovedFromFormationLap:
                    title = $"{driver.Name} has been removed from the formation lap";
                    break;
                case PenaltyType.ParkedTooLongTimer: // je li ovo samo za timer ili bas penal?
                    title = $"{driver.Name} has been parked for too long";
                    break;
                case PenaltyType.TyreRegulations:
                    title = $"{driver.Name} has breached tyre regulations";
                    break;
                //case PenaltyType.Retired:
                //    title = $"{driver.Name} has retired";
                //    break;
                case PenaltyType.BlackFlagTimer: // je li ovo samo za timer ili bas penal?
                    title = $"{driver.Name} has received black flag";
                    break;
                default:
                    return;
            }

            var eventModel = new SessionEventViewModel
            {
                Id = id,
                Driver = driver,
                Title = title,
                Description = penalty.InfringementType.GetLabel()
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }

        private void HandleSafetyCar(SafetyCar safetyCar, long id)
        {
            string eventType;
            if (safetyCar.EventType == SafetyCarEventType.Deployed)
                eventType = "has been deployed";
            else if (safetyCar.EventType == SafetyCarEventType.Returning)
                eventType = "is returning";
            else
                return;

            var eventModel = new SessionEventViewModel
            {
                Id = id,
                Title = $"{safetyCar.SafetyCarType.GetLabel()} {eventType}"
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }

        private void HandleSimpleEvents(Event sessionEvent, long id)
        {
            var eventMessage = sessionEvent.EventStringCode switch
            {
                    EventCodes.DrsEnabled => "DRS enabled.",
                    // TODO: Implement older games events that have no details (like SCAR)
                    _ => null
            };

            if (eventMessage is null)
                return;

            var eventModel = new SessionEventViewModel
            {
                Id = id,
                Title = eventMessage
            };

            widgetEventBroadcaster.BroadcastEvent(WidgetKey, eventModel);
        }
    }
}
