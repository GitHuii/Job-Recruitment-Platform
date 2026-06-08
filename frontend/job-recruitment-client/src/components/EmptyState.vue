<template>
  <div class="flex flex-col items-center justify-center text-center p-8 border border-dashed border-slate-200 rounded-xl bg-slate-50/50">
    <div class="inline-flex items-center justify-center w-16 h-16 rounded-full bg-slate-100 text-slate-400 mb-4">
      <component :is="icon" class="w-8 h-8" />
    </div>
    <h3 class="text-base font-bold text-slate-800 mb-1">{{ title }}</h3>
    <p class="text-sm text-slate-500 max-w-sm mb-6 leading-relaxed">{{ description }}</p>
    <slot></slot>
  </div>
</template>

<script setup lang="ts">
import { Inbox, Briefcase, Search, FileQuestion } from 'lucide-vue-next'
import { computed } from 'vue'

interface Props {
  title?: string
  description?: string
  iconType?: 'inbox' | 'briefcase' | 'search' | 'file'
}

const props = withDefaults(defineProps<Props>(), {
  title: 'Không có dữ liệu',
  description: 'Danh sách này hiện tại đang trống.',
  iconType: 'inbox'
})

const icon = computed(() => {
  switch (props.iconType) {
    case 'briefcase':
      return Briefcase
    case 'search':
      return Search
    case 'file':
      return FileQuestion
    case 'inbox':
    default:
      return Inbox
  }
})
</script>
