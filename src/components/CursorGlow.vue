<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref } from 'vue'

const glow = ref<HTMLElement | null>(null)
let frame = 0
let targetX = 0
let targetY = 0
let currentX = 0
let currentY = 0
let running = true

function onMove(event: PointerEvent) {
  targetX = event.clientX
  targetY = event.clientY
}

function loop() {
  if (!running) return
  currentX += (targetX - currentX) * 0.12
  currentY += (targetY - currentY) * 0.12
  if (glow.value) {
    glow.value.style.transform = `translate3d(${currentX - 220}px, ${currentY - 220}px, 0)`
  }
  frame = requestAnimationFrame(loop)
}

onMounted(() => {
  window.addEventListener('pointermove', onMove, { passive: true })
  frame = requestAnimationFrame(loop)
})

onBeforeUnmount(() => {
  running = false
  cancelAnimationFrame(frame)
  window.removeEventListener('pointermove', onMove)
})
</script>

<template>
  <div ref="glow" class="cursor-glow" aria-hidden="true"></div>
</template>

<style scoped>
.cursor-glow {
  position: fixed;
  top: 0;
  left: 0;
  width: 440px;
  height: 440px;
  border-radius: 50%;
  pointer-events: none;
  z-index: 1;
  background: radial-gradient(circle, rgba(124, 92, 255, 0.16), transparent 62%);
  will-change: transform;
}
</style>
