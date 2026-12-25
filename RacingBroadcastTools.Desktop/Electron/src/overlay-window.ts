import { BrowserWindow, screen, Size } from 'electron';

export class OverlayWindow {
    private window: BrowserWindow | null = null;
    private interactive = false;

    constructor(private readonly url: (viewport: Size) => string) { }

    show(): void {
        const window = this.window ?? this.create();
        if (window.isVisible())
            return;

        window.showInactive();
        coverPrimaryDisplay(window);
    }

    hide(): void {
        this.window?.hide();
    }

    setInteractive(interactive: boolean): void {
        if (this.interactive === interactive)
            return;

        this.interactive = interactive;
        const window = this.window;
        if (!window)
            return;

        window.setIgnoreMouseEvents(!interactive);
        window.setFocusable(interactive);
        if (interactive)
            window.focus();
    }

    destroy(): void {
        this.window?.destroy();
        this.window = null;
    }

    private create(): BrowserWindow {
        const { bounds } = screen.getPrimaryDisplay();
        const window = new BrowserWindow({
            ...bounds,
            show: false,
            frame: false,
            transparent: true,
            backgroundColor: '#00000000',
            resizable: false,
            movable: false,
            minimizable: false,
            maximizable: false,
            fullscreenable: false,
            skipTaskbar: true,
            hasShadow: false,
            focusable: this.interactive,
            alwaysOnTop: true,
            title: 'Racing Broadcast Tools overlay',
            webPreferences: {
                contextIsolation: true,
                sandbox: true,
                nodeIntegration: false,
                backgroundThrottling: false,
            },
        });

        window.setAlwaysOnTop(true, 'screen-saver');
        window.setVisibleOnAllWorkspaces(true, { visibleOnFullScreen: true });
        window.setIgnoreMouseEvents(!this.interactive);
        window.on('closed', () => {
            if (this.window === window)
                this.window = null;
        });

        void window.loadURL(this.url(bounds));
        this.window = window;
        return window;
    }
}

function coverPrimaryDisplay(window: BrowserWindow): void {
    const { bounds } = screen.getPrimaryDisplay();
    const current = window.getBounds();
    if (current.x !== bounds.x || current.y !== bounds.y || current.width !== bounds.width || current.height !== bounds.height)
        window.setBounds(bounds);
}
