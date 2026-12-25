use crate::layout_socket::OverlayLayoutState;
use crate::overlay_window::OverlayWindow;

pub struct OverlayController {
    overlay: OverlayWindow,
}

impl OverlayController {
    pub fn new(overlay: OverlayWindow) -> Self {
        Self { overlay }
    }

    pub fn apply(&mut self, state: OverlayLayoutState) {
        if !state.any_visible {
            self.overlay.set_interactive(false);
            self.overlay.hide();
            return;
        }

        self.overlay.show();
        self.overlay.set_interactive(state.is_editing);
    }
}
