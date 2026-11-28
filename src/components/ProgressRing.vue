<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(defineProps<{ progress: number; size?: number; stroke?: number }>(), {
  size: 34,
  stroke: 3
})

const radius = computed(() => (props.size - props.stroke) / 2)
const circumference = computed(() => 2 * Math.PI * radius.value)
const offset = computed(() => circumference.value * (1 - Math.min(1, Math.max(0, props.progress))))
</script>

<template>
  <svg :width="size" :height="size" class="ring" :viewBox="`0 0 ${size} ${size}`" aria-hidden="true">
    <circle :cx="size / 2" :cy="size / 2" :r="radius" class="ring__track" :stroke-width="stroke" fill="none" />
    <circle
      :cx="size / 2"
      :cy="size / 2"
      :r="radius"
      class="ring__value"
      :stroke-width="stroke"
      fill="none"
      :stroke-dasharray="circumference"
      :stroke-dashoffset="offset"
      stroke-linecap="round"
    />
  </svg>
</template>

<style scoped>
.ring {
  transform: rotate(-90deg);
}

.ring__track {
  stroke: rgba(255, 255, 255, 0.1);
}

.ring__value {
  stroke: var(--accent-2);
  transition: stroke-dashoffset 0.4s linear;
  filter: drop-shadow(0 0 5px rgba(34, 211, 238, 0.7));
}
</style>
