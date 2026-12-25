# 3. Overlay, widgets and OBS

[← 2. Desktop app](02-desktop-app.md) · [README](../README.md) · Next: [4. Development →](04-development.md)

The desktop app can show widgets in two places:

- **In-game overlay.** A transparent window on top of the game, for the person playing or for a capture of the screen.
- **OBS browser sources.** One URL per widget, plus one for the whole overlay, to add to an OBS scene.

Both use the same layout, so a widget's position and scale are the same everywhere.

## The stage

All positions are in a **1920 × 1080 stage**. The overlay page scales the stage to fit its viewport, keeps the aspect ratio, and centers it. On a 2560 × 1440 display the stage is drawn at a scale of 1.333.

The two frontends get the viewport size differently:

- **Blazor** renders on the server, where the window size is unknown. It reads the size from the `vw` and `vh` query parameters that the shell adds, and uses 1920 × 1080 when they are missing, for example in OBS.
- **Angular** reads the size from the browser window.

## Overlay widgets

These are defined in `Application/Overlays/Layout/WidgetCatalog.cs`:

| Key | Name | Base size | Default position |
|---|---|---|---|
| `halo-telemetry` | Halo Telemetry | 1532 × 648 | bottom center |
| `timing-tower` | Timing Tower | 570 × 1080 | left edge |
| `minimap` | Minimap | 500 × 500 | top right |
| `stopwatch-spectated` | Stopwatch | 320 × 136 | top center |
| `stopwatch-list` | Stopwatch List | 992 × 136 | top center, below the stopwatch |

The Angular web app has more widgets under `/widgets/...`, such as sector timing comparison, speed trap leaderboard and weather forecast. They are not on the desktop overlay yet.

## Layout state

`IOverlayLayout` keeps the following for each widget: visible or hidden, X and Y on the stage, and scale. Scale goes from 50% to 200% in steps of 5%. The rules are:

- Positions are kept inside the stage, at the scaled size.
- Edit mode can only be on while at least one widget is visible. Hiding the last widget turns it off.
- The layout is **kept in memory only**. It goes back to the defaults when the app restarts.

## Using the overlay

On the main page, under **In-game overlay**, each widget has **Show/Hide**, **−/+** for the scale, and **Reset** for the default position and scale. **Edit layout** turns on edit mode.

In edit mode:

- the overlay window accepts the mouse and takes focus
- drag a widget to move it. Its label shows the name, position and scale
- scroll over a widget to resize it: scroll up to make it bigger, down to make it smaller
- press <kbd>Esc</kbd> or <kbd>Enter</kbd>, or click **Done**, to finish. The window becomes click-through again

### How a change travels

```mermaid
sequenceDiagram
    participant Main as Main window
    participant Layout as IOverlayLayout (.NET)
    participant Shell as Desktop shell
    participant Overlay as Overlay page
    Main->>Layout: SetVisible / SetScale / SetEditing
    Layout-->>Shell: layout socket {anyVisible, isEditing}
    Shell->>Shell: show or hide window, toggle click-through and focus
    Layout-->>Overlay: re-render with new positions and scale
    Overlay->>Layout: MoveTo / SetScale (drag, wheel), SetEditing(false) (Esc)
```

- **Blazor.** Both pages run in the host process and subscribe to `IOverlayLayout.Changed` directly. The shell's layout socket is served by `OverlayLayoutSocket`.
- **Angular.** The pages call the `api/overlay-layout` endpoints and listen on `ws/overlay-layout`, the same socket the shell uses. See [5. API reference](05-api-reference.md#overlay-layout).

## OBS browser sources

The main page lists, under **OBS Browser Sources**, a URL and a size for each widget and for the full overlay. **Copy URL** puts the URL on the clipboard. If it says *Copy failed*, click into the window and try again: the browser only allows clipboard writes from a focused page.

| Frontend | Widget URL | Full overlay URL |
|---|---|---|
| Blazor | `http://localhost:5100/widgets/{key}` | `http://localhost:5100/overlay` |
| Angular (build output) | `http://localhost:5000/desktop/widgets/{key}` | `http://localhost:5000/desktop/overlay` |
| Angular (`ng serve`) | `http://localhost:4200/desktop/widgets/{key}` | `http://localhost:4200/desktop/overlay` |

- The background is transparent.
- A widget's size is its base size times its scale. If you change the scale, update the source size in OBS too.
- The full overlay is 1920 × 1080 and shows the visible widgets where they are in-game. Edit mode never turns on there, because the URL has no `editable=true`.
- The desktop app, or the host started with `--headless`, has to be running for the sources to work.

## Demo data

The **Data** switch on the main page turns demo data on or off. In the Api, use `GET` and `PUT /api/demo-data`.

- When it is on, a widget that has no live data shows a simulated race. When telemetry arrives, the live data replaces it.
- When it is off, a widget without live data shows nothing.
- The widget previews on the main page always use demo data.
- Over the Api, `ws/{key}?demo=true` always sends demo data, whatever the switch says.

## Telemetry status

The main page shows whether the telemetry listener is running and on which port, and which game it detected. Only one process can listen on UDP port 20777. If another app holds it, the status says so. Close the other app and press **Retry**.

---

[← 2. Desktop app](02-desktop-app.md) · [README](../README.md) · Next: [4. Development →](04-development.md)
