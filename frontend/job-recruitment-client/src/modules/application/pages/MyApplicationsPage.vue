<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-4xl mx-auto space-y-6">
      <!-- Header -->
      <div class="border-b border-slate-200 pb-6">
        <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
          <Briefcase class="w-6 h-6 text-blue-600" />
          <span>Việc làm đã ứng tuyển</span>
        </h1>
        <p class="text-sm text-slate-500 mt-1">Theo dõi, kiểm tra tình trạng và tiến trình xử lý hồ sơ của bạn</p>
      </div>

      <!-- Filters/Tabs -->
      <div class="flex flex-wrap gap-2 border-b border-slate-200 pb-1">
        <button
          v-for="tab in statusTabs"
          :key="tab.value"
          @click="changeStatus(tab.value)"
          class="px-4 py-2.5 text-sm font-semibold border-b-2 -mb-px transition-all cursor-pointer"
          :class="[
            activeStatus === tab.value
              ? 'border-blue-600 text-blue-600 font-bold'
              : 'border-transparent text-slate-500 hover:text-slate-800 hover:border-slate-300'
          ]"
        >
          {{ tab.label }}
        </button>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="flex flex-col items-center justify-center py-20 gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải danh sách hồ sơ...</p>
      </div>

      <!-- Empty State -->
      <div v-else-if="applications.length === 0" class="py-12">
        <EmptyState
          title="Không tìm thấy hồ sơ"
          :description="activeStatus ? `Không tìm thấy hồ sơ nào ở trạng thái '${getStatusLabel(activeStatus)}'` : 'Bạn chưa nộp hồ sơ ứng tuyển vào bất kỳ công việc nào.'"
          iconType="inbox"
        >
          <BaseButton variant="primary" size="sm" @click="$router.push('/')" class="mt-4 cursor-pointer">
            Tìm việc ngay
          </BaseButton>
        </EmptyState>
      </div>

      <!-- List of Applications -->
      <div v-else class="space-y-4">
        <div v-for="app in applications" :key="app.id" class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-shadow duration-300">
          <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4 border-b border-slate-100 pb-4 mb-4">
            <div class="flex items-center gap-4">
              <!-- Company Logo -->
              <div class="w-12 h-12 rounded-lg border border-slate-100 overflow-hidden flex-shrink-0 bg-slate-50 flex items-center justify-center">
                <img v-if="app.companyLogoUrl" :src="getFullLogoUrl(app.companyLogoUrl)" :alt="app.companyName" class="w-full h-full object-cover" />
                <div v-else class="w-full h-full bg-gradient-to-br from-blue-500 to-indigo-600 flex items-center justify-center text-white text-base font-bold">
                  {{ app.companyName.charAt(0).toUpperCase() }}
                </div>
              </div>
              <div>
                <h3 class="font-bold text-slate-800 text-sm hover:text-blue-600 transition-colors">
                  <router-link :to="`/jobs/${app.jobId}`">{{ app.jobTitle }}</router-link>
                </h3>
                <p class="text-xs text-slate-500 font-semibold mt-0.5">{{ app.companyName }}</p>
              </div>
            </div>
            <div>
              <BaseBadge :variant="statusBadgeVariant(app.status)">
                {{ getStatusLabel(app.status) }}
              </BaseBadge>
            </div>
          </div>

          <div class="space-y-2.5 text-xs text-slate-600">
            <div class="flex items-center gap-2">
              <span class="font-semibold text-slate-400 w-28 uppercase tracking-wider">Ngày nộp:</span>
              <span class="font-bold text-slate-700 flex items-center gap-1">
                <Calendar class="w-3.5 h-3.5 text-slate-400" />
                {{ formatDate(app.appliedAt) }}
              </span>
            </div>
            <div class="flex items-center gap-2" v-if="app.updatedAt">
              <span class="font-semibold text-slate-400 w-28 uppercase tracking-wider">Cập nhật lúc:</span>
              <span class="font-bold text-slate-700 flex items-center gap-1">
                <Calendar class="w-3.5 h-3.5 text-slate-400" />
                {{ formatDate(app.updatedAt) }}
              </span>
            </div>
            <div class="flex items-center gap-2">
              <span class="font-semibold text-slate-400 w-28 uppercase tracking-wider">CV đã nộp:</span>
              <span class="font-bold text-slate-700 flex items-center gap-1">
                <FileText class="w-3.5 h-3.5 text-slate-400" />
                {{ app.cvFileName }}
              </span>
            </div>
            <div v-if="app.coverLetter" class="space-y-1.5 pt-3 border-t border-slate-50 mt-3">
              <span class="font-bold text-slate-400 uppercase tracking-wider block">Thư giới thiệu gửi đi</span>
              <p class="text-xs text-slate-600 leading-relaxed bg-slate-50 p-3 rounded-lg border border-dashed border-slate-200 whitespace-pre-line">
                {{ app.coverLetter }}
              </p>
            </div>
          </div>
        </div>

        <!-- Pagination component -->
        <Pagination
          v-if="totalPages > 1"
          v-model:currentPage="currentPage"
          :totalPages="totalPages"
          @change="changePage"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { applicationApi } from '../api/applicationApi'
import type { ApplicationResponse } from '../types/Application'
import BaseButton from '@/components/BaseButton.vue'
import BaseBadge from '@/components/BaseBadge.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { Briefcase, Calendar, FileText } from 'lucide-vue-next'

const applications = ref<ApplicationResponse[]>([])
const loading = ref(true)
const activeStatus = ref<string>('')
const currentPage = ref(1)
const totalPages = ref(1)
const pageSize = 5

const statusTabs = [
  { label: 'Tất cả', value: '' },
  { label: 'Chờ duyệt', value: 'Pending' },
  { label: 'Đang xem xét', value: 'Reviewing' },
  { label: 'Phỏng vấn', value: 'Interview' },
  { label: 'Được nhận', value: 'Accepted' },
  { label: 'Từ chối', value: 'Rejected' }
]

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'

onMounted(async () => {
  await fetchApplications()
})

async function fetchApplications() {
  loading.value = true
  try {
    const res = await applicationApi.getMyApplications(
      currentPage.value,
      pageSize,
      activeStatus.value || undefined
    )
    if (res.data.success) {
      applications.value = res.data.data.items
      totalPages.value = res.data.data.totalPages
    }
  } catch (err) {
    console.error('Failed to load applications:', err)
  } finally {
    loading.value = false
  }
}

function getFullLogoUrl(url?: string): string {
  if (!url) return ''
  return url.startsWith('http') ? url : `${BASE_URL}/${url}`
}

function getStatusLabel(status: string): string {
  switch (status) {
    case 'Pending': return 'Chờ duyệt'
    case 'Reviewing': return 'Đang xem xét'
    case 'Interview': return 'Phỏng vấn'
    case 'Accepted': return 'Được nhận'
    case 'Rejected': return 'Từ chối'
    default: return status
  }
}

function statusBadgeVariant(status: string): 'neutral' | 'info' | 'warning' | 'success' | 'danger' {
  switch (status) {
    case 'Reviewing': return 'info'
    case 'Interview': return 'warning'
    case 'Accepted': return 'success'
    case 'Rejected': return 'danger'
    case 'Pending':
    default:
      return 'neutral'
  }
}

function formatDate(dateStr: string): string {
  return new Date(dateStr).toLocaleString('vi-VN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

async function changeStatus(status: string) {
  activeStatus.value = status
  currentPage.value = 1
  await fetchApplications()
}

async function changePage(page: number) {
  currentPage.value = page
  await fetchApplications()
}
</script>
