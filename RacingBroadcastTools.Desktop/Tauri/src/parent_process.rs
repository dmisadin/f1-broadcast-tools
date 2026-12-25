use std::thread;

pub fn watch(pid: u32, on_exit: impl FnOnce() + Send + 'static) {
    thread::spawn(move || {
        if wait_for_exit(pid) {
            on_exit();
        }
    });
}

#[cfg(windows)]
fn wait_for_exit(pid: u32) -> bool {
    use windows_sys::Win32::Foundation::{CloseHandle, ERROR_INVALID_PARAMETER, GetLastError};
    use windows_sys::Win32::System::Threading::{INFINITE, OpenProcess, PROCESS_SYNCHRONIZE, WaitForSingleObject};

    unsafe {
        let process = OpenProcess(PROCESS_SYNCHRONIZE, 0, pid);
        if process.is_null() {
            return GetLastError() == ERROR_INVALID_PARAMETER;
        }

        WaitForSingleObject(process, INFINITE);
        CloseHandle(process);
    }

    true
}

#[cfg(unix)]
fn wait_for_exit(pid: u32) -> bool {
    use std::time::Duration;

    loop {
        let alive = unsafe { libc::kill(pid as libc::pid_t, 0) } == 0
            || std::io::Error::last_os_error().raw_os_error() == Some(libc::EPERM);

        if !alive {
            return true;
        }

        thread::sleep(Duration::from_secs(1));
    }
}
