# 5. API reference

[← 4. Development](04-development.md) · [README](../README.md) · Next: [6. Decisions and open items →](06-decisions.md)

## Where the endpoints are served

| Host | Base URL | Endpoints |
|---|---|---|
| `RacingBroadcastTools.Api` (standalone) | http://localhost:5000 | All endpoints below |
| Desktop, Angular mode | http://localhost:5000 | All endpoints below, through `AddApi()` and `UseApi()` |
| Desktop, Blazor mode | http://localhost:5100 | Only `ws/overlay-layout`. Blazor pages talk to .NET over their circuit |

JSON uses camelCase. CORS allows any origin.

## Telemetry

| Method | Path | Body / result |
|---|---|---|
| GET | `/api/telemetry/status` | `{ state, game, port, error }`. `state` is `Stopped`, `Listening`, `Receiving`, `PortInUse` or `Failed` |
| POST | `/api/telemetry/retry` | Restarts the UDP listener. Returns `{ retried, status }` |

## Overlay layout

This is the state behind the in-game overlay and the OBS sources. See [3. Overlay, widgets and OBS](03-overlay-and-obs.md).

| Method | Path | Body |
|---|---|---|
| GET | `/api/overlay-layout` | Returns the layout, below |
| PUT | `/api/overlay-layout/editing` | `{ isEditing }` |
| PUT | `/api/overlay-layout/widgets/{key}/visibility` | `{ isVisible }` |
| PUT | `/api/overlay-layout/widgets/{key}/position` | `{ x, y }` in stage pixels. Kept inside the stage |
| PUT | `/api/overlay-layout/widgets/{key}/scale` | `{ scale }` in percent. Snapped to the step and clamped |
| POST | `/api/overlay-layout/widgets/{key}/reset` | Restores the default position and scale |

The PUT and POST calls return `204`, or `404` for an unknown widget key.

Layout object (also what `ws/overlay-layout` sends):

```json
{
  "stageWidth": 1920, "stageHeight": 1080,
  "scaleMin": 50, "scaleMax": 200, "scaleStep": 5, "scaleDefault": 100,
  "isEditing": false,
  "anyVisible": true,
  "widgets": [
    { "key": "minimap", "displayName": "Minimap",
      "baseWidth": 500, "baseHeight": 500, "width": 500, "height": 500,
      "x": 1396, "y": 24, "scale": 100, "isVisible": true }
  ]
}
```

## Demo data

| Method | Path | Body |
|---|---|---|
| GET | `/api/demo-data` | `{ isEnabled }` |
| PUT | `/api/demo-data` | `{ isEnabled }`. Returns `204` |

## Widgets

| Method | Path | Notes |
|---|---|---|
| GET | `/api/widgets/{key}` | The widget's current view model, or `204` when it has no data |
| GET / POST | `/api/widgets/sector-timing-comparison/settings` | Widget settings |
| GET / POST | `/api/widgets/speed-trap-leaderboard/settings` | Widget settings |
| GET / POST | `/api/widgets/tyre-stint-comparison/settings` | Widget settings |

Widget keys: `halo-telemetry`, `timing-tower`, `minimap`, `stopwatch-spectated`, `stopwatch-list`, `sector-timing-comparison`, `speed-difference`, `speed-trap-leaderboard`, `tyre-stint-comparison`, `weather-forecast`.

## Management

These endpoints are used by the Angular management UI (`/app`). Records are stored in SQLite.

| Prefix | Endpoints |
|---|---|
| `/api/overlay` | `GET get?id=`, `GET get-all`, `POST add`, `POST update` |
| `/api/widget` | `GET get?id=`, `POST add`, `POST update`, `POST update-many` |
| `/api/player` | `GET get?id=`, `POST add`, `POST update`, `GET search?query=&field=name&limit=20`, `GET get-grid-structure`, `POST get-grid-data` |
| `/api/driver-override` | `GET get-all`, `POST update` |

## WebSockets

| Path | Sends |
|---|---|
| `/ws/{key}` | The widget's view model every 100 ms while it has data. `404` for an unknown key |
| `/ws/{key}?demo=true` | The same, but always with demo data |
| `/ws/overlay-layout` | The layout object when you connect and after every change. The desktop shell uses it as its [layout socket](02-desktop-app.md#shell-contract) |
| `/ws/session-events` | Session events as they happen (up to 100 buffered per client) |
| `/ws/driver/driver-details` | A snapshot of the drivers when you connect, then updates |

Clients never send anything except a close frame.

---

[← 4. Development](04-development.md) · [README](../README.md) · Next: [6. Decisions and open items →](06-decisions.md)
