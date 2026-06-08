<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-6xl mx-auto space-y-6">
      <!-- Header -->
      <div class="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 border-b border-slate-200 pb-6">
        <div>
          <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight">Quản lý tin tuyển dụng</h1>
          <p class="text-sm text-slate-500 mt-1">Xem, cập nhật và theo dõi hiệu suất các công việc đã đăng tuyển</p>
        </div>
        <BaseButton variant="primary" size="md" @click="$router.push('/jobs/create')" class="cursor-pointer">
          <template #icon-left>
            <Plus class="w-4 h-4 mr-1.5" />
          </template>
          Đăng tin mới
        </BaseButton>
      </div>

      <!-- Status Filter Tabs -->
      <div class="flex flex-wrap gap-2 border-b border-slate-200 pb-1">
        <button
          v-for="tab in statusTabs"
          :key="tab.value"
          @click="activeStatus = tab.value"
          class="px-4 py-2.5 text-sm font-semibold border-b-2 -mb-px transition-all cursor-pointer flex items-center gap-1.5"
          :class="[
            activeStatus === tab.value
              ? 'border-blue-600 text-blue-600 font-bold'
              : 'border-transparent text-slate-500 hover:text-slate-800 hover:border-slate-300'
          ]"
        >
          <span>{{ tab.label }}</span>
          <span
            class="text-[10px] font-bold px-2 py-0.5 rounded-full"
            :class="[activeStatus === tab.value ? 'bg-blue-50 text-blue-700' : 'bg-slate-100 text-slate-600']"
          >
            {{ countByStatus(tab.value) }}
          </span>
        </button>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="space-y-3">
        <div v-for="n in 3" :key="n" class="bg-white border border-slate-200 rounded-xl p-6 h-28 animate-pulse flex flex-col justify-between">
          <div class="h-4 bg-slate-100 rounded-full w-1/3"></div>
          <div class="h-3 bg-slate-100 rounded-full w-2/3"></div>
        </div>
      </div>

      <!-- Empty State -->
      <div v-else-if="filteredJobs.length === 0" class="py-12">
        <EmptyState
          title="Không tìm thấy tin tuyển dụng"
          :description="activeStatus === 'all' ? 'Bắt đầu kết nối với ứng viên bằng cách đăng tin tuyển dụng đầu tiên của bạn.' : 'Không có tin tuyển dụng nào thuộc trạng thái này.'"
          iconType="briefcase"
        >
          <BaseButton variant="primary" size="sm" @click="$router.push('/jobs/create')" class="mt-4 cursor-pointer">
            Đăng tin ngay
          </BaseButton>
        </EmptyState>
      </div>

      <!-- Job List Table / Cards -->
      <div v-else class="bg-white border border-slate-200 rounded-xl shadow-sm overflow-hidden">
        <!-- Desktop Table View -->
        <div class="hidden md:block overflow-x-auto">
          <table class="w-full border-collapse text-left text-sm text-slate-500">
            <thead class="bg-slate-50 border-b border-slate-200 text-xs font-bold text-slate-700 uppercase tracking-wider">
              <tr>
                <th class="px-6 py-4">Công việc</th>
                <th class="px-6 py-4">Trạng thái</th>
                <th class="px-6 py-4">Ngày đăng</th>
                <th class="px-6 py-4">Hạn nộp</th>
                <th class="px-6 py-4 text-center">Lượt xem</th>
                <th class="px-6 py-4 text-right">Thao tác</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-for="job in filteredJobs" :key="job.id" class="hover:bg-slate-50/50 transition-colors">
                <td class="px-6 py-4">
                  <div class="font-bold text-slate-800 text-sm mb-1">{{ job.title }}</div>
                  <div class="flex items-center gap-3 text-xs text-slate-500">
                    <span class="flex items-center gap-1">
                      <MapPin class="w-3.5 h-3.5 text-slate-400" />
                      {{ job.location || 'Toàn quốc' }}
                    </span>
                    <span class="flex items-center gap-1">
                      <CircleDollarSign class="w-3.5 h-3.5 text-slate-400" />
                      {{ formatSalary(job.salaryMin, job.salaryMax) }}
                    </span>
                  </div>
                  <div class="flex flex-wrap gap-1 mt-2" v-if="job.skills?.length">
                    <span v-for="s in job.skills.slice(0, 3)" :key="s.id" class="text-[9px] font-bold uppercase px-1.5 py-0.5 rounded bg-slate-100 text-slate-600 border border-slate-200/30">
                      {{ s.name }}
                    </span>
                  </div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <BaseBadge :variant="statusBadgeVariant(job.status)">
                    {{ statusLabel(job.status) }}
                  </BaseBadge>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-xs text-slate-500">
                  {{ formatDate(job.createdAt) }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-xs" :class="[isExpired(job.expiredDate) ? 'text-red-500 font-semibold' : 'text-slate-500']">
                  {{ formatDate(job.expiredDate) }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-center text-xs text-slate-500 font-semibold">
                  {{ job.viewCount }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-right">
                  <div class="flex items-center justify-end gap-1.5">
                    <router-link :to="`/jobs/${job.id}/applicants`" class="p-1.5 rounded-lg border border-slate-200 hover:border-blue-300 hover:bg-blue-50 text-slate-600 hover:text-blue-600 transition-colors flex items-center justify-center" title="Xem ứng viên">
                      <Users class="w-4 h-4" />
                    </router-link>
                    <router-link :to="`/jobs/${job.id}/edit`" class="p-1.5 rounded-lg border border-slate-200 hover:border-blue-300 hover:bg-blue-50 text-slate-600 hover:text-blue-600 transition-colors flex items-center justify-center" title="Chỉnh sửa">
                      <Edit2 class="w-4 h-4" />
                    </router-link>
                    <button
                      v-if="job.status === 0"
                      @click="handlePublish(job.id)"
                      class="p-1.5 rounded-lg border border-slate-200 hover:border-emerald-300 hover:bg-emerald-50 text-slate-600 hover:text-emerald-600 transition-colors flex items-center justify-center cursor-pointer"
                      title="Phát hành tin tuyển dụng"
                    >
                      <Send class="w-4 h-4" />
                    </button>
                    <button
                      v-if="job.status === 1"
                      @click="handleClose(job.id)"
                      class="p-1.5 rounded-lg border border-slate-200 hover:border-amber-300 hover:bg-amber-50 text-slate-600 hover:text-amber-600 transition-colors flex items-center justify-center cursor-pointer"
                      title="Đóng tuyển dụng"
                    >
                      <Lock class="w-4 h-4" />
                    </button>
                    <button
                      @click="handleDelete(job.id)"
                      class="p-1.5 rounded-lg border border-slate-200 hover:border-red-300 hover:bg-red-50 text-slate-600 hover:text-red-600 transition-colors flex items-center justify-center cursor-pointer"
                      title="Xóa tin tuyển dụng"
                    >
                      <Trash2 class="w-4 h-4" />
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Mobile List View -->
        <div class="md:hidden divide-y divide-slate-100">
          <div v-for="job in filteredJobs" :key="job.id" class="p-5 space-y-4">
            <div>
              <div class="flex justify-between items-start gap-2">
                <h3 class="font-bold text-slate-800 text-sm">{{ job.title }}</h3>
                <BaseBadge :variant="statusBadgeVariant(job.status)">
                  {{ statusLabel(job.status) }}
                </BaseBadge>
              </div>
              <div class="flex items-center gap-3 text-xs text-slate-400 mt-1">
                <span class="flex items-center gap-0.5">
                  <MapPin class="w-3.5 h-3.5" />
                  {{ job.location || 'Toàn quốc' }}
                </span>
                <span class="flex items-center gap-0.5">
                  <CircleDollarSign class="w-3.5 h-3.5" />
                  {{ formatSalary(job.salaryMin, job.salaryMax) }}
                </span>
              </div>
            </div>

            <div class="grid grid-cols-2 gap-2 text-xs border-t border-slate-50 pt-3 text-slate-500">
              <div>Ngày đăng: <span class="font-semibold text-slate-700">{{ formatDate(job.createdAt) }}</span></div>
              <div :class="[isExpired(job.expiredDate) ? 'text-red-500' : '']">
                Hạn nộp: <span class="font-semibold text-slate-700">{{ formatDate(job.expiredDate) }}</span>
              </div>
              <div>Lượt xem: <span class="font-semibold text-slate-700">{{ job.viewCount }}</span></div>
            </div>

            <div class="flex justify-end gap-1.5 pt-3 border-t border-slate-50">
              <router-link :to="`/jobs/${job.id}/applicants`" class="flex-grow text-center text-xs font-semibold py-2 px-3 border border-slate-200 rounded-lg text-slate-700 hover:bg-slate-50 flex items-center justify-center gap-1.5">
                <Users class="w-3.5 h-3.5" />
                Ứng viên
              </router-link>
              <router-link :to="`/jobs/${job.id}/edit`" class="p-2 border border-slate-200 rounded-lg text-slate-700 hover:bg-slate-50 flex items-center justify-center">
                <Edit2 class="w-3.5 h-3.5" />
              </router-link>
              <button
                v-if="job.status === 0"
                @click="handlePublish(job.id)"
                class="p-2 border border-slate-200 rounded-lg text-slate-700 hover:bg-slate-50 flex items-center justify-center cursor-pointer"
              >
                <Send class="w-3.5 h-3.5 text-emerald-600" />
              </button>
              <button
                v-if="job.status === 1"
                @click="handleClose(job.id)"
                class="p-2 border border-slate-200 rounded-lg text-slate-700 hover:bg-slate-50 flex items-center justify-center cursor-pointer"
              >
                <Lock class="w-3.5 h-3.5 text-amber-600" />
              </button>
              <button
                @click="handleDelete(job.id)"
                class="p-2 border border-slate-200 rounded-lg text-slate-700 hover:bg-slate-50 flex items-center justify-center cursor-pointer"
              >
                <Trash2 class="w-3.5 h-3.5 text-red-600" />
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { jobApi } from '../api/jobApi'
import { useJobManagement } from '../composables/useJobManagement'
import type { JobResponse } from '../types/Job'
import { useToastStore } from '@/stores/toastStore'
import BaseButton from '@/components/BaseButton.vue'
import BaseBadge from '@/components/BaseBadge.vue'
import EmptyState from '@/components/EmptyState.vue'
import { MapPin, CircleDollarSign, Plus, Users, Edit2, Send, Lock, Trash2 } from 'lucide-vue-next'

const jobs = ref<JobResponse[]>([])
const loading = ref(true)
const { publishJob, closeJob, deleteJob } = useJobManagement()
const toastStore = useToastStore()

const statusTabs = [
  { label: 'Tất cả', value: 'all' },
  { label: 'Nháp (Draft)', value: '0' },
  { label: 'Đang tuyển (Published)', value: '1' },
  { label: 'Đã đóng (Closed)', value: '2' },
]

const activeStatus = ref('all')

const filteredJobs = computed(() => {
  if (activeStatus.value === 'all') return jobs.value
  return jobs.value.filter(j => String(j.status) === activeStatus.value)
})

function countByStatus(val: string) {
  if (val === 'all') return jobs.value.length
  return jobs.value.filter(j => String(j.status) === val).length
}

async function fetchJobs() {
  loading.value = true
  try {
    const res = await jobApi.getMyJobs()
    jobs.value = res.data.data || []
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
}

onMounted(fetchJobs)

async function handlePublish(id: string) {
  try {
    await publishJob(id)
    const job = jobs.value.find(j => j.id === id)
    if (job) job.status = 1
    toastStore.success('Đăng tin tuyển dụng thành công!')
  } catch {
    toastStore.error('Có lỗi xảy ra khi phát hành tin tuyển dụng.')
  }
}

async function handleClose(id: string) {
  try {
    await closeJob(id)
    const job = jobs.value.find(j => j.id === id)
    if (job) job.status = 2
    toastStore.success('Đã đóng nhận hồ sơ tuyển dụng.')
  } catch {
    toastStore.error('Không thể đóng nhận hồ sơ.')
  }
}

async function handleDelete(id: string) {
  if (!window.confirm('Bạn có chắc muốn xóa tin tuyển dụng này?')) return
  try {
    await deleteJob(id)
    jobs.value = jobs.value.filter(j => j.id !== id)
    toastStore.success('Đã xóa tin tuyển dụng thành công!')
  } catch {
    toastStore.error('Không thể xóa tin tuyển dụng.')
  }
}

function statusLabel(status: number) {
  return ['Nháp', 'Đang tuyển', 'Đã đóng'][status] || 'Không rõ'
}

function statusBadgeVariant(status: number): 'neutral' | 'success' | 'danger' | 'warning' | 'primary' | 'info' {
  return (['neutral', 'success', 'danger'] as const)[status] || 'neutral'
}

function formatSalary(min?: number, max?: number): string {
  const fmt = (v: number) => {
    if (v >= 1000000) {
      return (v / 1000000).toFixed(0) + ' triệu'
    }
    return new Intl.NumberFormat('vi-VN').format(v)
  }
  if (min && max) return `${fmt(min)} - ${fmt(max)}`
  if (min) return `Từ ${fmt(min)}`
  if (max) return `Đến ${fmt(max)}`
  return 'Thỏa thuận'
}

function formatDate(d: string): string {
  return new Date(d).toLocaleDateString('vi-VN')
}

function isExpired(d: string): boolean {
  return new Date(d) < new Date()
}
</script>
