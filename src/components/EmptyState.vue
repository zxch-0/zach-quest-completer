<script setup lang="ts">
defineProps<{ loading: boolean; hasError: boolean }>()
</script>

<template>
  <div class="empty">
    <div class="empty__orb" aria-hidden="true"></div>
    <template v-if="loading">
      <h3>Loading the catalogue…</h3>
      <p>Discord is returning the list of detectable games. This takes a few seconds.</p>
    </template>
    <template v-else-if="hasError">
      <h3>No game available</h3>
      <p>The catalogue could not be loaded. Check your connection — a local list is used as soon as one exists.</p>
    </template>
    <template v-else>
      <h3>Nothing here</h3>
      <p>Try another game name, clear the favorites filter, or use a shorter search.</p>
    </template>
  </div>
</template>

<style scoped>
.empty {
  display: grid;
  place-items: center;
  gap: 6px;
  padding: 70px 20px;
  text-align: center;
}

.empty__orb {
  width: 76px;
  height: 76px;
  margin-bottom: 12px;
  border-radius: 50%;
  background: conic-gradient(from 0deg, var(--accent), var(--accent-2), var(--accent-3), var(--accent));
  filter: blur(0.5px);
  animation: orbit 6s linear infinite;
  opacity: 0.75;
}

.empty h3 {
  font-size: 15px;
}

.empty p {
  max-width: 340px;
  font-size: 12.5px;
  color: var(--text-dim);
  line-height: 1.6;
}

@keyframes orbit {
  to { transform: rotate(360deg); }
}
</style>
