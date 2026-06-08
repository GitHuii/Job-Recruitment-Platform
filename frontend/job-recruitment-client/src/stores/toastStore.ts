import { defineStore } from 'pinia'
import { ref } from 'vue'

export interface Toast {
  id: string
  message: string
  type: 'success' | 'error' | 'info' | 'warning'
  duration?: number
}

export const useToastStore = defineStore('toast', () => {
  const toasts = ref<Toast[]>([])

  function success(message: string, duration = 3000) {
    addToast(message, 'success', duration)
  }

  function error(message: string, duration = 4000) {
    addToast(message, 'error', duration)
  }

  function info(message: string, duration = 3000) {
    addToast(message, 'info', duration)
  }

  function warning(message: string, duration = 3000) {
    addToast(message, 'warning', duration)
  }

  function addToast(message: string, type: Toast['type'], duration = 3000) {
    const id = Math.random().toString(36).substring(2, 9)
    toasts.value.push({ id, message, type, duration })

    if (duration > 0) {
      setTimeout(() => {
        removeToast(id)
      }, duration)
    }
  }

  function removeToast(id: string) {
    toasts.value = toasts.value.filter(t => t.id !== id)
  }

  return {
    toasts,
    success,
    error,
    info,
    warning,
    addToast,
    removeToast
  }
})
