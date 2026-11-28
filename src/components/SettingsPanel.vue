<script setup lang="ts">
import { usePreferences, clampDuration } from '../composables/usePreferences'

defineProps<{ version: string }>()
const emit = defineEmits<{ (e: 'close'): void; (e: 'open-dir'): void; (e: 'clean'): void; (e: 'refresh'): void }>()

const prefs = usePreferences()

function setDuration(event: Event) {
  const target = event.target as HTMLInputElement
  prefs.duration = clampDuration(Number(target.value))
}
</script>

<template>
  <div class="scrim" @click.self="emit('close')">
    <div class="panel" role="dialog" aria-modal="true" aria-label="Settings">
      <header class="panel__head">
        <h2>Settings</h2>
        <button type="button" class="panel__close" aria-label="Close" @click="emit('close')">
          <svg viewBox="0 0 12 12" width="12" height="12"><path d="M3 3l6 6M9 3l-6 6" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" /></svg>
        </button>
      </header>

      <label class="row">
        <span class="row__text">
          <strong>Visual effects</strong>
          <em>Aurora, cursor glow, transitions. Turn off for a minimal render.</em>
        </span>
        <input v-model="prefs.effects" type="checkbox" class="switch" />
      </label>

      <label class="row">
        <span class="row__text">
          <strong>Sounds</strong>
          <em>Short audio feedback on launch and on quest completion.</em>
        </span>
        <input v-model="prefs.sound" type="checkbox" class="switch" />
      </label>

      <label class="row row--column">
        <span class="row__text">
          <strong>Default duration</strong>
          <em>In minutes, between 1 and 180.</em>
        </span>
        <input :value="prefs.duration" type="number" min="1" max="180" class="field" @change="setDuration" />
      </label>

      <label class="row">
        <span class="row__text">
          <strong>Rich Presence (experimental)</strong>
          <em>Publishes an activity through the Discord IPC. Does not help quests.</em>
        </span>
        <input v-model="prefs.rpc" type="checkbox" class="switch" />
      </label>

      <label class="row row--column">
        <span class="row__text">
          <strong>Application ID</strong>
          <em>Discord identifier used for the activity.</em>
        </span>
        <input v-model.trim="prefs.rpcClientId" type="text" class="field" placeholder="356875221078245376" spellcheck="false" />
      </label>

      <div class="panel__actions">
        <button type="button" class="ghost" @click="emit('open-dir')">Runners folder</button>
        <button type="button" class="ghost" @click="emit('refresh')">Refresh catalogue</button>
        <button type="button" class="ghost ghost--danger" @click="emit('clean')">Clean runners</button>
      </div>

      <footer class="panel__foot">Zach Free Orbs v{{ version }} · private build, not affiliated with Discord</footer>
    </div>
  </div>
</template>

<style scoped>
.scrim {
  position: fixed;
  inset: 0;
  z-index: 40;
  display: grid;
  place-items: center;
  padding: 24px;
  background: rgba(5, 5, 10, 0.6);
  backdrop-filter: blur(9px);
  animation: fade 0.25s ease both;
}

.panel {
  width: min(480px, 100%);
  max-height: 84vh;
  overflow-y: auto;
  padding: 20px;
  border-radius: 22px;
  background: var(--surface-solid);
  border: 1px solid var(--border-strong);
  box-shadow: 0 40px 100px -40px rgba(0, 0, 0, 0.95);
  animation: rise 0.35s cubic-bezier(0.22, 1, 0.36, 1) both;
}

.panel__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 14px;
}

.panel__head h2 {
  font-size: 15px;
}

.panel__close {
  display: grid;
  place-items: center;
  width: 28px;
  height: 28px;
  border-radius: 9px;
  color: var(--text-dim);
  background: rgba(255, 255, 255, 0.06);
}

.row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  padding: 11px 0;
  border-top: 1px solid var(--border);
}

.row--column {
  flex-direction: column;
  align-items: stretch;
  gap: 8px;
}

.row__text {
  display: flex;
  flex-direction: column;
  gap: 3px;
}

.row__text strong {
  font-size: 12.5px;
  font-weight: 600;
}

.row__text em {
  font-style: normal;
  font-size: 11px;
  line-height: 1.5;
  color: var(--text-faint);
}

.switch {
  appearance: none;
  flex: 0 0 auto;
  width: 38px;
  height: 21px;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.14);
  position: relative;
  cursor: pointer;
  transition: background 0.22s ease;
}

.switch::after {
  content: '';
  position: absolute;
  top: 3px;
  left: 3px;
  width: 15px;
  height: 15px;
  border-radius: 50%;
  background: #fff;
  transition: transform 0.24s cubic-bezier(0.34, 1.56, 0.64, 1);
}

.switch:checked {
  background: linear-gradient(120deg, var(--accent), var(--accent-2));
}

.switch:checked::after {
  transform: translateX(17px);
}

.field {
  height: 36px;
  padding: 0 12px;
  border-radius: 11px;
  border: 1px solid var(--border);
  background: rgba(255, 255, 255, 0.045);
  color: var(--text);
  font-size: 12.5px;
  font-family: var(--mono);
  outline: none;
}

.field:focus {
  border-color: rgba(124, 92, 255, 0.6);
}

.panel__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 16px;
}

.ghost {
  height: 32px;
  padding: 0 12px;
  border-radius: 10px;
  font-size: 11.5px;
  color: var(--text-dim);
  background: rgba(255, 255, 255, 0.055);
  border: 1px solid var(--border);
  transition: color 0.2s ease, background 0.2s ease, transform 0.2s ease;
}

.ghost:hover {
  color: var(--text);
  background: rgba(255, 255, 255, 0.1);
  transform: translateY(-1px);
}

.ghost--danger:hover {
  color: #ff8296;
  border-color: rgba(255, 107, 129, 0.4);
}

.panel__foot {
  margin-top: 18px;
  font-size: 10.5px;
  color: var(--text-faint);
  text-align: center;
}

@keyframes fade {
  from { opacity: 0; }
  to { opacity: 1; }
}

@keyframes rise {
  from { opacity: 0; transform: translate3d(0, 18px, 0) scale(0.97); }
  to { opacity: 1; transform: none; }
}
</style>
