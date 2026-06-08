<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-4xl mx-auto space-y-6">
      <!-- Header -->
      <div class="border-b border-slate-200 pb-6">
        <router-link to="/employer/jobs" class="inline-flex items-center gap-2 text-sm font-semibold text-slate-500 hover:text-blue-600 transition-colors mb-3">
          <ArrowLeft class="w-4 h-4" />
          <span>Quản lý tin tuyển dụng</span>
        </router-link>
        <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight" v-if="job">
          Hồ sơ ứng tuyển: {{ job.title }}
        </h1>
        <div v-else class="h-8 bg-slate-200 rounded-lg animate-pulse w-3/4 mb-2"></div>
        <p class="text-sm text-slate-500 mt-1" v-if="job">Quản lý, đánh giá và cập nhật trạng thái hồ sơ của các ứng viên</p>
      </div>

      <!-- Status Filter Tabs -->
      <div class="bg-white border border-slate-200 rounded-xl p-2 shadow-xs flex flex-wrap gap-1.5">
        <button
          v-for="s in statuses"
          :key="s.value"
          @click="filterStatus(s.value)"
          :class="[
            'px-4 py-2 text-xs font-semibold rounded-lg transition-all duration-200 cursor-pointer',
            selectedStatus === s.value
              ? 'bg-blue-600 text-white shadow-sm shadow-blue-500/15'
              : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
          ]"
        >
          {{ s.label }}
        </button>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="flex flex-col items-center justify-center py-20 gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải danh sách hồ sơ...</p>
      </div>

      <!-- Error State -->
      <div v-else-if="error" class="bg-red-50 border border-red-100 rounded-xl p-4 text-red-800 text-sm font-medium">
        {{ error }}
      </div>

      <!-- Empty State -->
      <div v-else-if="applicants.length === 0" class="py-12">
        <EmptyState
          :title="selectedStatus === 'All' ? 'Chưa có hồ sơ ứng tuyển nào' : 'Không tìm thấy hồ sơ nào'"
          :description="selectedStatus === 'All' 
            ? 'Tin tuyển dụng của bạn hiện tại chưa nhận được lượt ứng tuyển nào từ ứng viên.' 
            : 'Không có ứng viên nào ở trạng thái này cho công việc hiện tại.'"
          iconType="inbox"
        />
      </div>

      <!-- List of Applicants -->
      <div v-else class="space-y-4">
        <div v-for="app in applicants" :key="app.id" class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm">
          <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <!-- Left Info Column -->
            <div class="md:col-span-2 space-y-4 md:border-r md:border-slate-100 md:pr-6">
              <div class="flex items-center gap-4">
                <!-- Avatar -->
                <div class="w-14 h-14 rounded-full border border-slate-200 overflow-hidden flex-shrink-0 bg-slate-50 flex items-center justify-center">
                  <img v-if="app.candidateAvatarUrl" :src="getFullUrl(app.candidateAvatarUrl)" :alt="app.candidateFullName" class="w-full h-full object-cover" />
                  <div v-else class="w-full h-full bg-blue-50 text-blue-600 flex items-center justify-center text-xl font-bold">
                    {{ app.candidateFullName.charAt(0).toUpperCase() }}
                  </div>
                </div>
                <div>
                  <h3 class="font-bold text-slate-800 text-base">{{ app.candidateFullName }}</h3>
                  <p class="text-xs text-slate-500 flex items-center gap-1.5 mt-0.5">
                    <Mail class="w-3.5 h-3.5 text-slate-400" />
                    {{ app.candidateEmail }}
                  </p>
                </div>
              </div>

              <!-- Metadata -->
              <div class="bg-slate-50 border border-slate-100 rounded-xl p-4 space-y-2.5 text-xs text-slate-600">
                <div class="flex items-center gap-2">
                  <span class="font-semibold text-slate-400 w-24 uppercase tracking-wider">Ngày nộp:</span>
                  <span class="font-bold text-slate-700 flex items-center gap-1">
                    <Calendar class="w-3.5 h-3.5 text-slate-400" />
                    {{ formatDate(app.appliedAt) }}
                  </span>
                </div>
                <div class="flex items-center gap-2">
                  <span class="font-semibold text-slate-400 w-24 uppercase tracking-wider">Hồ sơ CV:</span>
                  <span class="font-bold text-slate-700">
                    <router-link :to="'/cv-viewer/' + app.cvId" target="_blank" class="text-blue-600 hover:underline inline-flex items-center gap-1.5">
                      <Eye class="w-3.5 h-3.5" />
                      Xem CV bảo mật ({{ app.cvFileName }})
                    </router-link>
                  </span>
                </div>
              </div>

              <!-- Cover Letter -->
              <div v-if="app.coverLetter" class="space-y-1.5">
                <h4 class="text-xs font-bold text-slate-400 uppercase tracking-wider">Thư giới thiệu của ứng viên</h4>
                <p class="text-xs text-slate-600 leading-relaxed bg-slate-50/50 p-3 rounded-lg border border-dashed border-slate-200 whitespace-pre-line">
                  {{ app.coverLetter }}
                </p>
              </div>
            </div>

            <!-- Right Status Actions Column -->
            <div class="flex flex-col justify-between space-y-4">
              <div class="space-y-1.5">
                <span class="block text-xs font-semibold text-slate-400 uppercase tracking-wider">Trạng thái hồ sơ</span>
                <BaseBadge :variant="statusBadgeVariant(app.status)">
                  {{ getStatusLabel(app.status) }}
                </BaseBadge>
              </div>

              <!-- Action buttons depending on status -->
              <div v-if="!isFinalStatus(app.status)" class="space-y-2.5 pt-4 border-t border-slate-100 md:border-t-0 md:pt-0">
                <span class="block text-xs font-bold text-slate-400 uppercase tracking-wider">Cập nhật tiến trình</span>

                <!-- Pending -> Reviewing -->
                <BaseButton
                  v-if="app.status === 'Pending'"
                  variant="outline"
                  size="sm"
                  block
                  @click="updateAppStatus(app.id, 'Reviewing')"
                  :loading="updatingId === app.id"
                  class="cursor-pointer"
                >
                  <template #icon-left>
                    <Search class="w-4 h-4 mr-1.5 text-slate-500" />
                  </template>
                  Đánh dấu đang xem xét
                </BaseButton>

                <!-- Reviewing -> Interview / Rejected -->
                <div v-if="app.status === 'Reviewing'" class="flex flex-col gap-2">
                  <BaseButton
                    variant="primary"
                    size="sm"
                    block
                    @click="updateAppStatus(app.id, 'Interview')"
                    :loading="updatingId === app.id"
                    class="cursor-pointer"
                  >
                    <template #icon-left>
                      <CalendarCheck class="w-4 h-4 mr-1.5" />
                    </template>
                    Hẹn lịch phỏng vấn
                  </BaseButton>
                  <BaseButton
                    variant="danger"
                    size="sm"
                    block
                    @click="updateAppStatus(app.id, 'Rejected')"
                    :loading="updatingId === app.id"
                    class="cursor-pointer"
                  >
                    <template #icon-left>
                      <XCircle class="w-4 h-4 mr-1.5" />
                    </template>
                    Từ chối hồ sơ
                  </BaseButton>
                </div>

                <!-- Interview -> Accepted / Rejected -->
                <div v-if="app.status === 'Interview'" class="flex flex-col gap-2">
                  <BaseButton
                    variant="primary"
                    size="sm"
                    block
                    @click="updateAppStatus(app.id, 'Accepted')"
                    :loading="updatingId === app.id"
                    class="bg-emerald-600 hover:bg-emerald-700 text-white cursor-pointer"
                  >
                    <template #icon-left>
                      <CheckCircle class="w-4 h-4 mr-1.5" />
                    </template>
                    Nhận ứng viên
                  </BaseButton>
                  <BaseButton
                    variant="danger"
                    size="sm"
                    block
                    @click="updateAppStatus(app.id, 'Rejected')"
                    :loading="updatingId === app.id"
                    class="cursor-pointer"
                  >
                    <template #icon-left>
                      <XCircle class="w-4 h-4 mr-1.5" />
                    </template>
                    Từ chối hồ sơ
                  </BaseButton>
                </div>
              </div>

              <div v-else class="text-xs italic text-slate-400 font-medium">
                Tiến trình xử lý hồ sơ này đã kết thúc.
              </div>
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
import { useRoute } from 'vue-router'
import { applicationApi } from '../api/applicationApi'
import { jobApi } from '@/modules/job/api/jobApi'
import type { ApplicantResponse } from '../types/Application'
import { useToastStore } from '@/stores/toastStore'
import BaseButton from '@/components/BaseButton.vue'
import BaseBadge from '@/components/BaseBadge.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import {
  ArrowLeft,
  Mail,
  Calendar,
  Download,
  Search,
  CalendarCheck,
  XCircle,
  CheckCircle,
  Eye
} from 'lucide-vue-next'

