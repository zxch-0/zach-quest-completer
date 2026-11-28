import { ref } from 'vue'
import type { Toast, ToastKind } from '../lib/types'

const items = ref<Toast[]>([])
let seed = 0

export function useToasts() {
  function dismiss(id: number) {
    items.value = items.value.filter((toast) => toast.id !== id)
  }

  function push(message: string, kind: ToastKind = 'info', ttl = 4200) {
    seed += 1
    const toast: Toast = { id: seed, message, kind }
    items.value = [...items.value.slice(-3), toast]
    window.setTimeout(() => dismiss(toast.id), ttl)
  }

  return { items, push, dismiss }
}
