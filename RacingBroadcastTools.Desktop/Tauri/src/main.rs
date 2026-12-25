#![windows_subsystem = "windows"]

mod debugging;
mod error_dialog;
mod layout_socket;
mod main_window;
mod overlay_controller;
mod overlay_window;
mod parent_process;
mod shell_options;

use overlay_controller::OverlayController;
use overlay_window::OverlayWindow;
use shell_options::ShellOptions;

fn main() {
    let Some(options) = ShellOptions::from_args(std::env::args().skip(1)) else {
        error_dialog::show("Start RacingBroadcastTools.Desktop instead of opening the Tauri shell directly.");
        std::process::exit(1);
    };

    let result = tauri::Builder::default()
        .setup(move |app| {
            let handle = app.handle().clone();
            main_window::create(&handle, &options.main_url)?;

            let mut controller = OverlayController::new(OverlayWindow::new(handle.clone(), options.overlay_url.clone()));
            layout_socket::spawn(options.layout_socket_url.clone(), move |state| controller.apply(state));

            if let Some(pid) = options.parent_pid {
                parent_process::watch(pid, move || handle.exit(0));
            }

            Ok(())
        })
        .run(tauri::generate_context!());

    if let Err(error) = result {
        error_dialog::show(&format!("Racing Broadcast Tools could not open its windows.\n\n{error}"));
        std::process::exit(1);
    }
}
