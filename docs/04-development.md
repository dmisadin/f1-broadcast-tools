# 4. Development

[← 3. Overlay, widgets and OBS](03-overlay-and-obs.md) · [README](../README.md) · Next: [5. API reference →](05-api-reference.md)

## Prerequisites

- .NET 10 SDK
- Node.js 22 and npm 11, on the `PATH`. The Desktop build calls `npm` and `node`
- Visual Studio with .NET 10 support, or any editor plus the `dotnet` CLI
- Windows 10 or 11. The code targets plain `net10.0`, but only Windows has been tested
- Optional, for the Tauri shell: Rust (stable, from [rustup.rs](https://rustup.rs) or `winget install Rustlang.Rustup`), the MSVC C++ build tools and Windows SDK that come with Visual Studio's "Desktop development with C++" workload, and the WebView2 runtime, which ships with Windows 10 and 11. The Tauri CLI (`cargo install tauri-cli`) is only needed to regenerate icons

## What `dotnet build` does for the desktop app

Building `RacingBroadcastTools.Desktop` also builds the Electron shell in `RacingBroadcastTools.Desktop/Electron`:

| MSBuild target | Runs | When |
|---|---|---|
| `InstallElectronApp` | `npm install` | `Electron/node_modules` is missing |
| `InstallElectronBinary` | `node node_modules/electron/install.js` | The Electron binary isn't downloaded yet |
| `BuildElectronApp` | `npm run build` (`tsc`) into `Electron/dist` | A file in `Electron/src`, `package.json` or `tsconfig.json` changed |

Electron 45 no longer downloads its binary during `npm install`, which is why the second target exists. It is safe to run it again, and it checks the download's checksum.

Pass `-p:SkipElectronBuild=true` to skip all three targets, for example on a machine without Node.js.

It also builds the Tauri shell in `RacingBroadcastTools.Desktop/Tauri`:

| MSBuild target | Runs | When |
|---|---|---|
| `BuildTauriApp` | `cargo build`, or `cargo build --release` for a Release build | A file in `Tauri/src` or `Tauri/icons`, `Cargo.toml`, `Cargo.lock`, `build.rs` or `tauri.conf.json` changed |

If `cargo` is not on the `PATH`, the target prints a message and skips the Tauri shell. The build still succeeds, and only the Electron shell is available. Pass `-p:SkipTauriBuild=true` to skip it without the message.

The first `cargo build` downloads and compiles about 400 crates and takes a few minutes. After that, a change to the shell rebuilds in seconds. The output goes to `Tauri/target`, which is ignored by git.

Building the whole solution also restores the Angular client, because `RacingBroadcastTools.Client.esproj` runs `npm install`. It does **not** run `ng build`. Use the dev server, or run `ng build` yourself; see [Angular mode](#angular-mode).

## Running

### Visual Studio

Set `RacingBroadcastTools.Desktop` as the startup project and pick a launch profile (`Properties/launchSettings.json`):

| Profile | Shell | Frontend | Pages from |
|---|---|---|---|
| `Electron + Blazor` | Electron | Blazor | host, port 5100 |
| `Electron + Angular` | Electron | Angular | `ng serve`, port 4200, which the host starts if needed |
| `Tauri + Blazor` | Tauri | Blazor | host, port 5100 |
| `Tauri + Angular` | Tauri | Angular | `ng serve`, port 4200, which the host starts if needed |
| `Server only (Blazor)` | none (`--headless`) | Blazor | host, port 5100 |
| `Server only (Angular)` | none (`--headless`) | Angular | `ng serve`, port 4200 |

F5 debugs everything that runs in .NET in one process: Blazor components, Api controllers in Angular mode, telemetry, state and widgets. No debugger attach is needed.

### Command line

```sh
dotnet run --project RacingBroadcastTools.Desktop --launch-profile "Electron + Blazor"
dotnet run --project RacingBroadcastTools.Desktop --launch-profile "Tauri + Angular"
```

Or start the built executable and pass the configuration yourself:

```sh
RacingBroadcastTools.Desktop.exe --Desktop:Shell=Tauri --Desktop:Frontend=Angular --Desktop:Angular:DevServerUrl=http://localhost:4200
```

### Angular mode

Run `npm install` in `RacingBroadcastTools.Client` once, or build the whole solution, which does it for you. Then you can either:

- **Use the dev server** (the launch profiles do this). The host starts `ng serve`, or reuses one that is already running. Changes in the client reload both shell windows, as they would in a browser.
- **Use a build.** Run `ng build` in `RacingBroadcastTools.Client` and start Desktop with `Desktop:Frontend=Angular` and no `DevServerUrl`. The host serves the build itself on port 5000.

### Web app without the desktop shell

The standalone Api and the Angular app still work as before:

```sh
dotnet run --project RacingBroadcastTools.Api      # http://localhost:5000
cd RacingBroadcastTools.Client && npm start         # http://localhost:4200
```

Don't run it alongside the desktop app in Angular mode: both need port 5000 and UDP port 20777.

## Debugging

| What | How |
|---|---|
| .NET code | F5 in Visual Studio |
| Host log | Visual Studio Output window. Shell and `ng serve` output appear in it with `[electron]`, `[tauri]` and `[ng]` prefixes. The app is a Windows GUI app, so from a terminal, redirect its output to a file to read the log |
| Pages in an ordinary browser | Use a `Server only (...)` profile, then open `http://localhost:5100/` and `/overlay?editable=true` (Blazor), or `http://localhost:4200/desktop` and `/desktop/overlay?editable=true` (Angular) |
| DevTools for the main window | Set the environment variable `RBT_DEVTOOLS=1` |
| DevTools for both windows, including the overlay | Set `RBT_REMOTE_DEBUGGING_PORT=9222`, then open `chrome://inspect` in Chrome or `edge://inspect` in Edge, or `http://localhost:9222` |
| Electron shell code | Edit `Electron/src` and run `npm run watch` there, or let `dotnet build` compile it, then restart the app |
| Tauri shell code | Edit `Tauri/src` and let `dotnet build` run `cargo build`, or run `cargo build` in `Tauri` yourself, then restart the app. `cargo clippy` there lints it |

The shells inherit environment variables from the host, so you can set `RBT_*` variables in a launch profile's `environmentVariables`. Both shells read the same `RBT_*` variables.

The host starts the newer of the two Tauri builds, `Tauri/target/release` or `Tauri/target/debug`. After `cargo build --release`, a Debug run uses the release executable until the debug one is rebuilt. Set `Desktop:Tauri:ExecutablePath` to pin one.

## Configuration

Configuration is read in the usual ASP.NET Core ways: environment variables with `__` as the separator (`Desktop__Frontend=Angular`), command-line arguments (`--Desktop:Frontend=Angular`), or `appsettings.json`.

| Key | Default | Meaning |
|---|---|---|
| `Desktop:Shell` | `Electron` | `Electron` or `Tauri` |
| `Desktop:Frontend` | `Blazor` | `Blazor` or `Angular` |
| `Desktop:Angular:DevServerUrl` | not set | Load pages from `ng serve` at this URL, and start it if it isn't running |
| `Desktop:Angular:ClientPath` | `RacingBroadcastTools.Client`, found by walking up from the executable | Folder where `npm start` runs |
| `Desktop:Angular:BuildPath` | `RacingBroadcastTools.Client/dist/racing-broadcast-tools-client/browser` | Angular build to serve when there is no dev server |
| `Desktop:Electron:AppPath` | `RacingBroadcastTools.Desktop/Electron` | Electron app folder, which must contain `dist/main.js` |
| `Desktop:Electron:ExecutablePath` | Electron from the app folder's `node_modules` | Electron executable |
| `Desktop:Tauri:ExecutablePath` | the newer of `Tauri/target/release` and `Tauri/target/debug` | Tauri shell executable |

The default paths are found by walking up from the executable to the source tree, so they only work in a development checkout.

## Ports

| Port | Used by |
|---|---|
| UDP 20777 | Game telemetry. Only one process can listen |
| 5000 | Standalone Api, or Desktop in Angular mode |
| 5100 | Desktop in Blazor mode |
| 4200 | `ng serve` |
| 9222 | Chromium or WebView2 remote debugging, only when `RBT_REMOTE_DEBUGGING_PORT` is set |

## Troubleshooting

| Symptom | Fix |
|---|---|
| *UDP port 20777 is in use by another app* | Another app, often the standalone Api or a second copy of the app, holds the port. Close it and press **Retry** |
| Angular mode fails to start because port 5000 is taken | Stop the standalone Api |
| *Electron was not found at ...* | Build the Desktop project, or run `node node_modules/electron/install.js` in `RacingBroadcastTools.Desktop/Electron`. If the download is blocked, the `ELECTRON_MIRROR` environment variable points it at a mirror |
| *The Electron shell ... is not built* | Build the Desktop project without `SkipElectronBuild`, or run `npm install` and `npm run build` in the Electron folder |
| *The Angular build was not found* | Run `ng build` in `RacingBroadcastTools.Client`, or set `Desktop:Angular:DevServerUrl` |
| *The Angular dev server exited with code ...* or *did not respond at ... within 120 seconds* | Run `npm install` in `RacingBroadcastTools.Client`. The `[ng]` lines in the log show the error, or run `npm start` there yourself |
| *npm could not be started* | Install Node.js and make sure `npm` is on the `PATH` |
| *The Tauri shell is not built* | Install Rust and build the Desktop project, or run `cargo build` in `RacingBroadcastTools.Desktop/Tauri`. Look for *Rust was not found* in the build output |
| `cargo build` fails with *link.exe not found* or missing Windows SDK headers | Install Visual Studio's "Desktop development with C++" workload |
| `cargo` is not found although Rust is installed | Restart Visual Studio or the terminal so it picks up the new `PATH` |
| *Start RacingBroadcastTools.Desktop instead of opening the ... shell directly* | The shell was started without the host. Start the Desktop project |
| *Copy failed* on an OBS URL | Click into the window and try again |

---

[← 3. Overlay, widgets and OBS](03-overlay-and-obs.md) · [README](../README.md) · Next: [5. API reference →](05-api-reference.md)
