import { reactive, watch } from 'vue'

export interface Preferences {
  duration: number
  effects: boolean
  rpc: boolean
  rpcClientId: string
  sound: boolean
  onboarded: boolean
}

const KEY = 'zach-free-orbs:prefs'

function load(): Preferences {
  const base: Preferences = {
    duration: 15,
    effects: true,
    rpc: false,
    rpcClientId: '',
    sound: true,
    onboarded: false
  }
  try {
    const raw = localStorage.getItem(KEY)
    if (!raw) return base
    const parsed = JSON.parse(raw) as Partial<Preferences>
    return {
      duration: clampDuration(parsed.duration ?? base.duration),
      effects: parsed.effects ?? base.effects,
      rpc: parsed.rpc ?? base.rpc,
      rpcClientId: parsed.rpcClientId ?? base.rpcClientId,
      sound: parsed.sound ?? base.sound,
      onboarded: parsed.onboarded ?? base.onboarded
    }
  } catch {
    return base
  }
}

export function clampDuration(value: number): number {
  if (!Number.isFinite(value)) return 15
  return Math.min(180, Math.max(1, Math.round(value)))
}

const state = reactive<Preferences>(load())

watch(
  state,
  (value) => {
    try {
      localStorage.setItem(KEY, JSON.stringify(value))
    } catch {
      /* storage unavailable */
    }
  },
  { deep: true }
)

export function usePreferences() {
  return state
}
