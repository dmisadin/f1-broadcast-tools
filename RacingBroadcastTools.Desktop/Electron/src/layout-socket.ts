export interface OverlayLayoutState {
    anyVisible: boolean;
    isEditing: boolean;
}

const initialRetryDelayMs = 1000;
const maxRetryDelayMs = 10_000;

export class LayoutSocket {
    private socket: WebSocket | null = null;
    private retryTimer: ReturnType<typeof setTimeout> | undefined;
    private retryDelayMs = initialRetryDelayMs;
    private stopped = true;
    private last: OverlayLayoutState = { anyVisible: false, isEditing: false };

    constructor(private readonly url: string, private readonly onState: (state: OverlayLayoutState) => void) { }

    start(): void {
        this.stopped = false;
        this.open();
    }

    stop(): void {
        this.stopped = true;
        clearTimeout(this.retryTimer);
        this.socket?.close();
        this.socket = null;
    }

    private open(): void {
        const socket = new WebSocket(this.url);
        this.socket = socket;

        socket.onopen = () => this.retryDelayMs = initialRetryDelayMs;

        socket.onmessage = event => {
            const layout = JSON.parse(String(event.data)) as OverlayLayoutState;
            this.publish({ anyVisible: layout.anyVisible, isEditing: layout.isEditing });
        };

        socket.onclose = () => {
            if (this.socket !== socket)
                return;

            this.publish({ ...this.last, isEditing: false });
            this.scheduleRetry();
        };
    }

    private publish(state: OverlayLayoutState): void {
        this.last = state;
        this.onState(state);
    }

    private scheduleRetry(): void {
        if (this.stopped)
            return;

        clearTimeout(this.retryTimer);
        this.retryTimer = setTimeout(() => this.open(), this.retryDelayMs);
        this.retryDelayMs = Math.min(this.retryDelayMs * 2, maxRetryDelayMs);
    }
}
