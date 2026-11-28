use crate::games::{self, Game};
use crate::process::{self, AppState, SessionInfo};
use crate::rpc;
use std::path::{Path, PathBuf};
use std::process::{Command, Stdio};
use std::time::{Duration, SystemTime, UNIX_EPOCH};
use tauri::{AppHandle, Manager, State};

const DETECTABLE: &str = "https://discord.com/api/v9/applications/detectable";
const RUNNER: &str = "runner-win.exe";

#[tauri::command]
pub fn platform() -> String {
    std::env::consts::OS.to_string()
}

#[tauri::command]
pub fn app_version(app: AppHandle) -> String {
    app.package_info().version.to_string()
}

fn data_root(app: &AppHandle) -> Result<PathBuf, String> {
    let dir = app.path().app_data_dir().map_err(|err| err.to_string())?;
    std::fs::create_dir_all(&dir).map_err(|err| err.to_string())?;
    Ok(dir)
}

fn games_root(app: &AppHandle) -> Result<PathBuf, String> {
    let dir = data_root(app)?.join("games");
    std::fs::create_dir_all(&dir).map_err(|err| err.to_string())?;
    Ok(dir)
}

fn cache_path(app: &AppHandle) -> Result<PathBuf, String> {
    Ok(data_root(app)?.join("games.json"))
}

async fn download() -> Result<Vec<Game>, String> {
    let client = reqwest::Client::builder()
        .timeout(Duration::from_secs(20))
        .user_agent("ZachFreeOrbs/1.0 (+https://github.com)")
        .build()
        .map_err(|err| err.to_string())?;

    let response = client.get(DETECTABLE).send().await.map_err(|err| err.to_string())?;
    if !response.status().is_success() {
        return Err(format!("Discord responded with {}", response.status()));
    }

    let bytes = response.bytes().await.map_err(|err| err.to_string())?;
    games::parse(&bytes)
}

#[tauri::command]
pub async fn fetch_games(app: AppHandle) -> Result<Vec<Game>, String> {
    let cache = cache_path(&app)?;

    match download().await {
        Ok(list) => {
            if let Ok(encoded) = serde_json::to_vec(&list) {
                let _ = std::fs::write(&cache, encoded);
            }
            Ok(list)
        }
        Err(err) => {
            if let Ok(bytes) = std::fs::read(&cache) {
                if let Ok(list) = serde_json::from_slice::<Vec<Game>>(&bytes) {
                    return Ok(list);
                }
            }
            Err(err)
        }
    }
}

#[tauri::command]
pub fn cached_games(app: AppHandle) -> Result<Vec<Game>, String> {
    let cache = cache_path(&app)?;
    let bytes = std::fs::read(cache).map_err(|err| err.to_string())?;
    serde_json::from_slice(&bytes).map_err(|err| err.to_string())
}

fn sanitize(segment: &str) -> String {
    let cleaned: String = segment
        .chars()
        .map(|ch| if ch.is_ascii_alphanumeric() || ch == '-' || ch == '_' || ch == '.' { ch } else { '_' })
        .collect();
    if cleaned.trim_matches('.').is_empty() {
        "game".to_string()
    } else {
        cleaned
    }
}

fn relative_exe(exe: &str) -> PathBuf {
    let normalized = exe.replace('\\', "/");
    let mut path = PathBuf::new();
    for segment in normalized.split('/').filter(|part| !part.is_empty() && *part != ".") {
        if segment == ".." {
            continue;
        }
        path.push(sanitize(segment));
    }
    if path.as_os_str().is_empty() {
        path.push("game.exe");
    }
    path
}

fn resolve_template(app: &AppHandle) -> Result<PathBuf, String> {
    let mut candidates: Vec<PathBuf> = Vec::new();

    if let Ok(resource) = app.path().resource_dir() {
        candidates.push(resource.join("resources").join(RUNNER));
        candidates.push(resource.join(RUNNER));
    }
    if let Ok(exe) = std::env::current_exe() {
        if let Some(parent) = exe.parent() {
            candidates.push(parent.join("resources").join(RUNNER));
            candidates.push(parent.join(RUNNER));
        }
    }
    candidates.push(PathBuf::from(env!("CARGO_MANIFEST_DIR")).join("resources").join(RUNNER));

    for candidate in candidates {
        if candidate.is_file() {
            return Ok(candidate);
        }
    }

    #[cfg(not(windows))]
    {
        for fallback in ["/bin/sleep", "/usr/bin/sleep"] {
            let path = PathBuf::from(fallback);
            if path.is_file() {
                return Ok(path);
            }
        }
    }

    Err("runner not found: run `pnpm build:runner` before compiling.".to_string())
}

