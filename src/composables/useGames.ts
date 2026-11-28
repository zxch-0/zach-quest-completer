import { computed, reactive, ref } from 'vue'
import * as ipc from '../lib/ipc'
import { normalize } from '../lib/format'
import type { Game, Platform, SortMode } from '../lib/types'

const FAV_KEY = 'zach-free-orbs:favorites'
const OS_BY_PLATFORM: Record<Platform, string[]> = {
  win: ['win32'],
  mac: ['darwin'],
  linux: ['linux']
}

function loadFavorites(): string[] {
  try {
    const raw = localStorage.getItem(FAV_KEY)
    const parsed = raw ? (JSON.parse(raw) as unknown) : []
    return Array.isArray(parsed) ? parsed.filter((item): item is string => typeof item === 'string') : []
  } catch {
    return []
  }
}

export function useGames() {
  const all = ref<Game[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)
  const query = ref('')
  const sort = ref<SortMode>('relevance')
  const onlyFavorites = ref(false)
  const platform = ref<Platform>('win')
  const favorites = ref<string[]>(loadFavorites())
  const favoriteSet = computed(() => new Set(favorites.value))

  function persistFavorites() {
    try {
      localStorage.setItem(FAV_KEY, JSON.stringify(favorites.value))
    } catch {
      /* storage unavailable */
    }
  }

  function toggleFavorite(id: string) {
    if (favoriteSet.value.has(id)) {
      favorites.value = favorites.value.filter((item) => item !== id)
    } else {
      favorites.value = [...favorites.value, id]
    }
    persistFavorites()
  }

  function exeFor(game: Game): string | null {
    const accepted = OS_BY_PLATFORM[platform.value]
    const match = game.executables.find((executable) => accepted.includes(executable.os))
    return match ? match.name : null
  }

  function score(game: Game, needle: string): number {
    const name = normalize(game.name)
    if (name === needle) return 100
    if (name.startsWith(needle)) return 80
    if (name.includes(needle)) return 60
    if (game.aliases.some((alias) => normalize(alias).includes(needle))) return 40
    if (game.executables.some((executable) => normalize(executable.name).includes(needle))) return 20
    return 0
  }

  const filtered = computed<Game[]>(() => {
    const needle = normalize(query.value)
    let list = all.value.filter((game) => exeFor(game) !== null)

    if (onlyFavorites.value) {
      list = list.filter((game) => favoriteSet.value.has(game.id))
    }

    if (needle.length > 0) {
      list = list
        .map((game) => ({ game, rank: score(game, needle) }))
        .filter((entry) => entry.rank > 0)
        .sort((a, b) => b.rank - a.rank || a.game.name.localeCompare(b.game.name))
        .map((entry) => entry.game)
    }

    if (sort.value === 'az') {
      list = [...list].sort((a, b) => a.name.localeCompare(b.name))
    } else if (sort.value === 'za') {
      list = [...list].sort((a, b) => b.name.localeCompare(a.name))
    } else if (needle.length === 0) {
      list = [...list].sort((a, b) => {
        const favA = favoriteSet.value.has(a.id) ? 0 : 1
        const favB = favoriteSet.value.has(b.id) ? 0 : 1
        return favA - favB || a.name.localeCompare(b.name)
      })
    }

    return list
  })

  function normalizeGame(raw: Partial<Game> & { id: string; name: string }): Game {
    return {
      id: raw.id,
      name: raw.name,
      aliases: Array.isArray(raw.aliases) ? raw.aliases : [],
      executables: Array.isArray(raw.executables) ? raw.executables : [],
      icon: raw.icon ?? null,
      hook: Boolean(raw.hook)
    }
  }

  function absorb(list: unknown) {
    if (!Array.isArray(list)) return
    all.value = list
      .filter((entry): entry is Game => Boolean(entry && typeof entry === 'object' && 'id' in entry && 'name' in entry))
      .map((entry) => normalizeGame(entry))
  }

  async function loadBundled() {
    try {
      const response = await fetch('/games.json')
      if (!response.ok) return
      absorb(await response.json())
    } catch {
      /* optional fallback */
    }
  }

  async function load() {
    loading.value = true
    error.value = null
    try {
      platform.value = await ipc.platform()
    } catch {
      platform.value = 'win'
    }

    try {
      const cached = await ipc.cachedGames()
      if (cached.length > 0) absorb(cached)
      else await loadBundled()
    } catch {
      await loadBundled()
    }

    try {
      const fresh = await ipc.fetchGames()
      if (fresh.length > 0) absorb(fresh)
    } catch (err) {
      if (all.value.length === 0) error.value = String(err)
    } finally {
      loading.value = false
    }
  }

  function random(): Game | null {
    if (filtered.value.length === 0) return null
    return filtered.value[Math.floor(Math.random() * filtered.value.length)]
  }

  return reactive({
    all,
    loading,
    error,
    query,
    sort,
    onlyFavorites,
    platform,
    favorites,
    favoriteSet,
    filtered,
    exeFor,
    toggleFavorite,
    load,
    random
  })
}
