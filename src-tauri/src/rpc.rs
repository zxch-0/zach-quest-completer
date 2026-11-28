use serde_json::json;
use std::io::{Read, Write};
use std::sync::atomic::{AtomicBool, Ordering};
use std::sync::{Arc, Mutex, OnceLock};
use std::thread::JoinHandle;

struct Rpc {
    stop: Arc<AtomicBool>,
    thread: Option<JoinHandle<()>>,
}

static RPC: OnceLock<Mutex<Option<Rpc>>> = OnceLock::new();

fn slot() -> &'static Mutex<Option<Rpc>> {
    RPC.get_or_init(|| Mutex::new(None))
}

fn frame(op: u32, payload: &serde_json::Value) -> Vec<u8> {
    let body = payload.to_string().into_bytes();
    let mut buffer = Vec::with_capacity(body.len() + 8);
    buffer.extend_from_slice(&op.to_le_bytes());
    buffer.extend_from_slice(&(body.len() as u32).to_le_bytes());
    buffer.extend_from_slice(&body);
    buffer
}

#[cfg(windows)]
fn connect() -> Option<Box<dyn ReadWrite>> {
    for index in 0..10 {
        let path = format!(r"\\.\pipe\discord-ipc-{index}");
        if let Ok(file) = std::fs::OpenOptions::new().read(true).write(true).open(path) {
            return Some(Box::new(file));
        }
    }
    None
}

#[cfg(not(windows))]
fn connect() -> Option<Box<dyn ReadWrite>> {
    use std::os::unix::net::UnixStream;
    let base = std::env::var("XDG_RUNTIME_DIR").unwrap_or_else(|_| "/tmp".to_string());
    for index in 0..10 {
        for prefix in ["", "app/com.discordapp.Discord/", "snap.discord/"] {
            let path = format!("{base}/{prefix}discord-ipc-{index}");
            if let Ok(stream) = UnixStream::connect(path) {
                return Some(Box::new(stream));
            }
        }
    }
    None
}

trait ReadWrite: Read + Write + Send {}
impl<T: Read + Write + Send> ReadWrite for T {}

pub fn set(client_id: &str, details: &str) {
    clear();

    let client_id = client_id.trim().to_string();
    if client_id.is_empty() {
        return;
    }
    let details = details.to_string();

    let stop = Arc::new(AtomicBool::new(false));
    let flag = stop.clone();

    let thread = std::thread::spawn(move || {
        let Some(mut stream) = connect() else {
            return;
        };

        let handshake = json!({ "v": 1, "client_id": client_id });
        if stream.write_all(&frame(0, &handshake)).is_err() {
            return;
        }

        let mut scratch = [0u8; 512];
        let _ = stream.read(&mut scratch);

        let activity = json!({
            "cmd": "SET_ACTIVITY",
            "nonce": "zach-free-orbs",
            "args": {
                "pid": std::process::id(),
                "activity": {
                    "details": details,
                    "state": "Discord quest in progress",
                    "timestamps": { "start": now_ms() }
                }
            }
        });
        let _ = stream.write_all(&frame(1, &activity));

        while !flag.load(Ordering::Relaxed) {
            std::thread::sleep(std::time::Duration::from_millis(700));
        }
    });

    if let Ok(mut guard) = slot().lock() {
        *guard = Some(Rpc {
            stop,
            thread: Some(thread),
        });
    }
}

pub fn clear() {
    if let Ok(mut guard) = slot().lock() {
        if let Some(mut rpc) = guard.take() {
            rpc.stop.store(true, Ordering::Relaxed);
            if let Some(handle) = rpc.thread.take() {
                let _ = handle.join();
            }
        }
    }
}

fn now_ms() -> i64 {
    std::time::SystemTime::now()
        .duration_since(std::time::UNIX_EPOCH)
        .map(|duration| duration.as_millis() as i64)
        .unwrap_or(0)
}
