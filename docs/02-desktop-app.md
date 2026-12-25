# 2. Desktop app

[← 1. Architecture](01-architecture.md) · [README](../README.md) · Next: [3. Overlay, widgets and OBS →](03-overlay-and-obs.md)

`RacingBroadcastTools.Desktop` is an ASP.NET Core app that does two things:

- It serves the pages and runs the telemetry, state and widgets in-process.
- It starts a **desktop shell** as a child process to show those pages in two windows: the main window and the in-game overlay.

The shell is only a thin window manager. It knows three URLs and one WebSocket, and nothing about telemetry or widgets. All app logic stays in .NET and in the frontend.

Two shells implement the same contract, chosen through configuration:

- **Electron** (TypeScript, bundles Chromium).
- **Tauri** (Rust, uses the system webview).

The frontend can be **Blazor** or **Angular**, also chosen through configuration. Any shell works with any frontend.

```mermaid
flowchart TB
    Host["RacingBroadcastTools.Desktop (.NET)<br/>telemetry · state · widgets · pages"]
    Shell["Desktop shell: Electron or Tauri<br/>main window · overlay window"]
    Ng["ng serve :4200<br/>(Angular dev mode only)"]
    Host -- "starts with --rbt-* switches" --> Shell
    Shell -- "loads main and overlay pages" --> Host
    Shell -- "layout socket: show/hide overlay, click-through" --> Host
    Host -. "starts if not running" .-> Ng
    Shell -. "loads pages from" .-> Ng
```

## Shells

| | Electron | Tauri |
|---|---|---|
| Configuration | `Desktop:Shell=Electron` (default) | `Desktop:Shell=Tauri` |
| Source | `Desktop/Electron`, TypeScript | `Desktop/Tauri`, Rust (Tauri 2) |
| Webview | bundled Chromium | WebView2 on Windows, WebKitGTK on Linux, WKWebView on macOS |
| Built by | `npm install` and `tsc`, run by the Desktop build | `cargo build`, run by the Desktop build when Rust is installed |
| Size on disk | about 360 MB (`node_modules/electron/dist`) | 8.5 MB release executable, plus the WebView2 runtime that ships with Windows |
| Memory, overlay shown | about 525 MB working set (5 processes) | about 445 MB working set (8 processes, most of them WebView2) |
| Single instance | a second shell focuses the existing main window | not enforced. The second host fails on the port anyway |
| Log prefix | `[electron]` | `[tauri]` |

The memory figures were measured on Windows with the Blazor frontend, one widget on the overlay, and remote debugging on. WebView2 is Chromium as well, so the saving is smaller than the size difference suggests.

The host passes the shell's name to the main page as `?shell=Electron` or `?shell=Tauri`, and both frontends show it in the subtitle. In a plain browser the subtitle names only the frontend.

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
2. The host picks the frontend (`Frontends/DesktopFrontends.cs`) and binds its URL. It registers Application, Infrastructure and Telemetry, and lets the frontend register its services. Unless it runs headless, it adds the `ShellLauncher` hosted service. Then it migrates the database and starts telemetry.
3. Once Kestrel is listening, `ShellLauncher` asks `IFrontendPages` for the three URLs. In Angular dev mode, this is the step that starts `ng serve` if needed.
4. `DesktopShells.Locate` reads `Desktop:Shell` and finds the shell:
   - **Electron:** `ElectronApp` finds `Electron/dist/main.js` and the Electron executable in `Electron/node_modules`.
   - **Tauri:** `TauriApp` takes the newer of `Tauri/target/release` and `Tauri/target/debug`.
5. `ShellLauncher` starts the shell with the switches below and logs its output with the shell's prefix.
6. The shell opens the main window and connects to the layout socket. It creates the overlay window the first time a widget is made visible.

If startup fails, the host shows an error dialog, or writes to stderr when headless, and exits.

## Shell contract

This is the whole interface between the host and a shell:

| Switch | Meaning |
|---|---|
| `--rbt-main-url=<url>` | Page for the main window |
| `--rbt-overlay-url=<url>` | Page for the overlay window. The shell adds `vw` and `vh`, the primary display size in device-independent pixels |
| `--rbt-layout-socket=<ws url>` | WebSocket that sends the overlay layout as JSON. The shell uses `anyVisible` and `isEditing` |
| `--rbt-parent-pid=<pid>` | The host's process id. The shell quits when that process is gone |

If you start a shell without these switches, it shows "Start RacingBroadcastTools.Desktop instead of opening the ... shell directly." and quits.

A frontend has to provide three things: a main page, an overlay page that understands `editable`, `vw` and `vh`, and a layout socket that sends `{ anyVisible, isEditing }`.

To add a shell, implement `IShellApp` (its name and a `ProcessStartInfo`), add a value to `DesktopShellKind` and a case to `DesktopShells.Locate`. The new shell has to honour the switches above and the overlay behaviour below.

