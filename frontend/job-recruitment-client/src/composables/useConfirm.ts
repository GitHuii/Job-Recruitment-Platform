// src/composables/useConfirm.ts
import { ref } from 'vue'

interface ConfirmOptions {
  title?: string
  message: string
  confirmText?: string
  cancelText?: string
}

const visible = ref(false)
const options = ref<ConfirmOptions>({ message: '' })
let resolveFn: ((val: boolean) => void) | null = null

export function useConfirm() {
  function confirm(opts: ConfirmOptions): Promise<boolean> {
    options.value = opts
    visible.value = true
    return new Promise((resolve) => {
      resolveFn = resolve
    })
  }

  function accept() {
    visible.value = false
    resolveFn?.(true)
  }

  function cancel() {
    visible.value = false
    resolveFn?.(false)
  }

  return { visible, options, confirm, accept, cancel }
}
