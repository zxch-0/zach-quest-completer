import { invoke } from '@tauri-apps/api/core'
import type { Game, Platform, SessionInfo } from './types'

export async function platform(): Promise<Platform> {
  return invoke<Platform>('platform')
}

export async function appVersion(): Promise<string> {
  return invoke<string>('app_version')
}

export async function fetchGames(): Promise<Game[]> {
  return invoke<Game[]>('fetch_games')
}

export async function cachedGames(): Promise<Game[]> {
  return invoke<Game[]>('cached_games')
}

export async function startSession(
  gameId: string,
  gameName: string,
  exe: string,
  minutes: number
): Promise<SessionInfo> {
  return invoke<SessionInfo>('start_session', { gameId, gameName, exe, minutes })
}

export async function stopSession(gameId: string): Promise<void> {
  await invoke('stop_session', { gameId })
}

export async function listSessions(): Promise<SessionInfo[]> {
  return invoke<SessionInfo[]>('list_sessions')
}

export async function clearGames(): Promise<void> {
  await invoke('clear_games')
}

export async function openGamesDir(): Promise<void> {
  await invoke('open_games_dir')
}

export async function discordRunning(): Promise<boolean> {
  return invoke<boolean>('discord_running')
}

export async function rpcSet(clientId: string, details: string): Promise<void> {
  await invoke('rpc_set', { clientId, details })
}

export async function rpcClear(): Promise<void> {
  await invoke('rpc_clear')
}
