import { computed, onBeforeUnmount, onMounted, ref, type Ref } from 'vue'

export interface VirtualRow<T> {
  index: number
  y: number
  items: T[]
}

export interface VirtualGridOptions {
  rowHeight: number
  gap: number
  minColumnWidth: number
  overscan: number
}

export function useVirtualGrid<T>(
  viewport: Ref<HTMLElement | null>,
  items: () => T[],
  options: VirtualGridOptions
) {
  const width = ref(0)
  const height = ref(0)
  const scrollTop = ref(0)
  const rowStride = computed(() => options.rowHeight + options.gap)

  const columns = computed(() => {
    if (width.value <= 0) return 1
    return Math.max(1, Math.floor((width.value + options.gap) / (options.minColumnWidth + options.gap)))
  })

  const total = computed(() => items().length)
  const rowCount = computed(() => Math.ceil(total.value / columns.value))
  const totalHeight = computed(() => (rowCount.value === 0 ? 0 : rowCount.value * rowStride.value - options.gap))

  const startRow = computed(() => Math.max(0, Math.floor(scrollTop.value / rowStride.value) - options.overscan))
  const endRow = computed(() =>
    Math.min(rowCount.value, Math.ceil((scrollTop.value + height.value) / rowStride.value) + options.overscan)
  )

  const rows = computed<VirtualRow<T>[]>(() => {
    const source = items()
    const result: VirtualRow<T>[] = []
    for (let index = startRow.value; index < endRow.value; index += 1) {
      const offset = index * columns.value
      const slice = source.slice(offset, offset + columns.value)
      if (slice.length === 0) continue
      result.push({ index, y: index * rowStride.value, items: slice })
    }
    return result
  })

  function onScroll() {
    if (!viewport.value) return
    scrollTop.value = viewport.value.scrollTop
  }

  function scrollToTop() {
    if (viewport.value) viewport.value.scrollTop = 0
    scrollTop.value = 0
  }

  let observer: ResizeObserver | null = null

  onMounted(() => {
    const element = viewport.value
    if (!element) return
    height.value = element.clientHeight
    width.value = element.clientWidth
    observer = new ResizeObserver(() => {
      if (!viewport.value) return
      height.value = viewport.value.clientHeight
      width.value = viewport.value.clientWidth
    })
    observer.observe(element)
  })

  onBeforeUnmount(() => {
    observer?.disconnect()
    observer = null
  })

  return { rows, columns, totalHeight, onScroll, scrollToTop }
}
