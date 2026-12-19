using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Infrastructure.Export.Json;

public sealed record SessionResultJsonDocument(string SessionUid,
                                               int GameId,
                                               int TrackId,
                                               SessionType SessionType,
                                               DateTimeOffset CompletedAt,
                                               IReadOnlyList<SessionResultJsonEntry> Results);

public sealed record SessionResultJsonEntry(string DriverName,
                                            byte RaceNumber,
                                            int TeamId,
                                            SessionType SessionType,
                                            int Position,
                                            int? GridPosition,
                                            short ResultStatus,
                                            int? RaceTimeInMs,
                                            short TimePenalty,
                                            short LapsCompleted,
                                            short? PointsGained,
                                            int? FastestLapInMs,
                                            string? BestTimeTyre,
                                            IReadOnlyList<SessionResultJsonTyreStint> TyreStints);

public sealed record SessionResultJsonTyreStint(string Compound, byte EndLap);
