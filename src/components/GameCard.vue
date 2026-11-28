<script setup lang="ts">
import { computed } from 'vue'
import type { Game } from '../lib/types'
import { hueFor, initials } from '../lib/format'

const props = defineProps<{
  game: Game
  favorite: boolean
  running: boolean
  exe: string | null
  index: number
}>()

const emit = defineEmits<{ (e: 'start'): void; (e: 'favorite'): void }>()

const iconUrl = computed(() =>
  props.game.icon
    ? `https://cdn.discordapp.com/app-icons/${props.game.id}/${props.game.icon}.png?size=128`
    : ''
)

const style = computed(() => ({
  '--hue': String(hueFor(props.game.name)),
  '--delay': `${(props.index % 18) * 22}ms`
}))
</script>

<template>
  <article class="card" :style="style" :class="{ 'card--running': running }">
    <div class="card__glow" aria-hidden="true"></div>

    <button
      type="button"
      class="card__fav"
      :class="{ 'card__fav--on': favorite }"
      :aria-pressed="favorite"
      :title="favorite ? 'Remove from favorites' : 'Add to favorites'"
      @click="emit('favorite')"
    >
      <svg viewBox="0 0 20 20" width="13" height="13" aria-hidden="true">
        <path
          d="M10 2.6l2.3 4.7 5.2.76-3.75 3.66.88 5.18L10 14.45l-4.63 2.44.88-5.18L2.5 8.06l5.2-.76z"
          :fill="favorite ? 'currentColor' : 'none'"
          stroke="currentColor"
          stroke-width="1.4"
          stroke-linejoin="round"
        />
      </svg>
    </button>

    <div class="card__top">
      <div class="card__icon">
        <img v-if="iconUrl" :src="iconUrl" alt="" loading="lazy" decoding="async" @error="($event.target as HTMLImageElement).remove()" />
        <span v-else class="card__initials">{{ initials(game.name) }}</span>
      </div>
      <div class="card__meta">
        <h3 class="card__name">{{ game.name }}</h3>
        <p class="card__exe">{{ exe ?? 'unavailable' }}</p>
      </div>
    </div>

    <div class="card__bottom">
      <span v-if="running" class="card__badge">
        <i class="dot"></i> running
      </span>
      <span v-else class="card__badge card__badge--idle">ready</span>

      <button type="button" class="card__play" :disabled="!exe" @click="emit('start')">
        <svg viewBox="0 0 16 16" width="12" height="12" aria-hidden="true">
          <path d="M4.5 3.2l8 4.8-8 4.8z" fill="currentColor" />
        </svg>
        Launch
      </button>
    </div>
  </article>
</template>

<style scoped>
.card {
  position: relative;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  height: 148px;
  padding: 14px;
  border-radius: 18px;
  background: linear-gradient(160deg, rgba(255, 255, 255, 0.055), rgba(255, 255, 255, 0.018));
  border: 1px solid var(--border);
  overflow: hidden;
  animation: card-in 0.5s cubic-bezier(0.22, 1, 0.36, 1) both;
  animation-delay: var(--delay);
  transition: transform 0.28s cubic-bezier(0.22, 1, 0.36, 1), border-color 0.28s ease, background 0.28s ease;
}

.card:hover {
  transform: translate3d(0, -4px, 0);
  border-color: hsla(var(--hue), 80%, 66%, 0.45);
  background: linear-gradient(160deg, rgba(255, 255, 255, 0.085), rgba(255, 255, 255, 0.025));
}

.card__glow {
  position: absolute;
  inset: -40% -20% auto -20%;
  height: 120px;
  background: radial-gradient(circle at 50% 0%, hsla(var(--hue), 90%, 62%, 0.32), transparent 70%);
  opacity: 0;
  transition: opacity 0.3s ease;
  pointer-events: none;
}

.card:hover .card__glow {
  opacity: 1;
}

.card--running {
  border-color: rgba(34, 211, 238, 0.5);
  box-shadow: 0 0 0 1px rgba(34, 211, 238, 0.18), 0 18px 46px -26px rgba(34, 211, 238, 0.8);
}

.card__fav {
  position: absolute;
  top: 10px;
  right: 10px;
  display: grid;
  place-items: center;
  width: 26px;
  height: 26px;
  border-radius: 8px;
  color: var(--text-faint);
  transition: color 0.2s ease, transform 0.25s cubic-bezier(0.34, 1.56, 0.64, 1), background 0.2s ease;
}

.card__fav:hover {
  color: #ffd166;
  background: rgba(255, 209, 102, 0.12);
  transform: scale(1.12);
}

.card__fav--on {
  color: #ffd166;
}

.card__top {
  display: flex;
  gap: 11px;
  align-items: center;
  min-width: 0;
  padding-right: 22px;
}

.card__icon {
  flex: 0 0 auto;
  display: grid;
  place-items: center;
  width: 42px;
  height: 42px;
  border-radius: 13px;
  overflow: hidden;
  background: linear-gradient(150deg, hsla(var(--hue), 70%, 55%, 0.35), hsla(var(--hue), 70%, 32%, 0.18));
  border: 1px solid rgba(255, 255, 255, 0.1);
}

.card__icon img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.card__initials {
  font-size: 13px;
  font-weight: 700;
  letter-spacing: 0.04em;
  color: rgba(255, 255, 255, 0.88);
}

.card__meta {
  min-width: 0;
}

.card__name {
  font-size: 13.5px;
  font-weight: 600;
  line-height: 1.25;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.card__exe {
  margin-top: 4px;
  font-size: 10.5px;
  font-family: var(--mono);
  color: var(--text-faint);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.card__bottom {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}

.card__badge {
  display: inline-flex;
  align-items: center;
  gap: 5px;
  font-size: 10px;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: var(--accent-2);
}

.card__badge--idle {
  color: var(--text-faint);
}

.dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background: currentColor;
  box-shadow: 0 0 10px currentColor;
  animation: pulse 1.4s ease-in-out infinite;
}

.card__play {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  height: 28px;
  padding: 0 11px;
  border-radius: 9px;
  font-size: 11.5px;
  font-weight: 600;
  color: #0b0b12;
  background: linear-gradient(135deg, #ffffff, #cfc9ff);
  transition: transform 0.22s cubic-bezier(0.34, 1.56, 0.64, 1), box-shadow 0.22s ease, opacity 0.2s ease;
}

.card__play:hover:not(:disabled) {
  transform: translateY(-1px) scale(1.04);
  box-shadow: 0 10px 24px -12px rgba(255, 255, 255, 0.9);
}

.card__play:disabled {
  opacity: 0.35;
  cursor: not-allowed;
}

@keyframes card-in {
  from {
    opacity: 0;
    transform: translate3d(0, 14px, 0) scale(0.985);
  }
  to {
    opacity: 1;
    transform: none;
  }
}

@keyframes pulse {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.35; }
}
</style>
