mod commands;
mod games;
mod process;
mod rpc;

use process::AppState;
use std::collections::HashMap;
use std::sync::Mutex;
use tauri::Manager;

#[cfg_attr(mobile, tauri::mobile_entry_point)]
pub fn run() {
    tauri::Builder::default()
        .plugin(tauri_plugin_opener::init())
        .manage(AppState {
            sessions: Mutex::new(HashMap::new()),
        })
        .invoke_handler(tauri::generate_handler![
            commands::platform,
            commands::app_version,
            commands::fetch_games,
            commands::cached_games,
            commands::start_session,
            commands::stop_session,
            commands::list_sessions,
            commands::clear_games,
            commands::open_games_dir,
            commands::discord_running,
            commands::rpc_set,
            commands::rpc_clear
        ])
        .build(tauri::generate_context!())
        .expect("failed to build Zach Free Orbs")
        .run(|app, event| {
            if let tauri::RunEvent::Exit = event {
                process::stop_all(&app.state::<AppState>());
                rpc::clear();
            }
        });
}
