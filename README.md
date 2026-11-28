# Zach Free Orbs (private)

Desktop app that **finishes Discord Quests without installing the games**.

Download the zip, double-click `Install.cmd`, done. **No Rust, no Node, no package manager, no
build server.** The app is compiled on your machine by the .NET Framework compiler that already
ships with Windows 10 and 11.

## Install

1. Download the repository zip.
2. Right-click the zip → **Properties** → check **Unblock** (Windows marks downloaded archives).
3. Extract it anywhere.
4. Double-click `Install.cmd`.

The installer builds the app, puts it in `%LOCALAPPDATA%\ZachFreeOrbs`, creates Desktop and Start
Menu shortcuts, registers a proper uninstaller, and launches it. Nothing is written outside your
user profile and no administrator rights are needed.

If SmartScreen shows up, choose **More info → Run anyway**: the binary is compiled locally and is
not code-signed.

## Uninstall

Settings → Apps → *Zach Free Orbs (private)* → Uninstall, or run `Uninstall.cmd` from the install
folder.

## Use

1. Start Discord and leave it visible (not Invisible).
2. Open the quest in Discord and note which game it asks for.
3. Find that game in the app, pick a duration, hit **Launch**.
4. Wait for the timer. The runner stops on its own and the quest validates.

One game at a time is enough. The stand-in files live in `%LOCALAPPDATA%\ZachFreeOrbs\games` and can
be wiped from the settings.

## How it works

1. The app fetches the list of **detectable** games from the Discord API
   (`/api/v9/applications/detectable`), the same source the original project uses. The installer
   already seeds that list, and every successful refresh caches it, so the catalogue survives
   offline starts.
2. Launching a game copies a tiny stand-in executable under the exact game executable name, inside
   `games\<game-id>\<sub-folder>\<exe>`.
3. The stand-in opens a small window and stays alive, so Discord sees the game running.
4. A timer kills it cleanly when the duration is over.

## Layout

| Path | Purpose |
| --- | --- |
| `Install.cmd` | Compiles and installs everything |
| `Uninstall.cmd` | Removes app, shortcuts and registry entry |
| `Build.cmd` | Local build into `dist\app` (no install) |
| `pack.cmd` | Produces a distributable zip |
| `src/app/` | Application (WinForms, GDI+ effects, quest engine) |
| `src/runner/` | Stand-in process shown to Discord |

## Requirements

- Windows 10 or 11, 64-bit
- .NET Framework 4.8 (preinstalled on Windows 10 1903+ and Windows 11)

Nothing else. The app targets `anycpu` and only uses in-box assemblies.

## Notes

- **Rich Presence** is experimental: it publishes an activity over the Discord IPC, but does not
  validate quests on its own.
- Visual effects (drifting embers, red spotlight, card reveals) can be disabled in the settings; the
  grid stays virtualized and only paints visible rows either way.
- Independent project, not affiliated with Discord Inc.

## License

MIT.
