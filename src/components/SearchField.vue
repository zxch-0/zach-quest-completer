<script setup lang="ts">
const model = defineModel<string>({ required: true })

defineProps<{ count: number }>()
const emit = defineEmits<{ (e: 'surprise'): void }>()
</script>

<template>
  <div class="search">
    <svg class="search__icon" viewBox="0 0 20 20" width="16" height="16" aria-hidden="true">
      <circle cx="9" cy="9" r="5.4" stroke="currentColor" stroke-width="1.6" fill="none" />
      <path d="M13.2 13.2L17 17" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" />
    </svg>
    <input
      v-model="model"
      type="search"
      class="search__input"
      placeholder="Search a game, executable or alias…"
      spellcheck="false"
      autocomplete="off"
    />
    <span class="search__count">{{ count }}</span>
    <button type="button" class="search__dice" title="Pick a random game" @click="emit('surprise')">
      <svg viewBox="0 0 20 20" width="16" height="16" aria-hidden="true">
        <rect x="2.5" y="2.5" width="15" height="15" rx="4" stroke="currentColor" stroke-width="1.5" fill="none" />
        <circle cx="7" cy="7" r="1.4" fill="currentColor" />
        <circle cx="13" cy="13" r="1.4" fill="currentColor" />
        <circle cx="13" cy="7" r="1.4" fill="currentColor" />
        <circle cx="7" cy="13" r="1.4" fill="currentColor" />
      </svg>
    </button>
  </div>
</template>

<style scoped>
.search {
  position: relative;
  display: flex;
  align-items: center;
  gap: 10px;
  height: 46px;
  padding: 0 8px 0 14px;
  border-radius: 15px;
  background: var(--surface);
  border: 1px solid var(--border);
  transition: border-color 0.2s ease, box-shadow 0.25s ease, background 0.2s ease;
}

.search:focus-within {
  border-color: rgba(124, 92, 255, 0.55);
  box-shadow: 0 0 0 4px rgba(124, 92, 255, 0.12), 0 12px 40px -18px rgba(124, 92, 255, 0.7);
  background: var(--surface-strong);
}

.search__icon {
  color: var(--text-faint);
  flex: 0 0 auto;
}

.search__input {
  flex: 1;
  min-width: 0;
  border: 0;
  background: transparent;
  color: var(--text);
  font-size: 13.5px;
  outline: none;
}

.search__input::placeholder {
  color: var(--text-faint);
}

.search__input::-webkit-search-cancel-button {
  display: none;
}

.search__count {
  font-size: 11px;
  font-variant-numeric: tabular-nums;
  color: var(--text-faint);
  padding: 3px 8px;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.05);
}

.search__dice {
  display: grid;
  place-items: center;
  width: 32px;
  height: 32px;
  border-radius: 10px;
  color: var(--text-dim);
  transition: transform 0.25s cubic-bezier(0.34, 1.56, 0.64, 1), color 0.2s ease, background 0.2s ease;
}

.search__dice:hover {
  color: var(--accent-2);
  background: rgba(34, 211, 238, 0.1);
  transform: rotate(-12deg) scale(1.08);
}
</style>
