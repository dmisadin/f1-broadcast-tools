import { app, BrowserWindow, dialog, Size } from 'electron';
import { createMainWindow } from './main-window';
import { OverlayController } from './overlay-controller';
import { OverlayWindow } from './overlay-window';
import { watchParentProcess } from './parent-process';
import { readShellOptions, ShellOptions } from './shell-options';

const remoteDebuggingPort = process.env['RBT_REMOTE_DEBUGGING_PORT'];
if (remoteDebuggingPort)
    app.commandLine.appendSwitch('remote-debugging-port', remoteDebuggingPort);

let mainWindow: BrowserWindow | null = null;
let overlayController: OverlayController | null = null;

const options = readShellOptions();

if (!options) {
    void app.whenReady().then(() => {
        dialog.showErrorBox('Racing Broadcast Tools', 'Start RacingBroadcastTools.Desktop instead of opening the Electron shell directly.');
        app.quit();
    });
} else if (!app.requestSingleInstanceLock()) {
    app.quit();
} else {
    app.on('second-instance', focusMainWindow);
    void app.whenReady().then(() => start(options));
}

function start(shell: ShellOptions): void {
    mainWindow = createMainWindow(shell.mainUrl);
    mainWindow.on('closed', () => {
        mainWindow = null;
        app.quit();
    });

    overlayController = new OverlayController(
        new OverlayWindow(viewport => withViewport(shell.overlayUrl, viewport)),
        shell.layoutSocketUrl);
    overlayController.start();

    if (shell.parentPid !== null)
        watchParentProcess(shell.parentPid, () => app.quit());
}

function withViewport(url: string, viewport: Size): string {
    const target = new URL(url);
    target.searchParams.set('vw', String(viewport.width));
    target.searchParams.set('vh', String(viewport.height));
    return target.toString();
}

function focusMainWindow(): void {
    if (!mainWindow)
        return;

    if (mainWindow.isMinimized())
        mainWindow.restore();
    mainWindow.focus();
}

app.on('before-quit', () => {
    overlayController?.dispose();
    overlayController = null;
});

app.on('window-all-closed', () => app.quit());
