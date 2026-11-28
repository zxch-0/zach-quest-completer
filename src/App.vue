<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import AuroraBackdrop from './components/AuroraBackdrop.vue'
import CursorGlow from './components/CursorGlow.vue'
import TitleBar from './components/TitleBar.vue'
import SearchField from './components/SearchField.vue'
import GameGrid from './components/GameGrid.vue'
import QuestDock from './components/QuestDock.vue'
import SettingsPanel from './components/SettingsPanel.vue'
import ToastStack from './components/ToastStack.vue'
import SplashIntro from './components/SplashIntro.vue'
import { useGames } from './composables/useGames'
import { useSessions } from './composables/useSessions'
import { useToasts } from './composables/useToasts'
import { usePreferences, clampDuration } from './composables/usePreferences'
import { playChime } from './composables/useSound'
import * as ipc from './lib/ipc'
import { formatCount } from './lib/format'
import type { Game, SortMode } from './lib/types'

const prefs = usePreferences()
const games = useGames()
const sessions = useSessions()
const toasts = useToasts()

const showSplash = ref(!prefs.onboarded)
const showSettings = ref(false)
const version = ref('1.0.0')
const discordOn = ref(false)
const busy = ref(false)
const dockOpen = ref(true)

let discordTimer: number | undefined

const runningIds = computed(() => new Set(sessions.items.map((session) => session.gameId)))

const statusLabel = computed(() => {
  if (sessions.items.length > 0) {
    return `${sessions.items.length} active session${sessions.items.length > 1 ? 's' : ''}`
  }
  return 'no active session'
})

function finishSplash() {
  showSplash.value = false
  prefs.onboarded = true
}

function notify(message: string, kind: 'success' | 'error' | 'info' | 'warn' = 'info') {
  toasts.push(message, kind)
}

async function checkDiscord() {
  try {
    discordOn.value = await ipc.discordRunning()
  } catch {
    discordOn.value = false
  }
}

async function start(game: Game) {
  if (busy.value) return
  const exe = games.exeFor(game)
  if (!exe) {
    notify(`No executable found for ${game.name} on this platform.`, 'warn')
    return
  }
  if (sessions.has(game.id)) {
    notify(`${game.name} is already running.`, 'info')
    return
  }

  busy.value = true
  try {
    const minutes = clampDuration(prefs.duration)
    const session = await ipc.startSession(game.id, game.name, exe, minutes)
    sessions.add(session, minutes)
    if (prefs.sound) playChime('start')
    notify(`${game.name} launched — ${minutes} min.`, 'success')
    if (prefs.rpc && prefs.rpcClientId) {
      void ipc.rpcSet(prefs.rpcClientId, game.name).catch(() => undefined)
    }
  } catch (err) {
    notify(String(err), 'error')
  } finally {
    busy.value = false
  }
}

async function stop(gameId: string) {
  const session = sessions.items.find((item) => item.gameId === gameId)
  await sessions.stop(gameId)
  if (prefs.sound) playChime('stop')
  notify(`${session?.gameName ?? 'Session'} stopped.`, 'info')
}

async function stopAll() {
  await sessions.stopAll()
  notify('All sessions stopped.', 'info')
}

function surprise() {
  const pick = games.random()
  if (!pick) {
    notify('Nothing to pick from.', 'warn')
    return
  }
  games.query = pick.name
  notify(`Random pick: ${pick.name}`, 'info')
}

async function openDir() {
  try {
    await ipc.openGamesDir()
  } catch (err) {
    notify(String(err), 'error')
  }
}

async function cleanRunners() {
  await sessions.stopAll()
  try {
    await ipc.clearGames()
    notify('Runners removed.', 'success')
  } catch (err) {
    notify(String(err), 'error')
  }
}

async function refreshCatalogue() {
  notify('Refreshing the catalogue…', 'info')
  await games.load()
}

function setDuration(value: number) {
  prefs.duration = clampDuration(value)
}

function setSort(event: Event) {
  games.sort = (event.target as HTMLSelectElement).value as SortMode
}

sessions.setOnDone((session) => {
  if (prefs.sound) playChime('done')
  notify(`Quest completed for ${session.gameName}.`, 'success')
  if (prefs.rpc) void ipc.rpcClear().catch(() => undefined)
})

watch(
  () => prefs.duration,
  (value) => {
    prefs.duration = clampDuration(value)
  }
)

