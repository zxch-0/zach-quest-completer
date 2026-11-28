<script setup lang="ts">
import { getCurrentWindow } from '@tauri-apps/api/window'

const appWindow = getCurrentWindow()

async function minimize() {
  await appWindow.minimize()
}

async function maximize() {
  await appWindow.toggleMaximize()
}

async function close() {
  await appWindow.close()
}
</script>

<template>
  <header class="titlebar" data-tauri-drag-region>
    <div class="brand" data-tauri-drag-region>
      <span class="brand__mark" aria-hidden="true">
        <span></span>
      </span>
      <span class="brand__text">
        <strong>Zach</strong>
        <em>Free Orbs</em>
      </span>
      <span class="brand__tag">private</span>
    </div>

    <div class="titlebar__spacer" data-tauri-drag-region></div>

    <div class="window-controls">
      <button type="button" class="window-controls__btn" aria-label="Minimize" @click="minimize">
        <svg viewBox="0 0 12 12" width="12" height="12"><path d="M2 6h8" stroke="currentColor" stroke-width="1.4" stroke-linecap="round" /></svg>
      </button>
      <button type="button" class="window-controls__btn" aria-label="Maximize" @click="maximize">
        <svg viewBox="0 0 12 12" width="12" height="12"><rect x="2.4" y="2.4" width="7.2" height="7.2" rx="1.4" stroke="currentColor" stroke-width="1.3" fill="none" /></svg>
      </button>
      <button type="button" class="window-controls__btn window-controls__btn--close" aria-label="Close" @click="close">
        <svg viewBox="0 0 12 12" width="12" height="12"><path d="M3 3l6 6M9 3l-6 6" stroke="currentColor" stroke-width="1.4" stroke-linecap="round" /></svg>
      </button>
    </div>
  </header>
</template>

<style scoped>
.titlebar {
  position: relative;
  z-index: 5;
  display: flex;
  align-items: center;
  gap: 14px;
  height: 54px;
  padding: 0 10px 0 18px;
  flex: 0 0 auto;
}

.brand {
  display: flex;
  align-items: center;
  gap: 10px;
}

.brand__mark {
  position: relative;
  display: grid;
  place-items: center;
  width: 30px;
  height: 30px;
  border-radius: 10px;
  background: linear-gradient(140deg, var(--accent), var(--accent-2));
  box-shadow: 0 0 22px rgba(124, 92, 255, 0.55);
}

.brand__mark span {
  width: 11px;
  height: 11px;
  border-radius: 50%;
  border: 2px solid rgba(255, 255, 255, 0.92);
  border-right-color: transparent;
  animation: spin 3.4s linear infinite;
}

.brand__text {
  display: flex;
  gap: 4px;
  font-size: 15px;
  letter-spacing: 0.02em;
}

.brand__text strong {
  font-weight: 700;
}

.brand__text em {
  font-style: normal;
  color: var(--text-dim);
}

.brand__tag {
  padding: 2px 7px;
  border-radius: 999px;
  font-size: 9.5px;
  letter-spacing: 0.08em;
  text-transform: uppercase;
  color: var(--accent-2);
  border: 1px solid rgba(34, 211, 238, 0.35);
  background: rgba(34, 211, 238, 0.08);
}

.titlebar__spacer {
  flex: 1;
  height: 100%;
}

.window-controls {
  display: flex;
  gap: 4px;
}

.window-controls__btn {
  display: grid;
  place-items: center;
  width: 34px;
  height: 30px;
  border-radius: 9px;
  color: var(--text-dim);
  transition: background 0.18s ease, color 0.18s ease, transform 0.18s ease;
}

.window-controls__btn:hover {
  background: rgba(255, 255, 255, 0.07);
  color: var(--text);
}

.window-controls__btn:active {
  transform: scale(0.92);
}

.window-controls__btn--close:hover {
  background: rgba(255, 74, 96, 0.85);
  color: #fff;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>
