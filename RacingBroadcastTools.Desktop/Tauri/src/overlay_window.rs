use tauri::{AppHandle, Monitor, PhysicalPosition, PhysicalSize, Url, WebviewUrl, WebviewWindow, WebviewWindowBuilder, WindowEvent};

use crate::debugging;

pub struct OverlayWindow {
    app: AppHandle,
    url: Url,
    window: Option<WebviewWindow>,
    visible: bool,
    interactive: bool,
}

impl OverlayWindow {
    pub fn new(app: AppHandle, url: Url) -> Self {
        Self { app, url, window: None, visible: false, interactive: false }
    }

    pub fn show(&mut self) {
        if self.visible {
            return;
        }

        match &self.window {
            Some(window) => {
                cover_primary_monitor(&self.app, window);
                platform::show_without_activation(window);
            }
            None => match self.create() {
                Ok(window) => self.window = Some(window),
                Err(error) => {
                    eprintln!("Could not create the overlay window: {error}");
                    return;
                }
            },
        }

        self.visible = true;
    }

    pub fn hide(&mut self) {
        if !self.visible {
            return;
        }

        if let Some(window) = &self.window {
            platform::hide(window);
        }

        self.visible = false;
    }

    pub fn set_interactive(&mut self, interactive: bool) {
        if self.interactive == interactive {
            return;
        }

        self.interactive = interactive;
        let Some(window) = &self.window else {
            return;
        };

        let _ = window.set_ignore_cursor_events(!interactive);
        let _ = window.set_focusable(interactive);
        if interactive {
            let _ = window.set_focus();
        }
    }

    fn create(&self) -> tauri::Result<WebviewWindow> {
        let monitor = primary_monitor(&self.app)?;
        let scale = monitor.scale_factor();
        let position = monitor.position().to_logical::<f64>(scale);
        let size = monitor.size().to_logical::<f64>(scale);

        let builder = WebviewWindowBuilder::new(&self.app, "overlay", WebviewUrl::External(self.viewport_url(size.width, size.height)))
            .title("Racing Broadcast Tools overlay")
            .position(position.x, position.y)
            .inner_size(size.width, size.height)
            .decorations(false)
            .transparent(true)
            .shadow(false)
            .resizable(false)
            .maximizable(false)
            .minimizable(false)
            .skip_taskbar(true)
            .always_on_top(true)
            .visible_on_all_workspaces(true)
            .focused(false)
            .focusable(self.interactive)
            .visible(true);

        let window = debugging::with_remote_debugging(builder).build()?;
        window.set_ignore_cursor_events(!self.interactive)?;
        window.on_window_event(|event| {
            if let WindowEvent::CloseRequested { api, .. } = event {
                api.prevent_close();
            }
        });

        cover_primary_monitor(&self.app, &window);
        Ok(window)
    }

    fn viewport_url(&self, width: f64, height: f64) -> Url {
        let mut url = self.url.clone();
        url.query_pairs_mut()
            .append_pair("vw", &(width.round() as u32).to_string())
            .append_pair("vh", &(height.round() as u32).to_string());
        url
    }
}

fn primary_monitor(app: &AppHandle) -> tauri::Result<Monitor> {
    app.primary_monitor()?
        .or_else(|| app.available_monitors().ok()?.into_iter().next())
        .ok_or_else(|| tauri::Error::Io(std::io::Error::other("no display was found")))
}

fn cover_primary_monitor(app: &AppHandle, window: &WebviewWindow) {
    let Ok(monitor) = primary_monitor(app) else {
        return;
    };

    let position = *monitor.position();
    let size = *monitor.size();
    if window.outer_position().ok() != Some(position) {
        let _ = window.set_position(PhysicalPosition::new(position.x, position.y));
    }
    if window.outer_size().ok() != Some(size) {
        let _ = window.set_size(PhysicalSize::new(size.width, size.height));
    }
}

#[cfg(windows)]
mod platform {
    use tauri::WebviewWindow;
    use windows_sys::Win32::UI::WindowsAndMessaging::{SHOW_WINDOW_CMD, SW_HIDE, SW_SHOWNOACTIVATE, ShowWindow};

    pub fn show_without_activation(window: &WebviewWindow) {
        show(window, SW_SHOWNOACTIVATE);
    }

    pub fn hide(window: &WebviewWindow) {
        show(window, SW_HIDE);
    }

    fn show(window: &WebviewWindow, command: SHOW_WINDOW_CMD) {
        if let Ok(hwnd) = window.hwnd() {
            unsafe {
                ShowWindow(hwnd.0, command);
            }
        }
    }
}

#[cfg(not(windows))]
mod platform {
    use tauri::WebviewWindow;

    pub fn show_without_activation(window: &WebviewWindow) {
        let _ = window.show();
    }

    pub fn hide(window: &WebviewWindow) {
        let _ = window.hide();
    }
}
