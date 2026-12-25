use std::collections::HashMap;

use tauri::Url;

pub struct ShellOptions {
    pub main_url: Url,
    pub overlay_url: Url,
    pub layout_socket_url: String,
    pub parent_pid: Option<u32>,
}

impl ShellOptions {
    pub fn from_args(args: impl IntoIterator<Item = String>) -> Option<Self> {
        let mut switches: HashMap<String, String> = args
            .into_iter()
            .filter_map(|arg| {
                let (name, value) = arg.strip_prefix("--rbt-")?.split_once('=')?;
                Some((name.to_owned(), value.to_owned()))
            })
            .collect();

        Some(Self {
            main_url: switches.get("main-url")?.parse().ok()?,
            overlay_url: switches.get("overlay-url")?.parse().ok()?,
            layout_socket_url: switches.remove("layout-socket")?,
            parent_pid: switches
                .get("parent-pid")
                .and_then(|pid| pid.parse().ok())
                .filter(|pid| *pid > 0),
        })
    }
}