fn now_ms() -> i64 {
    SystemTime::now()
        .duration_since(UNIX_EPOCH)
        .map(|duration| duration.as_millis() as i64)
        .unwrap_or(0)
}

#[tauri::command]
pub fn start_session(
    app: AppHandle,
    state: State<'_, AppState>,
    game_id: String,
    game_name: String,
    exe: String,
    minutes: u32,
) -> Result<SessionInfo, String> {
    let minutes = minutes.clamp(1, 180);

    {
        let mut guard = state.lock();
        if let Some(managed) = guard.get_mut(&game_id) {
            match managed.child.try_wait() {
                Ok(None) => return Ok(managed.info.clone()),
                _ => {
                    guard.remove(&game_id);
                }
            }
        }
    }

    let template = resolve_template(&app)?;
    let root = games_root(&app)?.join(sanitize(&game_id));
    let relative = relative_exe(&exe);
    let destination = root.join(&relative);

    if let Some(parent) = destination.parent() {
        std::fs::create_dir_all(parent).map_err(|err| err.to_string())?;
    }

    if !destination.exists() {
        std::fs::copy(&template, &destination).map_err(|err| err.to_string())?;
    }

    #[cfg(unix)]
    {
        use std::os::unix::fs::PermissionsExt;
        let _ = std::fs::set_permissions(&destination, std::fs::Permissions::from_mode(0o755));
    }

    let stop_file = destination.with_file_name(".nebula-stop");
    let _ = std::fs::remove_file(&stop_file);

    let mut command = Command::new(&destination);
    command
        .current_dir(destination.parent().unwrap_or(Path::new(".")))
        .stdin(Stdio::null())
        .stdout(Stdio::null())
        .stderr(Stdio::null());

    #[cfg(windows)]
    {
        use std::os::windows::process::CommandExt;
        command.creation_flags(0x0800_0000);
    }

    #[cfg(not(windows))]
    {
        command.arg((minutes * 60).to_string());
    }

    let child = command.spawn().map_err(|err| err.to_string())?;

    let info = SessionInfo {
        game_id: game_id.clone(),
        game_name,
        pid: child.id(),
        started_at: now_ms(),
        path: destination.to_string_lossy().to_string(),
    };

    state.lock().insert(
        game_id,
        process::Managed {
            info: info.clone(),
            child,
        },
    );

    Ok(info)
}

#[tauri::command]
pub fn stop_session(state: State<'_, AppState>, game_id: String) -> Result<(), String> {
    let mut guard = state.lock();
    if let Some(mut managed) = guard.remove(&game_id) {
        let marker = PathBuf::from(&managed.info.path).with_file_name(".nebula-stop");
        let _ = std::fs::write(&marker, b"stop");
        std::thread::sleep(Duration::from_millis(220));
        process::kill(&mut managed.child);
    }
    Ok(())
}

#[tauri::command]
pub fn list_sessions(state: State<'_, AppState>) -> Vec<SessionInfo> {
    let mut guard = state.lock();
    let dead: Vec<String> = guard
        .iter_mut()
        .filter_map(|(id, managed)| match managed.child.try_wait() {
            Ok(Some(_)) => Some(id.clone()),
            _ => None,
        })
        .collect();

    for id in dead {
        guard.remove(&id);
    }

    guard.values().map(|managed| managed.info.clone()).collect()
}

#[tauri::command]
pub fn clear_games(app: AppHandle, state: State<'_, AppState>) -> Result<(), String> {
    process::stop_all(&state);
    let root = games_root(&app)?;
    if root.exists() {
        std::fs::remove_dir_all(&root).map_err(|err| err.to_string())?;
    }
    std::fs::create_dir_all(&root).map_err(|err| err.to_string())?;
    Ok(())
}

#[tauri::command]
pub fn open_games_dir(app: AppHandle) -> Result<(), String> {
    let root = games_root(&app)?;
    tauri_plugin_opener::open_path(root.to_string_lossy().to_string(), None::<String>)
        .map_err(|err| err.to_string())
}

#[tauri::command]
pub fn discord_running() -> bool {
    use sysinfo::System;
    let mut system = System::new_all();
    system.refresh_processes();
    system.processes().values().any(|process| {
        let name = process.name().to_string_lossy().to_lowercase();
        name == "discord.exe" || name == "discord" || name.starts_with("discord")
    })
}

#[tauri::command]
pub fn rpc_set(client_id: String, details: String) {
    rpc::set(&client_id, &details);
}

#[tauri::command]
pub fn rpc_clear() {
    rpc::clear();
}
