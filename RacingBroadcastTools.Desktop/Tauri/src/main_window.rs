use tauri::webview::NewWindowResponse;
use tauri::window::Color;
use tauri::{AppHandle, Url, WebviewUrl, WebviewWindow, WebviewWindowBuilder, WindowEvent};

use crate::debugging;

pub fn create(app: &AppHandle, url: &Url) -> tauri::Result<WebviewWindow> {
    let builder = WebviewWindowBuilder::new(app, "main", WebviewUrl::External(url.clone()))
        .title("Racing Broadcast Tools")
        .inner_size(1180.0, 860.0)
        .min_inner_size(760.0, 560.0)
        .background_color(Color(0x0f, 0x11, 0x17, 0xff))
        .on_new_window(|_, _| NewWindowResponse::Deny);

    let window = debugging::with_remote_debugging(builder).build()?;

    let app = app.clone();
    window.on_window_event(move |event| {
        if let WindowEvent::Destroyed = event {
            app.exit(0);
        }
    });

    debugging::open_devtools_if_requested(&window);
    Ok(window)
}
