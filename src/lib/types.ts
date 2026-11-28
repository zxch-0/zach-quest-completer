export type Platform = 'win' | 'mac' | 'linux'

export interface GameExecutable {
  os: string
  name: string
}

export interface Game {
  id: string
  name: string
  aliases: string[]
  executables: GameExecutable[]
  icon?: string | null
  hook: boolean
}

export interface SessionInfo {
  gameId: string
  gameName: string
  pid: number
  startedAt: number
  path: string
}

export type SortMode = 'relevance' | 'az' | 'za'

export type ToastKind = 'success' | 'error' | 'info' | 'warn'

export interface Toast {
  id: number
  message: string
  kind: ToastKind
}
