<template>
  <div class="max-w-6xl mx-auto space-y-6 font-sans">
    <!-- Header -->
    <div class="border-b border-slate-200 pb-6">
      <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
        <History class="w-6 h-6 text-blue-600" />
        <span>Nhật ký hoạt động (Audit Log)</span>
      </h1>
      <p class="text-sm text-slate-500 mt-1">Nhật ký hoạt động kiểm toán hệ thống — Chỉ đọc</p>
    </div>

    <!-- Filters Bar -->
    <div class="bg-white border border-slate-200 rounded-xl p-4 shadow-sm flex flex-wrap items-center gap-3">
      <div class="relative flex-grow max-w-sm">
        <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none text-slate-400">
          <Search class="w-4 h-4" />
        </div>
        <input
          v-model="actionFilter"
          @input="debouncedLoad"
          type="text"
          placeholder="Lọc theo hành động..."
          class="w-full pl-9 pr-4 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <div class="flex items-center gap-2">
        <span class="text-xs font-bold text-slate-400 uppercase tracking-wider">Từ ngày</span>
        <input
          v-model="fromDate"
          type="date"
          @change="load"
          class="px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <div class="flex items-center gap-2">
        <span class="text-xs font-bold text-slate-400 uppercase tracking-wider">Đến ngày</span>
        <input
          v-model="toDate"
          type="date"
          @change="load"
          class="px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <BaseButton variant="outline" size="sm" @click="clearFilters" class="cursor-pointer ml-auto">
        <template #icon-left>
          <X class="w-4 h-4 mr-1.5" />
        </template>
        Xóa bộ lọc
      </BaseButton>
    </div>

    <!-- Table -->
    <div class="bg-white border border-slate-200 rounded-xl shadow-sm overflow-hidden">
      <div v-if="loading" class="flex flex-col items-center justify-center py-20 gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải nhật ký...</p>
      </div>

      <div v-else-if="!logs.length" class="py-12">
        <EmptyState
          title="Không tìm thấy nhật ký"
          description="Hệ thống không ghi nhận hoạt động nào tương thích với bộ lọc."
          iconType="inbox"
        />
      </div>

      <div v-else class="overflow-x-auto">
        <table class="w-full border-collapse text-left text-sm text-slate-500">
          <thead class="bg-slate-50 border-b border-slate-200 text-xs font-bold text-slate-700 uppercase tracking-wider">
            <tr>
              <th class="px-6 py-4">Người dùng</th>
              <th class="px-6 py-4">Hành động</th>
              <th class="px-6 py-4">Chi tiết mô tả</th>
              <th class="px-6 py-4">Địa chỉ IP</th>
              <th class="px-6 py-4">Thời gian</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100">
            <tr v-for="log in logs" :key="log.id" class="hover:bg-slate-50/50 transition-colors">
              <td class="px-6 py-4 font-semibold text-slate-800 whitespace-nowrap">
                {{ log.userEmail }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span class="inline-flex items-center px-2 py-0.5 rounded text-xs font-bold tracking-wide font-mono" :class="getBadgeClass(log.action)">
                  {{ log.action }}
                </span>
              </td>
              <td class="px-6 py-4 text-slate-600 max-w-xs truncate" :title="log.description">
                {{ log.description || '—' }}
              </td>
              <td class="px-6 py-4 text-xs font-mono text-slate-500 whitespace-nowrap">
                {{ log.ipAddress || '—' }}
              </td>
              <td class="px-6 py-4 text-xs text-slate-400 whitespace-nowrap">
                {{ formatDateTime(log.createdAt) }}
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Pagination -->
    <Pagination
      v-if="totalPages > 1"
      v-model:currentPage="page"
      :totalPages="totalPages"
      @change="changePage"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { adminApi } from '@/modules/admin/api/adminApi'
import BaseButton from '@/components/BaseButton.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { History, Search, X } from 'lucide-vue-next'

const logs = ref<any[]>([])
const loading = ref(true)
const page = ref(1)
const totalPages = ref(1)
const totalItems = ref(0)
const actionFilter = ref('')
const fromDate = ref('')
const toDate = ref('')

let dt: ReturnType<typeof setTimeout>
function debouncedLoad() { clearTimeout(dt); dt = setTimeout(() => { page.value = 1; load() }, 400) }

async function load() {
  loading.value = true
  try {
    const res = await adminApi.getAuditLogs({
      page: page.value, pageSize: 20,
      action: actionFilter.value || undefined,
      fromDate: fromDate.value || undefined,
      toDate: toDate.value || undefined,
    })
    const data = res.data?.data ?? res.data
    logs.value = data.items ?? []
    totalPages.value = data.totalPages ?? 1
    totalItems.value = data.totalItems ?? 0
  } catch (e) { console.error(e) }
  finally { loading.value = false }
}

function changePage(p: number) { page.value = p; load() }

function clearFilters() {
  actionFilter.value = ''; fromDate.value = ''; toDate.value = ''
  page.value = 1; load()
}

function formatDateTime(d: string) {
  return new Date(d).toLocaleString('vi-VN')
}

const actionColors: Record<string, string> = {
  'LOGIN': 'bg-blue-50 text-blue-700',
  'CHANGE_PASSWORD': 'bg-indigo-50 text-indigo-700',
  'LOCK_USER': 'bg-red-50 text-red-700',
  'UNLOCK_USER': 'bg-emerald-50 text-emerald-700',
  'VERIFY_COMPANY': 'bg-sky-50 text-sky-700',
  'DISABLE_COMPANY': 'bg-red-50 text-red-700',
  'ENABLE_COMPANY': 'bg-emerald-50 text-emerald-700',
  'CREATE_JOB': 'bg-sky-50 text-sky-700',
  'UPDATE_JOB': 'bg-amber-50 text-amber-700',
  'DELETE_JOB': 'bg-red-50 text-red-700',
  'HIDE_JOB': 'bg-amber-50 text-amber-700',
  'UNHIDE_JOB': 'bg-emerald-50 text-emerald-700',
  'APPLY_JOB': 'bg-blue-50 text-blue-700',
}

function getBadgeClass(action: string) {
  return actionColors[action] ?? 'bg-slate-100 text-slate-700'
}

onMounted(load)
</script>
