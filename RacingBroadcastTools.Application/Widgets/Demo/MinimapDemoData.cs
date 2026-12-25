using RacingBroadcastTools.Application.Widgets.Minimap;
using RacingBroadcastTools.Application.Widgets.Minimap.Models;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Widgets.Demo;

internal sealed class MinimapDemoData : IDemoDataProvider<MinimapViewModel>
{
    private static readonly (float X, float Y)[] MelbourneLine =
    [
        (27.12f, 63.71f), (29.20f, 65.35f), (31.28f, 66.98f), (33.36f, 68.62f), (35.44f, 70.25f), (37.53f, 71.89f),
        (39.61f, 73.53f), (41.69f, 75.16f), (43.77f, 76.80f), (45.85f, 78.43f), (47.94f, 80.07f), (50.02f, 81.70f),
        (52.10f, 83.34f), (54.18f, 84.97f), (56.26f, 86.61f), (58.35f, 88.25f), (60.43f, 89.88f), (62.51f, 91.52f),
        (64.81f, 92.86f), (67.49f, 92.66f), (69.36f, 90.85f), (71.11f, 88.93f), (73.25f, 87.57f), (75.04f, 89.44f),
        (76.60f, 91.50f), (78.16f, 93.55f), (79.71f, 95.60f), (81.46f, 97.52f), (83.98f, 98.31f), (86.63f, 97.62f),
        (89.25f, 96.81f), (91.86f, 96.01f), (94.48f, 95.21f), (97.10f, 94.40f), (98.09f, 92.43f), (97.23f, 90.07f),
        (96.31f, 87.73f), (95.39f, 85.38f), (94.46f, 83.04f), (93.54f, 80.70f), (92.62f, 78.36f), (91.69f, 76.02f),
        (90.51f, 73.78f), (88.88f, 71.78f), (86.92f, 70.02f), (84.71f, 68.52f), (82.51f, 67.03f), (80.30f, 65.53f),
        (78.10f, 64.03f), (75.87f, 62.56f), (73.21f, 62.17f), (70.47f, 62.54f), (67.74f, 62.89f), (65.21f, 62.11f),
        (63.02f, 60.60f), (60.83f, 59.08f), (58.64f, 57.56f), (56.51f, 55.98f), (54.63f, 54.16f), (53.10f, 52.09f),
        (51.90f, 49.86f), (50.93f, 47.53f), (50.14f, 45.15f), (49.76f, 42.69f), (49.76f, 40.21f), (50.09f, 37.74f),
        (50.71f, 35.33f), (51.53f, 32.95f), (52.35f, 30.58f), (53.18f, 28.21f), (53.99f, 25.83f), (54.41f, 23.38f),
        (54.34f, 20.90f), (53.85f, 18.46f), (53.20f, 16.04f), (52.57f, 13.63f), (51.87f, 11.23f), (50.58f, 9.03f),
        (48.77f, 7.16f), (46.54f, 5.71f), (43.99f, 4.75f), (41.28f, 4.31f), (38.51f, 4.21f), (35.81f, 3.79f),
        (33.45f, 2.50f), (30.91f, 1.75f), (28.50f, 2.97f), (26.15f, 4.27f), (23.65f, 5.34f), (21.15f, 6.40f),
        (18.68f, 7.52f), (16.33f, 8.83f), (14.13f, 10.33f), (12.08f, 12.00f), (10.10f, 13.73f), (9.16f, 15.96f),
        (9.40f, 18.44f), (9.67f, 20.91f), (9.96f, 23.38f), (10.15f, 25.85f), (8.57f, 27.71f), (5.88f, 28.28f),
        (3.19f, 28.86f), (1.92f, 30.67f), (3.23f, 32.84f), (4.74f, 34.93f), (6.31f, 36.97f), (7.96f, 38.97f),
        (9.67f, 40.92f), (11.48f, 42.80f), (13.41f, 44.58f), (15.40f, 46.30f), (17.43f, 47.99f), (19.50f, 49.64f),
        (21.59f, 51.27f), (23.70f, 52.87f), (25.64f, 54.62f), (26.66f, 56.92f), (26.68f, 59.38f), (25.72f, 61.69f),
    ];

    public string Key => MinimapWidget.WidgetKey;

    public MinimapViewModel Create()
    {
        var time = DemoRace.Seconds;
        var cars = new List<MinimapCar>(DemoRace.Count);

        for (var vehicleIdx = 0; vehicleIdx < DemoRace.Count; vehicleIdx++)
        {
            if (vehicleIdx == DemoRace.RetiredVehicle)
                continue;

            var lapFraction = (time + DemoRace.Distance(vehicleIdx, time)) / DemoRace.LapSeconds;
            var (x, y) = PointOnLap(lapFraction - Math.Floor(lapFraction));

            cars.Add(new MinimapCar
            {
                VehicleIdx = vehicleIdx,
                X = x,
                Y = y,
                Rotation = 0,
                TeamColor = DemoRace.Driver(vehicleIdx).TeamDetails?.PrimaryColor ?? "white",
            });
        }

        return new MinimapViewModel
        {
            TrackId = Track.Melbourne,
            Cars = cars,
            SpectatorCarIdx = 255,
        };
    }

    private static (float X, float Y) PointOnLap(double fraction)
    {
        var position = fraction * MelbourneLine.Length;
        var index = (int)position % MelbourneLine.Length;
        var next = (index + 1) % MelbourneLine.Length;
        var t = (float)(position - Math.Floor(position));

        var (x0, y0) = MelbourneLine[index];
        var (x1, y1) = MelbourneLine[next];
        return (x0 + (x1 - x0) * t, y0 + (y1 - y0) * t);
    }
}