const route = useRoute()
const toastStore = useToastStore()
const applicants = ref<ApplicantResponse[]>([])
const job = ref<any>(null)
const loading = ref(true)
const error = ref<string | null>(null)
const currentPage = ref(1)
const totalPages = ref(1)
const pageSize = 5
const updatingId = ref<string | null>(null)

const selectedStatus = ref<string>('All')
const statuses = [
  { value: 'All', label: 'Tất cả' },
  { value: 'Pending', label: 'Chờ duyệt' },
  { value: 'Reviewing', label: 'Đang xem xét' },
  { value: 'Interview', label: 'Phỏng vấn' },
  { value: 'Accepted', label: 'Trúng tuyển' },
  { value: 'Rejected', label: 'Từ chối' }
]

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'

onMounted(async () => {
  const jobId = route.params.id as string
  await Promise.all([
    fetchJobDetails(jobId),
    fetchApplicants(jobId)
  ])
})

async function fetchJobDetails(jobId: string) {
  try {
    const res = await jobApi.getById(jobId)
    job.value = res.data.data
  } catch (err) {
    console.error('Failed to load job details:', err)
  }
}

async function fetchApplicants(jobId: string) {
  loading.value = true
  try {
    const statusParam = selectedStatus.value === 'All' ? undefined : selectedStatus.value
    const res = await applicationApi.getApplicantsByJob(jobId, currentPage.value, pageSize, statusParam)
    if (res.data.success) {
      applicants.value = res.data.data.items
      totalPages.value = res.data.data.totalPages
    }
  } catch (err: any) {
    error.value = err?.response?.data?.message || 'Có lỗi xảy ra khi tải danh sách ứng viên.'
  } finally {
    loading.value = false
  }
}

