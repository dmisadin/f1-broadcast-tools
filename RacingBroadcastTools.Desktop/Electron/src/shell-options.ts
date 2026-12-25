import { app } from 'electron';

export interface ShellOptions {
    mainUrl: string;
    overlayUrl: string;
    layoutSocketUrl: string;
    parentPid: number | null;
}

export function readShellOptions(): ShellOptions | null {
    const mainUrl = app.commandLine.getSwitchValue('rbt-main-url');
    const overlayUrl = app.commandLine.getSwitchValue('rbt-overlay-url');
    const layoutSocketUrl = app.commandLine.getSwitchValue('rbt-layout-socket');
    if (!mainUrl || !overlayUrl || !layoutSocketUrl)
        return null;

    const parentPid = Number(app.commandLine.getSwitchValue('rbt-parent-pid'));

    return {
        mainUrl,
        overlayUrl,
        layoutSocketUrl,
        parentPid: Number.isInteger(parentPid) && parentPid > 0 ? parentPid : null,
    };
}
