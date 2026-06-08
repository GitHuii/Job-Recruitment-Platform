<template>
  <Teleport to="body">
    <div class="fixed top-4 right-4 z-[9999] flex flex-col gap-3 w-full max-w-sm pointer-events-none">
      <TransitionGroup name="list">
        <div
          v-for="toast in toastStore.toasts"
          :key="toast.id"
          :class="[
            'pointer-events-auto flex items-start gap-3 p-4 rounded-xl shadow-xl border bg-white transition-all duration-300',
            typeClasses[toast.type]
          ]"
        >
          <!-- Icon -->
          <component :is="typeIcons[toast.type]" class="w-5 h-5 flex-shrink-0 mt-0.5" />

          <!-- Content -->
          <div class="flex-grow">
            <p class="text-sm font-semibold text-slate-800">{{ toast.message }}</p>
          </div>

          <!-- Close Button -->
          <button
            @click="toastStore.removeToast(toast.id)"
            class="text-slate-400 hover:text-slate-600 rounded-lg p-0.5 hover:bg-slate-100 transition-colors cursor-pointer"
          >
            <X class="w-4 h-4" />
          </button>
        </div>
      </TransitionGroup>
    </div>
  </Teleport>
</template>

<script setup lang="ts">
import { useToastStore } from '@/stores/toastStore'
import { CheckCircle2, AlertCircle, Info, AlertTriangle, X } from 'lucide-vue-next'

const toastStore = useToastStore()

const typeClasses = {
  success: 'border-emerald-100 bg-emerald-50/90 text-emerald-800',
  error: 'border-rose-100 bg-rose-50/90 text-rose-800',
  info: 'border-blue-100 bg-blue-50/90 text-blue-800',
  warning: 'border-amber-100 bg-amber-50/90 text-amber-800'
}

const typeIcons = {
  success: CheckCircle2,
  error: AlertCircle,
  info: Info,
  warning: AlertTriangle
}
</script>

<style scoped>
.list-enter-active,
.list-leave-active {
  transition: all 0.3s cubic-bezier(0.16, 1, 0.3, 1);
}

.list-enter-from {
  opacity: 0;
  transform: translateX(30px) scale(0.9);
}

.list-leave-to {
  opacity: 0;
  transform: translateX(30px) scale(0.9);
}

.list-leave-active {
  position: absolute;
  width: 100%;
}
</style>