## The overlay window

Both shells behave the same:

- It is frameless and transparent, with no shadow and no taskbar entry. It covers the primary display, stays on top and is visible on all workspaces.
- It is hidden while no widget is visible, and shown without activation so the game keeps focus.
- Outside edit mode it ignores the mouse (click-through) and cannot take focus. In edit mode it accepts the mouse and takes focus, so widgets can be dragged and scaled and Esc works.
- If the layout socket drops, the shell leaves edit mode and reconnects with a backoff from 1 to 10 seconds.

It works over windowed and borderless fullscreen games, not exclusive fullscreen. For how widgets are laid out and edited, see [3. Overlay, widgets and OBS](03-overlay-and-obs.md).

How each shell does it:

- **Electron** shows the overlay with `showInactive()` and stays on top at the `screen-saver` level.
- **Tauri** can't show a window without activating it: its `show()` uses `SW_SHOW` on Windows, and `focused(false)` only applies when the window is created. So the shell:
  - creates the overlay visible, unfocused and unfocusable;
  - on Windows, shows and hides it later with Win32 `ShowWindow(SW_SHOWNOACTIVATE)` and `ShowWindow(SW_HIDE)` on its HWND (`overlay_window.rs`);
  - changes click-through and focusability only while the overlay is visible, because Tauri reapplies the window style on each change and would show a hidden window.
- On Linux and macOS, Tauri uses the plain `show()` and `hide()`. This is not tested yet. On Wayland, always-on-top and covering other apps depend on the compositor, for Electron as much as for Tauri.

## Shutdown

| What happens | Result |
|---|---|
| You close the main window | The shell quits. The host logs its exit code and stops |
| The host stops (Stop in Visual Studio, Ctrl+C) | The host kills the shell's process tree |
| The host crashes or is killed | The shell sees that the parent process is gone and quits. Electron polls every second. Tauri waits on the process handle on Windows and polls every second elsewhere |
| The host started `ng serve` | It is killed with the host |

On Windows, process trees are killed with `taskkill /T /F` (`Hosting/ProcessTree.cs`). `Process.Kill(entireProcessTree: true)` misses the deep `npm → cmd → node` chain of `ng serve` and leaves it running. The same call also takes down the shell's Chromium or WebView2 child processes.

## Headless mode

`--headless` runs the web host without a shell. Use it to work on the pages in an ordinary browser, or to run only OBS sources. The `Server only (...)` launch profiles pass this switch.

## Debugging the shell

Both shells read the same environment variables:

| Variable | Effect |
|---|---|
| `RBT_DEVTOOLS=1` | opens the developer tools for the main window |
| `RBT_REMOTE_DEBUGGING_PORT=9222` | exposes both windows on the Chrome DevTools Protocol. Open `chrome://inspect` or `edge://inspect` to attach |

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
    IShellApp.cs               name and start info of a shell
    DesktopShells.cs           picks the shell from Desktop:Shell
    ElectronApp.cs             finds the Electron app and executable
    TauriApp.cs                finds the built Tauri executable
    ShellLauncher.cs           starts and stops the shell
  Electron/                    the Electron shell (TypeScript)
    src/main.ts                reads the switches, opens the windows
    src/shell-options.ts       --rbt-* switches
    src/main-window.ts         main window
    src/overlay-window.ts      transparent, click-through overlay window
    src/overlay-controller.ts  applies layout state to the overlay window
    src/layout-socket.ts       reconnecting layout socket client
    src/parent-process.ts      quits when the host is gone
  Tauri/                       the Tauri shell (Rust)
    src/main.rs                reads the switches, opens the windows
    src/shell_options.rs       --rbt-* switches
    src/main_window.rs         main window
    src/overlay_window.rs      transparent, click-through overlay window, Win32 show/hide
    src/overlay_controller.rs  applies layout state to the overlay window
    src/layout_socket.rs       reconnecting layout socket client
    src/parent_process.rs      quits when the host is gone
    src/error_dialog.rs        message box when started without the switches
    src/debugging.rs           RBT_DEVTOOLS and RBT_REMOTE_DEBUGGING_PORT
    tauri.conf.json, icons/    app identity and icons
  Components/                  Blazor pages and widget components
  Widgets/                     Blazor widget feeds and view adapters
```

## Adding another frontend

1. Implement `IDesktopFrontend`: its server URL, `ConfigureBuilder` for services and `ConfigureApp` for middleware and endpoints.
2. Register an `IFrontendPages` that returns the main page, overlay page and layout socket URLs.
3. Add a value to `DesktopFrontendKind` and a case to `DesktopFrontends.Create`.

The shells don't change.

---

[← 1. Architecture](01-architecture.md) · [README](../README.md) · Next: [3. Overlay, widgets and OBS →](03-overlay-and-obs.md)
