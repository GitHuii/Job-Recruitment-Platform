<template>
  <span
    :class="[
      'inline-flex items-center font-medium rounded-md tracking-wide',
      variantClasses[variant],
      sizeClasses[size]
    ]"
  >
    <slot></slot>
  </span>
</template>

<script setup lang="ts">
interface Props {
  variant?: 'primary' | 'success' | 'danger' | 'warning' | 'info' | 'neutral'
  size?: 'sm' | 'md'
}

withDefaults(defineProps<Props>(), {
  variant: 'neutral',
  size: 'sm'
})

const variantClasses = {
  primary: 'bg-blue-50 text-blue-700 border border-blue-200/50',
  success: 'bg-emerald-50 text-emerald-700 border border-emerald-200/50',
  danger: 'bg-rose-50 text-rose-700 border border-rose-200/50',
  warning: 'bg-amber-50 text-amber-700 border border-amber-200/50',
  info: 'bg-indigo-50 text-indigo-700 border border-indigo-200/50',
  neutral: 'bg-slate-100 text-slate-700 border border-slate-200/50'
}

const sizeClasses = {
  sm: 'px-2 py-0.5 text-xs font-semibold',
  md: 'px-2.5 py-1 text-xs font-bold'
}
</script>
