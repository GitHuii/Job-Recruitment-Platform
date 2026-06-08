<template>
  <div class="w-full overflow-x-auto border border-slate-200 rounded-xl bg-white shadow-xs">
    <table class="w-full border-collapse text-left text-sm text-slate-500">
      <!-- Headers -->
      <thead class="bg-slate-50/75 border-b border-slate-200 text-xs font-semibold text-slate-700 uppercase tracking-wider">
        <tr>
          <th
            v-for="header in headers"
            :key="header.key"
            class="px-6 py-4 font-semibold text-slate-700"
            :class="header.class"
          >
            {{ header.label }}
          </th>
        </tr>
      </thead>

      <!-- Body -->
      <tbody class="divide-y divide-slate-100 bg-white">
        <!-- Loading state -->
        <tr v-if="loading">
          <td :colspan="headers.length" class="px-6 py-12 text-center">
            <div class="flex flex-col items-center justify-center gap-3">
              <LoadingSpinner size="md" />
              <span class="text-sm text-slate-400">Đang tải dữ liệu...</span>
            </div>
          </td>
        </tr>

        <!-- Empty state -->
        <tr v-else-if="!items || items.length === 0">
          <td :colspan="headers.length" class="px-6 py-12">
            <EmptyState
              :title="emptyTitle || 'Không tìm thấy kết quả nào'"
              :description="emptyDescription || 'Hãy thử tìm kiếm với từ khóa khác.'"
            />
          </td>
        </tr>

        <!-- Data Rows -->
        <tr
          v-else
          v-for="(item, index) in items"
          :key="item.id || index"
          class="hover:bg-slate-50/50 transition-colors duration-150"
        >
          <td
            v-for="header in headers"
            :key="header.key"
            class="px-6 py-4 text-slate-700 font-medium whitespace-nowrap"
            :class="header.class"
          >
            <!-- Slot for cell customization -->
            <slot :name="header.key" :item="item" :index="index">
              {{ item[header.key] }}
            </slot>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup lang="ts">
import LoadingSpinner from './LoadingSpinner.vue'
import EmptyState from './EmptyState.vue'

interface TableHeader {
  key: string
  label: string
  class?: string
}

interface Props {
  headers: TableHeader[]
  items: any[]
  loading?: boolean
  emptyTitle?: string
  emptyDescription?: string
}

withDefaults(defineProps<Props>(), {
  loading: false,
  emptyTitle: '',
  emptyDescription: ''
})
</script>
