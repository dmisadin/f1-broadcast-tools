# 2. Desktop app

[← 1. Architecture](01-architecture.md) · [README](../README.md) · Next: [3. Overlay, widgets and OBS →](03-overlay-and-obs.md)

`RacingBroadcastTools.Desktop` is an ASP.NET Core app that does two things:

- It serves the pages and runs the telemetry, state and widgets in-process.
- It starts **Electron** as a child process to show those pages in two windows: the main window and the in-game overlay.

Electron is only a thin window manager. It knows three URLs and one WebSocket, and nothing about telemetry or widgets. All app logic stays in .NET and in the frontend.

The frontend can be **Blazor** or **Angular**, chosen through configuration. The Electron shell is the same for both.

```mermaid
flowchart TB
    Host["RacingBroadcastTools.Desktop (.NET)<br/>telemetry · state · widgets · pages"]
    Electron["Electron shell<br/>main window · overlay window"]
    Ng["ng serve :4200<br/>(Angular dev mode only)"]
    Host -- "starts with --rbt-* switches" --> Electron
    Electron -- "loads main and overlay pages" --> Host
    Electron -- "layout socket: show/hide overlay, click-through" --> Host
    Host -. "starts if not running" .-> Ng
    Electron -. "loads pages from" .-> Ng
```

## Frontends

| | Blazor | Angular |
|---|---|---|
| Configuration | `Desktop:Frontend=Blazor` (default) | `Desktop:Frontend=Angular` |
| Host URL | http://localhost:5100 | http://localhost:5000 |
| Pages | Razor components in `Desktop/Components`, Interactive Server | `/desktop` routes in `RacingBroadcastTools.Client` |
| Main page | `/` | `/desktop` |
| Overlay page | `/overlay?editable=true` | `/desktop/overlay?editable=true` |
| OBS widget page | `/widgets/{key}` | `/desktop/widgets/{key}` |
| Talks to .NET via | the Blazor circuit (SignalR) | the Api controllers and WebSockets, hosted inside Desktop |
| Widget refresh | 50 ms, in-process | 100 ms, over WebSocket |
| Layout socket | minimal endpoint in `Frontends/Blazor/OverlayLayoutSocket.cs` | `WebSocketController` in the Api |

In **Angular** mode, the host calls `AddApi()` and `UseApi()` from the Api project, so the Desktop process serves the same endpoints as the standalone Api, on the same port. Port 5000 is fixed because the Angular environment files point to `http://localhost:5000`. For that reason, Desktop in Angular mode and the standalone Api project cannot run at the same time.

The Angular pages come from one of two places:

- **Dev server.** When `Desktop:Angular:DevServerUrl` is set (the launch profiles use `http://localhost:4200`), the host checks whether that URL responds. If it doesn't, the host runs `npm start` in `RacingBroadcastTools.Client`, logs its output with an `[ng]` prefix, and waits up to 2 minutes for it to come up. It stops that process tree when it exits. A dev server you started yourself is reused and left running.
- **Build output.** Without a dev server URL, the host serves `RacingBroadcastTools.Client/dist/racing-broadcast-tools-client/browser`, or `Desktop:Angular:BuildPath` if that is set. Run `ng build` first. Deep links fall back to `index.html`.

## Startup

1. `Program.Main` strips the `--headless` switch and builds the web host (`Hosting/DesktopWebHost.cs`).
2. The host picks the frontend (`Frontends/DesktopFrontends.cs`) and binds its URL. It registers Application, Infrastructure and Telemetry, and lets the frontend register its services. Unless it runs headless, it adds the `ElectronShell` hosted service. Then it migrates the database and starts telemetry.
3. Once Kestrel is listening, `ElectronShell` asks `IFrontendPages` for the three URLs. In Angular dev mode, this is the step that starts `ng serve` if needed.
4. `ElectronApp.Locate` finds `Electron/dist/main.js` and the Electron executable from `Electron/node_modules`. `ElectronShell` then starts Electron with the switches below and logs its output with an `[electron]` prefix.
5. Electron opens the main window and connects to the layout socket. It creates the overlay window the first time a widget is made visible.

