<script setup lang="ts">
import ProgressRing from './ProgressRing.vue'
import { formatClock } from '../lib/format'
import type { ActiveSession } from '../composables/useSessions'

defineProps<{
  sessions: ActiveSession[]
  remaining: (session: ActiveSession) => number
  progress: (session: ActiveSession) => number
  duration: number
}>()

const emit = defineEmits<{ (e: 'stop', id: string): void; (e: 'stop-all'): void; (e: 'duration', value: number): void }>()

function onDuration(event: Event) {
  const target = event.target as HTMLInputElement
  emit('duration', Number(target.value))
}
</script>

<template>
  <aside class="dock">
    <section class="dock__block">
      <header class="dock__head">
        <h2>Sessions</h2>
        <button v-if="sessions.length > 0" type="button" class="dock__link" @click="emit('stop-all')">stop all</button>
      </header>

      <div v-if="sessions.length === 0" class="dock__idle">
        <span class="dock__idle-dot"></span>
        No active session. Pick a game and launch it.
      </div>

      <ul v-else class="dock__list">
        <li v-for="session in sessions" :key="session.gameId" class="session">
          <ProgressRing :progress="progress(session)" />
          <div class="session__body">
            <p class="session__name">{{ session.gameName }}</p>
            <p class="session__time">{{ formatClock(remaining(session)) }} · pid {{ session.pid }}</p>
          </div>
          <button type="button" class="session__stop" aria-label="Stop" @click="emit('stop', session.gameId)">
            <svg viewBox="0 0 12 12" width="10" height="10"><rect x="2.4" y="2.4" width="7.2" height="7.2" rx="1.4" fill="currentColor" /></svg>
          </button>
        </li>
      </ul>
    </section>

    <section class="dock__block">
      <header class="dock__head">
        <h2>Quest duration</h2>
        <span class="dock__value">{{ duration }} min</span>
      </header>
      <input
        class="dock__range"
        type="range"
        min="1"
        max="60"
        step="1"
        :value="duration"
        @input="onDuration"
      />
      <p class="dock__hint">Discord validates a game quest after 15 minutes. The runner stops on its own at the end.</p>
    </section>

    <section class="dock__block dock__block--tips">
      <h2>Good to know</h2>
      <ul class="dock__tips">
        <li>Discord must be running, not in Invisible mode.</li>
        <li>One game at a time is enough for a quest.</li>
        <li>Stand-in files live in the app data folder.</li>
      </ul>
    </section>
  </aside>
</template>

<style scoped>
.dock {
  width: 316px;
  flex: 0 0 auto;
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 4px 0 0;
  overflow-y: auto;
}

.dock__block {
  padding: 14px;
  border-radius: 18px;
  background: var(--surface);
  border: 1px solid var(--border);
}

.dock__block--tips {
  background: transparent;
  border-style: dashed;
}

.dock__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
  margin-bottom: 10px;
}

.dock__head h2 {
  font-size: 11px;
  text-transform: uppercase;
  letter-spacing: 0.11em;
  color: var(--text-dim);
  font-weight: 600;
}

.dock__link {
  font-size: 11px;
  color: var(--accent-2);
}

.dock__value {
  font-size: 11px;
  font-variant-numeric: tabular-nums;
  color: var(--text);
  padding: 2px 8px;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.07);
}

.dock__idle {
  display: flex;
  gap: 8px;
  align-items: flex-start;
  font-size: 12px;
  line-height: 1.55;
  color: var(--text-faint);
}

.dock__idle-dot {
  margin-top: 5px;
  width: 7px;
  height: 7px;
  border-radius: 50%;
  background: var(--text-faint);
  flex: 0 0 auto;
}

.dock__list {
  display: flex;
  flex-direction: column;
  gap: 8px;
  list-style: none;
}

.session {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 8px;
  border-radius: 13px;
  background: rgba(255, 255, 255, 0.045);
  border: 1px solid rgba(34, 211, 238, 0.16);
  animation: slide-in 0.35s cubic-bezier(0.22, 1, 0.36, 1) both;
}

.session__body {
  flex: 1;
  min-width: 0;
}

.session__name {
  font-size: 12.5px;
  font-weight: 600;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.session__time {
  font-size: 10.5px;
  font-family: var(--mono);
  color: var(--text-faint);
  font-variant-numeric: tabular-nums;
}

.session__stop {
  display: grid;
  place-items: center;
  width: 24px;
  height: 24px;
  border-radius: 7px;
  color: var(--text-dim);
  background: rgba(255, 255, 255, 0.06);
  transition: color 0.18s ease, background 0.18s ease, transform 0.18s ease;
}

.session__stop:hover {
  color: #ff6b81;
  background: rgba(255, 107, 129, 0.16);
  transform: scale(1.08);
}

.dock__range {
  width: 100%;
  appearance: none;
  height: 5px;
  border-radius: 999px;
  background: linear-gradient(90deg, var(--accent), var(--accent-2));
  outline: none;
}

.dock__range::-webkit-slider-thumb {
  appearance: none;
  width: 15px;
  height: 15px;
  border-radius: 50%;
  background: #fff;
  box-shadow: 0 0 0 4px rgba(124, 92, 255, 0.22);
  cursor: pointer;
  transition: transform 0.18s ease;
}

.dock__range::-webkit-slider-thumb:hover {
  transform: scale(1.15);
}

.dock__hint {
  margin-top: 9px;
  font-size: 11px;
  line-height: 1.55;
  color: var(--text-faint);
}

.dock__tips {
  display: flex;
  flex-direction: column;
  gap: 6px;
  padding-left: 14px;
  font-size: 11.5px;
  line-height: 1.55;
  color: var(--text-faint);
}

@keyframes slide-in {
  from { opacity: 0; transform: translate3d(10px, 0, 0); }
  to { opacity: 1; transform: none; }
}
</style>