onMounted(async () => {
  window.setTimeout(finishSplash, 1700)
  void games.load()
  await sessions.refresh()
  void checkDiscord()
  discordTimer = window.setInterval(checkDiscord, 6000)
  try {
    version.value = await ipc.appVersion()
  } catch {
    /* version is optional */
  }
})

onBeforeUnmount(() => {
  if (discordTimer !== undefined) window.clearInterval(discordTimer)
})
</script>

<template>
  <div class="app" :class="{ 'effects-off': !prefs.effects }">
    <AuroraBackdrop v-if="prefs.effects" />
    <CursorGlow v-if="prefs.effects" />
    <SplashIntro v-if="showSplash" @done="finishSplash" />

    <div class="shell">
      <nav class="rail">
        <button type="button" class="rail__btn rail__btn--active" title="Catalogue">
          <svg viewBox="0 0 20 20" width="18" height="18"><rect x="2.6" y="2.6" width="6" height="6" rx="1.8" stroke="currentColor" stroke-width="1.5" fill="none" /><rect x="11.4" y="2.6" width="6" height="6" rx="1.8" stroke="currentColor" stroke-width="1.5" fill="none" /><rect x="2.6" y="11.4" width="6" height="6" rx="1.8" stroke="currentColor" stroke-width="1.5" fill="none" /><rect x="11.4" y="11.4" width="6" height="6" rx="1.8" stroke="currentColor" stroke-width="1.5" fill="none" /></svg>
        </button>
        <button type="button" class="rail__btn" title="Sessions" @click="dockOpen = !dockOpen">
          <svg viewBox="0 0 20 20" width="18" height="18"><circle cx="10" cy="10" r="7" stroke="currentColor" stroke-width="1.5" fill="none" /><path d="M10 6.2v4.2l2.8 1.7" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" fill="none" /></svg>
          <span v-if="sessions.count > 0" class="rail__count">{{ sessions.count }}</span>
        </button>
        <div class="rail__spacer"></div>
        <button type="button" class="rail__btn" title="Settings" @click="showSettings = true">
          <svg viewBox="0 0 20 20" width="18" height="18"><circle cx="10" cy="10" r="2.6" stroke="currentColor" stroke-width="1.5" fill="none" /><path d="M10 2.4v2M10 15.6v2M2.4 10h2M15.6 10h2M4.6 4.6l1.4 1.4M14 14l1.4 1.4M15.4 4.6L14 6M6 14l-1.4 1.4" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" /></svg>
        </button>
      </nav>

      <div class="shell__main">
        <TitleBar />

        <div class="app__body">
          <div class="hero">
            <h1 class="hero__title">
              Finish your quests.
              <span>Without installing a single game. Pick one, launch it, let it run {{ prefs.duration }} minutes.</span>
            </h1>
            <div class="hero__status" :class="{ 'hero__status--on': discordOn }">
              <i></i>
              {{ discordOn ? 'Discord detected' : 'Discord not found' }}
            </div>
          </div>

          <div class="toolbar">
            <SearchField v-model="games.query" :count="games.filtered.length" @surprise="surprise" />
            <button type="button" class="chip" :class="{ 'chip--on': games.onlyFavorites }" @click="games.onlyFavorites = !games.onlyFavorites">
              Favorites
            </button>
            <select class="select" :value="games.sort" @change="setSort">
              <option value="relevance">Relevance</option>
              <option value="az">A → Z</option>
              <option value="za">Z → A</option>
            </select>
          </div>

          <div class="app__main">
            <div class="app__stage">
              <GameGrid
                :games="games.filtered"
                :favorites="games.favoriteSet"
                :running="runningIds"
                :exe-for="games.exeFor"
                :loading="games.loading"
                :has-error="Boolean(games.error)"
                @start="start"
                @favorite="games.toggleFavorite"
              />
            </div>

            <QuestDock
              v-if="dockOpen"
              :sessions="sessions.items"
              :remaining="sessions.remaining"
              :progress="sessions.progress"
              :duration="prefs.duration"
              @stop="stop"
              @stop-all="stopAll"
              @duration="setDuration"
            />
          </div>

          <footer class="hero__status" style="margin-top: 10px; align-self: flex-start">
            {{ formatCount(games.all.length) }} detectable games · {{ statusLabel }}
          </footer>
        </div>
      </div>
    </div>

    <SettingsPanel
      v-if="showSettings"
      :version="version"
      @close="showSettings = false"
      @open-dir="openDir"
      @clean="cleanRunners"
      @refresh="refreshCatalogue"
    />

    <ToastStack :items="toasts.items" @dismiss="toasts.dismiss" />
  </div>
</template>
