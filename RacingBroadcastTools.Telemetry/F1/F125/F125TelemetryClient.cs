using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using RacingBroadcastTools.Telemetry.F1.F125.Handlers;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.CarDamage;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.CarStatus;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.CarTelemetry;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Event;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.FinalClassification;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Lap;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.LobbyInfo;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Motion;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Participants;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Session;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.SessionHistory;
using RacingBroadcastTools.Telemetry.GameSwitch;

namespace RacingBroadcastTools.Telemetry.F1.F125
{
    public class F125TelemetryClient : TelemetryClientBase<PacketHeader, PacketType>
    {
        private readonly MotionHandler _motionHandler;
        private readonly SessionHandler _sessionHandler;
        private readonly LapHandler _lapHandler;
        private readonly EventsHandler _eventsHandler;
        private readonly ParticipantsHandler _participantsHandler;
        private readonly CarTelemetryHandler _carTelemetryHandler;
        private readonly CarStatusHandler _carStatusHandler;
        private readonly FinalClassificationHandler _finalClassificationHandler;
        private readonly CarDamageHandler _carDamageHandler;
        private readonly LobbyInfoHandler _lobbyInfoHandler;
        private readonly SessionHistoryHandler _sessionHistoryHandler;

        public F125TelemetryClient(MotionHandler motionHandler,
                                    SessionHandler sessionHandler, 
                                    LapHandler lapHandler,
                                    EventsHandler eventsHandler,
                                    ParticipantsHandler participantsHandler,
                                    CarTelemetryHandler carTelemetryHandler,
                                    CarStatusHandler carStatusHandler,
                                    FinalClassificationHandler finalClassificationHandler,
                                    CarDamageHandler carDamageHandler,
                                    LobbyInfoHandler lobbyInfoHandler,
                                    SessionHistoryHandler sessionHistoryHandler,
                                    ILogger<F125TelemetryClient> logger)
            : base(TelemetryPorts.Default, PacketFormat.F125, logger)
        {
            _motionHandler = motionHandler;
            _sessionHandler = sessionHandler;
            _lapHandler = lapHandler;
            _eventsHandler = eventsHandler;
            _participantsHandler = participantsHandler;
            _carTelemetryHandler = carTelemetryHandler;
            _carStatusHandler = carStatusHandler;
            _finalClassificationHandler = finalClassificationHandler;
            _carDamageHandler = carDamageHandler;
            _lobbyInfoHandler = lobbyInfoHandler;
            _sessionHistoryHandler = sessionHistoryHandler;
        }

        protected override bool ShouldProcessPacket(PacketHeader header, out PacketType packetId)
        {
            packetId = header.packetId;
            return header.packetFormat == PacketFormat;
        }

        protected override void ParseAndDispatchPacket(byte[] data, PacketType packetId)
        {
            switch (packetId)
            {
                case PacketType.MOTION:
                    var motion = ByteArrayToStruct<MotionPacket>(data);
                    _motionHandler.OnReceived(motion);
                    break;
                case PacketType.SESSION:
                    var session = ByteArrayToStruct<SessionPacket>(data);
                    _sessionHandler.OnReceived(session);
                    break;
                case PacketType.LAP_DATA:
                    var lapData = ByteArrayToStruct<LapPacket>(data);
                    _lapHandler.OnReceived(lapData);
                    break;
                case PacketType.EVENT:
                    var evt = ByteArrayToStruct<EventPacket>(data);
                    _eventsHandler.OnReceived(evt);
                    break;
                case PacketType.PARTICIPANTS:
                    var participants = ByteArrayToStruct<ParticipantsPacket>(data);
                    _participantsHandler.OnReceived(participants);
                    break;
                case PacketType.CAR_TELEMETRY:
                    var carTelemetry = ByteArrayToStruct<CarTelemetryPacket>(data);
                    _carTelemetryHandler.OnReceived(carTelemetry);
                    break;
                case PacketType.CAR_STATUS:
                    var carStatus = ByteArrayToStruct<CarStatusPacket>(data);
                    _carStatusHandler.OnReceived(carStatus);
                    break;
                case PacketType.FINAL_CLASSIFICATION:
                    var finalClassification = ByteArrayToStruct<FinalClassificationPacket>(data);
                    _finalClassificationHandler.OnReceived(finalClassification);
                    break;
                case PacketType.CAR_DAMAGE:
                    var carDamage = ByteArrayToStruct<CarDamagePacket>(data);
                    _carDamageHandler.OnReceived(carDamage);
                    break;
                case PacketType.LOBBY_INFO:
                    var lobbyInfo = ByteArrayToStruct<LobbyInfoPacket>(data);
                    _lobbyInfoHandler.OnReceived(lobbyInfo);
                    break;
                case PacketType.SESSION_HISTORY:
                    var sessionHistory = ByteArrayToStruct<SessionHistoryPacket>(data);
                    _sessionHistoryHandler.OnReceived(sessionHistory);
                    break;
            }
        }

        protected override bool OnHeaderRecieved(PacketHeader header)
        {
            return GameDetector.DetectPacketFormatChange(header.packetFormat);
        }
    }
}