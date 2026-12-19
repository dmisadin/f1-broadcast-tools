using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Domain.Telemetry.Session;

namespace RacingBroadcastTools.Application.State
{
    public class SessionState : StateBase<Session>
    {
        private readonly IDriverDetailsBroadcaster driverDetailsBroadcaster;
        public SessionState(IDriverDetailsBroadcaster driverDetailsBroadcaster)
        {
            this.driverDetailsBroadcaster = driverDetailsBroadcaster;
        }
        protected override void BeforeModelMerged(Session existingModel, Session newModel)
        {
            if (existingModel.Header.SessionUID != newModel.Header.SessionUID)
            {
                AfterModelAdded(newModel);
            }
        }

        protected override void AfterModelAdded(Session newModel)
        {
            this.driverDetailsBroadcaster.UpdateDrivers();
        }
    }
}
