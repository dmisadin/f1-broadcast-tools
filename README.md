# f1-broadcast-tools

Tools for F1 league racing broadcasts and streams.

The app reads the UDP telemetry from the F1 games (F1 23, F1 24 and F1 25), keeps a live model of the session, and draws broadcast widgets from it: a timing tower, halo telemetry, a minimap, stopwatches and more. You can show the widgets in a transparent overlay on top of the game, or add them to OBS as browser sources.

## What's in the repository

| Project | Role |
|---|---|
| `RacingBroadcastTools.Domain` | Telemetry packet models, enums and entities |
| `RacingBroadcastTools.Telemetry` | UDP listener, a packet parser per game version, game detection |
| `RacingBroadcastTools.Application` | Session state, widgets, overlay layout, demo data, services |
| `RacingBroadcastTools.Infrastructure` | SQLite persistence (EF Core), CSV and JSON export |
| `RacingBroadcastTools.Api` | ASP.NET Core Web API and widget WebSockets |
| `RacingBroadcastTools.Client` | Angular app: management UI, widget pages, desktop pages |
| `RacingBroadcastTools.Desktop` | Desktop app: a .NET host that starts an Electron or a Tauri shell, with a Blazor or an Angular frontend |

## Quick start

You need the .NET 10 SDK and Node.js 22 with npm 11. The Tauri shell also needs Rust; without it, only the Electron shell is built. The desktop app has only been tested on Windows 10 and 11.

**Desktop app**

1. Open `RacingBroadcastTools.sln` in Visual Studio and set `RacingBroadcastTools.Desktop` as the startup project.
2. Pick a launch profile, for example `Electron + Blazor` or `Tauri + Angular`, and press F5.

Or, from a terminal:

```sh
dotnet run --project RacingBroadcastTools.Desktop --launch-profile "Electron + Blazor"
```

The first build installs the Electron shell's npm packages and downloads Electron. If Rust is installed, it also compiles the Tauri shell, which takes a few minutes the first time. The Angular profile also needs `npm install` in `RacingBroadcastTools.Client` once; building the whole solution does this. After that, the host starts `ng serve` by itself.

**Web app in a browser**

```sh
dotnet run --project RacingBroadcastTools.Api
cd RacingBroadcastTools.Client && npm start
```

Then open http://localhost:4200.

**In the game**, turn on UDP telemetry and send it to port 20777 on the PC that runs the app (`127.0.0.1` if it is the same PC).

## Documentation

Read in order:

1. [Architecture](docs/01-architecture.md): projects, layers and how telemetry becomes a widget
2. [Desktop app](docs/02-desktop-app.md): the .NET host, the two frontends and the Electron and Tauri shells
3. [Overlay, widgets and OBS](docs/03-overlay-and-obs.md): the in-game overlay, edit mode, OBS sources and demo data
4. [Development](docs/04-development.md): building, running, debugging, configuration and troubleshooting
5. [API reference](docs/05-api-reference.md): HTTP and WebSocket endpoints
6. [Decisions and open items](docs/06-decisions.md): why the desktop stack looks the way it does, and what is still missing

The UDP specifications published for each game are also in [docs/](docs/): `Data Output from F1 23 v29x3.pdf`, `Data Output from F1 24 v27.2x.pdf` and `Data Output from F1 25 v3.pdf`.