async function filterStatus(statusValue: string) {
  selectedStatus.value = statusValue
  currentPage.value = 1
  const jobId = route.params.id as string
  await fetchApplicants(jobId)
}

function getFullUrl(url?: string): string {
  if (!url) return ''
  return url.startsWith('http') ? url : `${BASE_URL}/${url}`
}

function getStatusLabel(status: string): string {
  switch (status) {
    case 'Pending': return 'Chờ duyệt'
    case 'Reviewing': return 'Đang xem xét'
    case 'Interview': return 'Lên lịch phỏng vấn'
    case 'Accepted': return 'Đã trúng tuyển'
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

function isFinalStatus(status: string): boolean {
  return status === 'Accepted' || status === 'Rejected'
}

function formatDate(dateStr: string): string {
  return new Date(dateStr).toLocaleDateString('vi-VN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit'
  })
}

async function updateAppStatus(id: string, newStatus: string) {
  updatingId.value = id
  try {
    const res = await applicationApi.updateStatus(id, newStatus)
    if (res.data.success) {
      // Find and update local list
      const app = applicants.value.find(a => a.id === id)
      if (app) {
        app.status = res.data.data.status as any
        app.updatedAt = res.data.data.updatedAt
      }
      toastStore.success('Cập nhật trạng thái hồ sơ thành công!')
    }
  } catch (err: any) {
    toastStore.error(err?.response?.data?.message || 'Không thể cập nhật trạng thái hồ sơ.')
  } finally {
    updatingId.value = null
  }
}

async function changePage(page: number) {
  currentPage.value = page
  const jobId = route.params.id as string
  await fetchApplicants(jobId)
}
</script>
