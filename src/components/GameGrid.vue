<script setup lang="ts">
import { ref, watch } from 'vue'
import GameCard from './GameCard.vue'
import EmptyState from './EmptyState.vue'
import { useVirtualGrid } from '../composables/useVirtualGrid'
import type { Game } from '../lib/types'

const props = defineProps<{
  games: Game[]
  favorites: Set<string>
  running: Set<string>
  exeFor: (game: Game) => string | null
  loading: boolean
  hasError: boolean
}>()

const emit = defineEmits<{ (e: 'start', game: Game): void; (e: 'favorite', id: string): void }>()

const viewport = ref<HTMLElement | null>(null)

const { rows, columns, totalHeight, onScroll, scrollToTop } = useVirtualGrid(viewport, () => props.games, {
  rowHeight: 148,
  gap: 14,
  minColumnWidth: 248,
  overscan: 2
})

watch(
  () => props.games,
  () => scrollToTop()
)
</script>

<template>
  <div ref="viewport" class="grid" @scroll.passive="onScroll">
    <EmptyState v-if="games.length === 0" :loading="loading" :has-error="hasError" />

    <div v-else class="grid__spacer" :style="{ height: `${totalHeight}px` }">
      <div
        v-for="row in rows"
        :key="row.index"
        class="grid__row"
        :style="{
          transform: `translate3d(0, ${row.y}px, 0)`,
          gridTemplateColumns: `repeat(${columns}, minmax(0, 1fr))`
        }"
      >
        <GameCard
          v-for="(game, index) in row.items"
          :key="game.id"
          :game="game"
          :index="row.index * columns + index"
          :favorite="favorites.has(game.id)"
          :running="running.has(game.id)"
          :exe="exeFor(game)"
          @start="emit('start', game)"
          @favorite="emit('favorite', game.id)"
        />
      </div>
    </div>
  </div>
</template>

<style scoped>
.grid {
  position: relative;
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  overflow-x: hidden;
  padding: 4px 6px 28px 2px;
  scrollbar-gutter: stable;
  contain: strict;
}

.grid__spacer {
  position: relative;
  width: 100%;
}

.grid__row {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  display: grid;
  gap: 14px;
  will-change: transform;
}
</style>
