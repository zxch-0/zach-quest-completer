import { computed, ref } from 'vue'
import * as ipc from '../lib/ipc'
import type { SessionInfo } from '../lib/types'

export interface ActiveSession extends SessionInfo {
  durationMs: number
}

export function useSessions() {
  const items = ref<ActiveSession[]>([])
  const now = ref(Date.now())
  let ticker: number | undefined
  let onDone: ((session: ActiveSession) => void) | null = null

  function ensureTicker() {
    if (ticker !== undefined) return
    ticker = window.setInterval(() => {
      now.value = Date.now()
      const expired = items.value.filter((session) => remaining(session) <= 0)
      expired.forEach((session) => {
        void stop(session.gameId)
        onDone?.(session)
      })
    }, 500)
  }

  function setOnDone(handler: (session: ActiveSession) => void) {
    onDone = handler
  }

  function remaining(session: ActiveSession): number {
    return session.startedAt + session.durationMs - now.value
  }

  function progress(session: ActiveSession): number {
    if (session.durationMs <= 0) return 1
    const elapsed = now.value - session.startedAt
    return Math.min(1, Math.max(0, elapsed / session.durationMs))
  }

  async function refresh() {
    try {
      const running = await ipc.listSessions()
      const known = new Map(items.value.map((item) => [item.gameId, item]))
      items.value = running.map((session) => ({
        ...session,
        durationMs: known.get(session.gameId)?.durationMs ?? 15 * 60 * 1000
      }))
      if (items.value.length > 0) ensureTicker()
    } catch {
      /* backend unavailable */
    }
  }

  function add(session: SessionInfo, minutes: number) {
    items.value = [...items.value.filter((item) => item.gameId !== session.gameId), {
      ...session,
      durationMs: minutes * 60 * 1000
    }]
    ensureTicker()
  }

  async function stop(gameId: string) {
    items.value = items.value.filter((item) => item.gameId !== gameId)
    try {
      await ipc.stopSession(gameId)
    } catch {
      /* already stopped */
    }
    if (items.value.length === 0 && ticker !== undefined) {
      window.clearInterval(ticker)
      ticker = undefined
    }
  }

  async function stopAll() {
    await Promise.all(items.value.map((session) => stop(session.gameId)))
  }

  function has(gameId: string): boolean {
    return items.value.some((item) => item.gameId === gameId)
  }

  const count = computed(() => items.value.length)

  return { items, count, refresh, add, stop, stopAll, has, remaining, progress, setOnDone }
}
