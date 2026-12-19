using RacingBroadcastTools.Application.SessionResults;
using RacingBroadcastTools.Domain.Telemetry.FinalClassification;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.FinalClassification;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class FinalClassificationHandler : GenericHandler<FinalClassificationPacket, FinalClassification>
    {
        private readonly ISessionResultExportService sessionResultExportService;

        public FinalClassificationHandler(ISessionResultExportService sessionResultExportService)
        {
            this.sessionResultExportService = sessionResultExportService;
        }

        protected override IModelFactory<FinalClassificationPacket, FinalClassification> ModelFactory => new FinalClassificationModelFactory();

        public override void OnReceived(FinalClassificationPacket packet)
        {
            var finalClassificationModel = ModelFactory.ToModel(packet);
            sessionResultExportService.Enqueue(finalClassificationModel);
        }
    }
}
