<script setup lang="ts">
import type { Toast } from '../lib/types'

defineProps<{ items: Toast[] }>()
const emit = defineEmits<{ (e: 'dismiss', id: number): void }>()
</script>

<template>
  <div class="toasts" role="status" aria-live="polite">
    <TransitionGroup name="toast">
      <button
        v-for="toast in items"
        :key="toast.id"
        type="button"
        class="toast"
        :class="`toast--${toast.kind}`"
        @click="emit('dismiss', toast.id)"
      >
        <span class="toast__bar"></span>
        {{ toast.message }}
      </button>
    </TransitionGroup>
  </div>
</template>

<style scoped>
.toasts {
  position: fixed;
  bottom: 20px;
  left: 50%;
  transform: translateX(-50%);
  z-index: 50;
  display: flex;
  flex-direction: column;
  gap: 8px;
  align-items: center;
  pointer-events: none;
}

.toast {
  pointer-events: auto;
  display: flex;
  align-items: center;
  gap: 9px;
  max-width: 460px;
  padding: 10px 15px 10px 12px;
  border-radius: 13px;
  font-size: 12.5px;
  text-align: left;
  color: var(--text);
  background: rgba(22, 22, 30, 0.94);
  border: 1px solid var(--border-strong);
  box-shadow: 0 20px 50px -24px rgba(0, 0, 0, 0.9);
  backdrop-filter: blur(14px);
}

.toast__bar {
  width: 3px;
  align-self: stretch;
  border-radius: 999px;
  background: var(--text-dim);
}

.toast--success .toast__bar { background: #4ade80; }
.toast--error .toast__bar { background: #ff6b81; }
.toast--warn .toast__bar { background: #ffd166; }
.toast--info .toast__bar { background: var(--accent-2); }

.toast-enter-active,
.toast-leave-active {
  transition: opacity 0.28s ease, transform 0.28s cubic-bezier(0.22, 1, 0.36, 1);
}

.toast-enter-from,
.toast-leave-to {
  opacity: 0;
  transform: translate3d(0, 14px, 0) scale(0.96);
}
</style>
