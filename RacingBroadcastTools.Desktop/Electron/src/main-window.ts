import { BrowserWindow, shell } from 'electron';

export function createMainWindow(url: string): BrowserWindow {
    const window = new BrowserWindow({
        width: 1180,
        height: 860,
        minWidth: 760,
        minHeight: 560,
        show: false,
        autoHideMenuBar: true,
        backgroundColor: '#0f1117',
        title: 'Racing Broadcast Tools',
        webPreferences: {
            contextIsolation: true,
            sandbox: true,
            nodeIntegration: false,
        },
    });

    window.once('ready-to-show', () => window.show());
    window.webContents.setWindowOpenHandler(({ url: target }) => {
        void shell.openExternal(target);
        return { action: 'deny' };
    });

    void window.loadURL(url);

    if (process.env['RBT_DEVTOOLS'] === '1')
        window.webContents.openDevTools({ mode: 'detach' });

    return window;
}
