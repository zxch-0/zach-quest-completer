use serde::Serialize;
use std::collections::HashMap;
use std::process::Child;
use std::sync::Mutex;

#[derive(Clone, Serialize)]
#[serde(rename_all = "camelCase")]
pub struct SessionInfo {
    pub game_id: String,
    pub game_name: String,
    pub pid: u32,
    pub started_at: i64,
    pub path: String,
}

pub struct Managed {
    pub info: SessionInfo,
    pub child: Child,
}

pub struct AppState {
    pub sessions: Mutex<HashMap<String, Managed>>,
}

impl AppState {
    pub fn lock(&self) -> std::sync::MutexGuard<'_, HashMap<String, Managed>> {
        self.sessions.lock().unwrap_or_else(|err| err.into_inner())
    }
}

pub fn stop_all(state: &AppState) {
    let mut guard = state.lock();
    for (_, mut managed) in guard.drain() {
        kill(&mut managed.child);
    }
}

pub fn kill(child: &mut Child) {
    let pid = child.id();
    #[cfg(windows)]
    {
        let _ = std::process::Command::new("taskkill")
            .args(["/PID", &pid.to_string(), "/T", "/F"])
            .creation_flags(0x0800_0000)
            .output();
    }
    #[cfg(not(windows))]
    {
        let _ = std::process::Command::new("kill")
            .args(["-TERM", &pid.to_string()])
            .output();
    }
    let _ = child.kill();
    let _ = child.wait();
}

#[cfg(windows)]
use std::os::windows::process::CommandExt;
