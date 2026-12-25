# 6. Decisions and open items

[← 5. API reference](05-api-reference.md) · [README](../README.md)

## Desktop stack benchmark

The goal was to choose how to ship the widgets as a desktop app with an in-game overlay. The branch `desktop-framework-benchmark` built three proofs of concept with the same features: main window, transparent click-through overlay, drag and scale in edit mode, OBS sources, and demo data.

| # | Combination | How it worked | Status |
|---|---|---|---|
| 1 | Blazor + WinForms + WebView2 | A WinForms main window and overlay form, each hosting WebView2, over an in-process Blazor server. Windows only | Replaced. In git history, starting at `d26a7b9` |
| 2 | Electron + Angular | An Electron main process in `RacingBroadcastTools.Client/electron` started the Api and loaded the Angular pages | Replaced |
| 3 | Electron + Blazor | The same Electron shell started `RacingBroadcastTools.Desktop --headless` and loaded the Blazor pages | Replaced |

Combinations 2 and 3 showed that one small Electron shell works for both frontends. That shell, with its `--rbt-*` contract, became the shell in [2. Desktop app](02-desktop-app.md).

## Decision: .NET starts Electron

There were three options for combining Electron with the .NET host:

1. **Electron starts .NET.** This is how combinations 2 and 3 worked. Electron owns the app's lifecycle, and debugging the backend in Visual Studio means attaching to a process.
2. **.NET starts Electron.** The .NET host is the app, and Electron is a child process that only shows windows. **Chosen.**
3. **Electron.NET** (`ElectronNET.Core`). Its API covers what the overlay needs: `ShowInactive`, `SetAlwaysOnTop` with a level, `SetIgnoreMouseEvents`, `SetFocusable`, and `GlobalShortcut` for later. Recent versions also let you choose the Electron version.

Why option 2:

- **F5 debugs the app.** The startup project is a normal ASP.NET Core project, so the backend, telemetry and Blazor components are debugged directly.
- **Electron stays a thin wrapper.** The shell is about 300 lines of TypeScript that know three URLs and one WebSocket, and it is easy to replace.
- **The frontend decision can wait.** Blazor and Angular both run in the same shell, selected by `Desktop:Frontend`.
- **Electron is used directly.** Electron upgrades don't wait for a wrapper library to support them, and Electron's own documentation applies as written.

Electron.NET would have saved the small amount of TypeScript in the shell. In exchange it adds a dependency and a bridge layer between .NET and Electron.

## Why WinForms was dropped

WinForms and WebView2 work only on Windows and need the WebView2 runtime. Electron provides the same overlay features (transparent, click-through, always-on-top windows that don't take focus) and isn't tied to one OS. The Desktop project now targets `net10.0` instead of `net10.0-windows`.

The cost is size and memory. Electron ships its own Chromium, and the app runs two renderer processes next to the .NET host.

## Open items

| Item | Notes |
|---|---|
| **Packaging and installer** | Not implemented. The default paths in [4. Development](04-development.md#configuration) assume a source checkout. A package needs a published .NET host, the Electron runtime and `Electron/dist`, the Angular build in Angular mode, and `Desktop:Shell:*` / `Desktop:Angular:BuildPath` pointing at them. The old electron-builder settings were removed with combination 2 (`appId` `com.dmisadin.f1broadcasttools`, product name `F1BroadcastTools`) |
| **Layout persistence** | The overlay layout is kept in memory and resets on restart |
| **Refresh rates differ** | Blazor refreshes widgets every 50 ms and the Api every 100 ms. Align them before comparing the frontends' performance |
| **Fixed port in Angular mode** | The Angular environment files hardcode `http://localhost:5000`, so Desktop in Angular mode can't run next to the standalone Api |
| **Frontend choice** | Blazor or Angular is still open. The Blazor desktop has the five overlay widgets. The Angular app has all widgets plus the management UI |
| **Hotkeys** | Planned, for example to show or hide widgets, or to make the timing tower show penalties for a few seconds. Electron's `globalShortcut` registers system hotkeys (`RegisterHotKey` on Windows). It is not a keyboard hook, so it shouldn't look like a keylogger to antivirus software. F1 25 can also send "UDP Action" button events (`BUTN`). The parser already reads them, but `EventCodes.EnabledEvents` filters them out |
| **Displays** | The overlay covers the primary display only. Exclusive fullscreen games are not supported |
| **Other operating systems** | Only Windows has been tested. The error dialog falls back to stderr, and process trees are killed with `taskkill` only on Windows |

---

[← 5. API reference](05-api-reference.md) · [README](../README.md)