If startup fails, the host shows an error dialog, or writes to stderr when headless, and exits.

## Shell contract

This is the whole interface between the host and Electron:

| Switch | Meaning |
|---|---|
| `--rbt-main-url=<url>` | Page for the main window |
| `--rbt-overlay-url=<url>` | Page for the overlay window. The shell adds `vw` and `vh`, the primary display size in device-independent pixels |
| `--rbt-layout-socket=<ws url>` | WebSocket that sends the overlay layout as JSON. The shell uses `anyVisible` and `isEditing` |
| `--rbt-parent-pid=<pid>` | The host's process id. The shell quits when that process is gone |

If you start Electron without these switches, it shows "Start RacingBroadcastTools.Desktop instead of opening the Electron shell directly." and quits.

A frontend has to provide three things: a main page, an overlay page that understands `editable`, `vw` and `vh`, and a layout socket that sends `{ anyVisible, isEditing }`.

## The overlay window

- It is frameless and transparent, with no shadow and no taskbar entry. It covers the primary display, stays on top at the `screen-saver` level, and is visible on all workspaces.
- It is hidden while no widget is visible, and shown with `showInactive()` so the game keeps focus.
- Outside edit mode it ignores the mouse (click-through) and cannot take focus. In edit mode it accepts the mouse and takes focus, so widgets can be dragged and scaled and Esc works.
- If the layout socket drops, the shell leaves edit mode and reconnects with a backoff from 1 to 10 seconds.

It works over windowed and borderless fullscreen games, not exclusive fullscreen. For how widgets are laid out and edited, see [3. Overlay, widgets and OBS](03-overlay-and-obs.md).

## Shutdown

| What happens | Result |
|---|---|
| You close the main window | Electron quits. The host logs its exit code and stops |
| The host stops (Stop in Visual Studio, Ctrl+C) | The host kills the Electron process tree |
| The host crashes or is killed | Electron sees that the parent process is gone within about 1 second and quits |
| The host started `ng serve` | It is killed with the host |

On Windows, process trees are killed with `taskkill /T /F` (`Hosting/ProcessTree.cs`). `Process.Kill(entireProcessTree: true)` misses the deep `npm → cmd → node` chain of `ng serve` and leaves it running.

Electron also holds a single-instance lock. Starting a second shell focuses the existing main window.

## Headless mode

`--headless` runs the web host without Electron. Use it to work on the pages in an ordinary browser, or to run only OBS sources. The `Server only (...)` launch profiles pass this switch.

## Project layout

```
RacingBroadcastTools.Desktop/
  Program.cs                   entry point, --headless
  Hosting/                     web host, process tree, error dialog, source tree lookup
  Frontends/
    IDesktopFrontend.cs        server URL, services, middleware of a frontend
    IFrontendPages.cs          URLs the shell opens
    DesktopFrontends.cs        picks the frontend from Desktop:Frontend
    Blazor/                    Blazor frontend, layout socket, clipboard
    Angular/                   Angular frontend, ng serve launcher
  Shell/
    ElectronApp.cs             finds the Electron app and executable
    ElectronShell.cs           starts and stops Electron
  Electron/                    the Electron shell (TypeScript)
    src/main.ts                reads the switches, opens the windows
    src/shell-options.ts       --rbt-* switches
    src/main-window.ts         main window
    src/overlay-window.ts      transparent, click-through overlay window
    src/overlay-controller.ts  applies layout state to the overlay window
    src/layout-socket.ts       reconnecting layout socket client
    src/parent-process.ts      quits when the host is gone
  Components/                  Blazor pages and widget components
  Widgets/                     Blazor widget feeds and view adapters
```

## Adding another frontend

1. Implement `IDesktopFrontend`: its server URL, `ConfigureBuilder` for services and `ConfigureApp` for middleware and endpoints.
2. Register an `IFrontendPages` that returns the main page, overlay page and layout socket URLs.
3. Add a value to `DesktopFrontendKind` and a case to `DesktopFrontends.Create`.

The Electron shell doesn't change.

---

[← 1. Architecture](01-architecture.md) · [README](../README.md) · Next: [3. Overlay, widgets and OBS →](03-overlay-and-obs.md)
