use std::thread;
use std::time::Duration;

use serde::Deserialize;
use tungstenite::Message;

const INITIAL_RETRY_DELAY: Duration = Duration::from_secs(1);
const MAX_RETRY_DELAY: Duration = Duration::from_secs(10);

#[derive(Clone, Copy, Default, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct OverlayLayoutState {
    pub any_visible: bool,
    pub is_editing: bool,
}

pub fn spawn(url: String, mut on_state: impl FnMut(OverlayLayoutState) + Send + 'static) {
    thread::spawn(move || {
        let mut retry_delay = INITIAL_RETRY_DELAY;
        let mut last = OverlayLayoutState::default();

        loop {
            if let Ok((mut socket, _)) = tungstenite::connect(url.as_str()) {
                retry_delay = INITIAL_RETRY_DELAY;

                loop {
                    match socket.read() {
                        Ok(Message::Text(text)) => {
                            if let Ok(state) = serde_json::from_str::<OverlayLayoutState>(text.as_str()) {
                                last = state;
                                on_state(state);
                            }
                        }
                        Ok(Message::Close(_)) | Err(_) => break,
                        Ok(_) => {}
                    }
                }

                last.is_editing = false;
                on_state(last);
            }

            thread::sleep(retry_delay);
            retry_delay = (retry_delay * 2).min(MAX_RETRY_DELAY);
        }
    });
}
