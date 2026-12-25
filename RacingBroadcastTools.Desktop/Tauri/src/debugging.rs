use tauri::{AppHandle, WebviewWindow, WebviewWindowBuilder};

const WEBVIEW2_DEFAULT_ARGS: &str = "--disable-features=msWebOOUI,msPdfOOUI,msSmartScreenProtection";

pub fn with_remote_debugging<'a>(builder: WebviewWindowBuilder<'a, tauri::Wry, AppHandle>) -> WebviewWindowBuilder<'a, tauri::Wry, AppHandle> {
    match std::env::var("RBT_REMOTE_DEBUGGING_PORT") {
        Ok(port) if !port.is_empty() => {
            builder.additional_browser_args(&format!("{WEBVIEW2_DEFAULT_ARGS} --remote-debugging-port={port}"))
        }
        _ => builder,
    }
}

pub fn open_devtools_if_requested(window: &WebviewWindow) {
    if std::env::var("RBT_DEVTOOLS").as_deref() == Ok("1") {
        window.open_devtools();
    }
}
