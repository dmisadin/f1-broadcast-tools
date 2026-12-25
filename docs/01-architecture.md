# 1. Architecture

[← README](../README.md) · Next: [2. Desktop app →](02-desktop-app.md)

## Projects and layers

The solution follows a Clean Architecture layout. Inner layers know nothing about outer ones, and services cross layer boundaries through interfaces.

```mermaid
flowchart BT
    Domain
    Application --> Domain
    Infrastructure --> Application
    Telemetry --> Application
    Api --> Infrastructure
    Api --> Telemetry
    Desktop --> Api
```

| Project | Contents |
|---|---|
| **Domain** | Packet models for each telemetry packet type (motion, lap, session, car status, ...), enums, entities for players, overlays and driver overrides |
| **Application** | Session state, computed states, widgets, overlay layout, demo data, services, and the persistence interfaces |
| **Infrastructure** | `AppDbContext` (SQLite via EF Core) and migrations, queries and commands for players and overlays, CSV and JSON export of session results |
| **Telemetry** | UDP client, packet parsers for F1 23, F1 24 and F1 25, game detection |
| **Api** | Controllers and WebSocket broadcasting. `AddApi()` and `UseApi()` let another host reuse it; the Desktop app does this in Angular mode |
| **Desktop** | Desktop host. See [2. Desktop app](02-desktop-app.md) |
| **Client** | Angular app. It is in the solution as a JavaScript project (`.esproj`). Building the solution runs `npm install` for it but not `ng build` |

Persistence uses a queries and commands style, with no repositories. The interfaces live in the Application project (for example `Application/Players/Persistence`) and the implementations in `Infrastructure/Persistence`. The database is `%LOCALAPPDATA%\RacingBroadcastTools\racingBroadcastTools.db`. Migrations run on startup.

## From a UDP packet to a widget

```mermaid
flowchart LR
    Game[F1 game] -- "UDP :20777" --> Telemetry
    Telemetry -- "IStateWriter" --> State["State<br/>(Application/State)"]
    State --> Computed["Computed states"]
    State --> Widgets["Widgets<br/>IWidget.GetViewModel()"]
    Computed --> Widgets
    Widgets -- "Api: WebSocket every 100 ms" --> Angular[Angular pages]
    Widgets -- "Blazor: in process every 50 ms" --> Blazor[Blazor components]
```

1. **Telemetry.** The game sends UDP packets to port 20777. The listener reads the packet header, parses the packet with the parser for that game version, and writes the resulting Domain model through `IStateWriter<TModel>` or `IDictionaryStateWriter<TModel>`.
2. **Game detection.** The listener starts in F1 25 mode. Every 200 packets, at most once every 10 seconds, it checks the packet format in the header and switches parsers if the format changed. You don't choose the game anywhere.
3. **State.** Each packet type has a singleton state in `Application/State`, such as `LapState`, `SessionState` or `MotionState`. Computed states such as personal best laps, latest lap times, drivers on a flying lap and fastest sectors are derived from them.
4. **Widgets.** A widget implements `IWidget<TViewModel>`: it has a `Key` (for example `timing-tower`) and builds its view model from state on demand in `GetViewModel()`. It returns `null` when there is no data yet.
5. **Delivery.** There are two paths:
   - **Api.** `WebSocketBroadcastService` asks every widget that has open sockets for a view model every 100 ms, serializes it as camelCase JSON, and sends it to `ws/{key}`. Session events and driver details are pushed when they happen, through `IWidgetEventBroadcaster` and `IDriverDetailsBroadcaster`. See [5. API reference](05-api-reference.md).
   - **Blazor.** The Desktop app's `LiveWidget` component reads an `IWidgetFeed<T>` every 50 ms in the same process. No serialization or socket is involved. The Desktop app registers no-op broadcasters for the event paths.

## Demo data

Each overlay widget has an `IDemoDataProvider<T>` (in `Application/Widgets/Demo`) that builds a view model from a simulated race. When demo data is turned on, a widget that has no live data shows the demo instead; live data always wins. Previews in the desktop app always use demo data. See [3. Overlay, widgets and OBS](03-overlay-and-obs.md#demo-data).

## Overlay layout

`IOverlayLayout` (a singleton in `Application/Overlays/Layout`) holds the in-game overlay state: which widgets are visible, where they are, how they are scaled, and whether the overlay is in edit mode. Both frontends and the Electron shell react to its `Changed` event. See [3. Overlay, widgets and OBS](03-overlay-and-obs.md).

---

[← README](../README.md) · Next: [2. Desktop app →](02-desktop-app.md)
