<template>
  <div
    :class="[
      'bg-white rounded-xl border transition-all duration-300 overflow-hidden',
      hoverable ? 'hover:-translate-y-1 hover:shadow-md hover:border-slate-300' : '',
      variantShadow[variant],
      borderClass
    ]"
  >
    <!-- Header -->
    <div
      v-if="$slots.header || title"
      class="px-6 py-4 border-b border-slate-100 flex items-center justify-between"
    >
      <slot name="header">
        <h3 class="font-bold text-slate-800 text-lg">{{ title }}</h3>
      </slot>
    </div>

    <!-- Body -->
    <div :class="[noPadding ? '' : 'p-6']">
      <slot></slot>
    </div>

    <!-- Footer -->
    <div
      v-if="$slots.footer"
      class="px-6 py-4 border-t border-slate-100 bg-slate-50/50 flex items-center justify-end gap-3"
    >
      <slot name="footer"></slot>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

interface Props {
  title?: string
  hoverable?: boolean
  noPadding?: boolean
  variant?: 'flat' | 'shadow' | 'bordered'
}

const props = withDefaults(defineProps<Props>(), {
  hoverable: false,
  noPadding: false,
  variant: 'shadow'
})

const borderClass = computed(() => {
  return props.variant === 'flat' ? 'border-transparent' : 'border-slate-200'
})

const variantShadow = {
  flat: 'shadow-none',
  shadow: 'shadow-sm hover:shadow-md',
  bordered: 'shadow-none'
}
</script>
