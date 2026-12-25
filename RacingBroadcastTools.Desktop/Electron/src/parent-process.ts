const pollIntervalMs = 1000;

export function watchParentProcess(pid: number, onExit: () => void): void {
    const timer = setInterval(() => {
        if (isRunning(pid))
            return;

        clearInterval(timer);
        onExit();
    }, pollIntervalMs);
}

function isRunning(pid: number): boolean {
    try {
        process.kill(pid, 0);
        return true;
    } catch (error) {
        return (error as NodeJS.ErrnoException).code === 'EPERM';
    }
}
