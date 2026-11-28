# Zach Free Orbs (private)

Desktop app that **finishes Discord Quests without installing the games**.

Zach Free Orbs uses the same approach as `discord-quest-completer`: it creates tiny stand-in
executables carrying the exact game executable name, launches them from the right folder, and
Discord detects them as a real running game. The interface is fully rebuilt: glassmorphism,
animated aurora, virtualized grid, session dock with progress rings.

## How it works

1. The app fetches the list of **detectable** games from the Discord API
   (`/api/v9/applications/detectable`) and caches it locally.
2. When a session starts, it copies a ~130 KB runner under the game executable name, inside
   `app-data/games/<game-id>/<sub-folder>/<exe>`.
3. The runner opens a small window and stays alive. Discord sees it running.
4. A timer (15 min by default) stops the runner automatically and cleanly.

One active game is enough. Discord must be running, outside Invisible mode.

## Install (end user)

1. Download the latest release (NSIS or MSI installer).
2. Install and open the app.
3. Find the quest in Discord, pick the matching game here, hit **Launch**.
4. Wait for the timer to finish, then claim the reward in Discord.

## Development

Requirements: stable Rust, Node 20+, pnpm, and the Tauri system dependencies.

    pnpm install
    pnpm build:runner
    pnpm fetch:games
    pnpm tauri icon public/logo.svg
    pnpm tauri dev

`pnpm build:runner` compiles the Windows runner into `src-tauri/resources`. `pnpm fetch:games`
writes a bundled offline catalogue. `pnpm tauri icon` regenerates the icon set (needed before a
first `pnpm tauri build`).

Production build:

    pnpm tauri build

## Architecture

| Path | Purpose |
| --- | --- |
| `src/` | Vue 3 + TypeScript interface (virtualized grid, dock, settings) |
| `src-tauri/src/commands.rs` | Tauri commands: catalogue, sessions, folder, Discord detection |
| `src-tauri/src/process.rs` | Registry of spawned processes and clean shutdown |
| `src-tauri/src/rpc.rs` | Experimental Rich Presence over the Discord IPC |
| `src-win/` | Stand-in Win32 runner in plain Rust (FFI, no dependency) |
| `scripts/` | Runner build and catalogue fetching |

## Platforms

- **Windows 10/11**: full support (native runner, stand-in window).
- **Linux / macOS**: fallback support. The runner is then a copy of `sleep` renamed to the target
  executable, which is enough for Discord's process detection on those systems.

## Notes

- Stand-in files accumulate in the app data folder; **Clean runners** in the settings removes them.
- **Rich Presence** is experimental: it publishes an activity through the Discord IPC with an
  application ID, but does not validate quests on its own.
- Visual effects can be disabled in the settings for low-end machines.

## License

MIT. Independent project, not affiliated with Discord Inc.
