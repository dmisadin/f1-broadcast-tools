import { LayoutSocket, OverlayLayoutState } from './layout-socket';
import { OverlayWindow } from './overlay-window';

export class OverlayController {
    private readonly socket: LayoutSocket;

    constructor(private readonly overlay: OverlayWindow, layoutSocketUrl: string) {
        this.socket = new LayoutSocket(layoutSocketUrl, state => this.apply(state));
    }

    start(): void {
        this.socket.start();
    }

    dispose(): void {
        this.socket.stop();
        this.overlay.destroy();
    }

    private apply(state: OverlayLayoutState): void {
        if (!state.anyVisible) {
            this.overlay.setInteractive(false);
            this.overlay.hide();
            return;
        }

        this.overlay.show();
        this.overlay.setInteractive(state.isEditing);
    }
}
