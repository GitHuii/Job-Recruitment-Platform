<template>
  <div class="bg-slate-50 min-h-screen py-10 font-sans">
    <!-- Loading -->
    <div v-if="loading" class="max-w-6xl mx-auto px-4">
      <div class="bg-white border border-slate-200 rounded-xl p-8 mb-6 animate-pulse space-y-4">
        <div class="flex items-center gap-4">
          <div class="w-16 h-16 bg-slate-100 rounded-xl"></div>
          <div class="space-y-2 flex-grow">
            <div class="h-4 bg-slate-100 rounded-full w-1/4"></div>
            <div class="h-6 bg-slate-100 rounded-full w-2/3"></div>
          </div>
        </div>
        <div class="h-10 bg-slate-100 rounded-lg w-full"></div>
      </div>
      <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div class="lg:col-span-2 space-y-6">
          <div class="bg-white border border-slate-200 rounded-xl p-8 h-80 animate-pulse"></div>
        </div>
        <div class="space-y-6">
          <div class="bg-white border border-slate-200 rounded-xl p-8 h-48 animate-pulse"></div>
        </div>
      </div>
    </div>

    <!-- Error -->
    <div v-else-if="error" class="max-w-md mx-auto px-4 py-16">
      <EmptyState
        title="Không tìm thấy việc làm"
        :description="error"
        iconType="file"
      >
        <BaseButton variant="primary" size="sm" @click="router.push('/')" class="mt-4 cursor-pointer">
          Quay lại trang chủ
        </BaseButton>
      </EmptyState>
    </div>

    <!-- Content -->
    <div v-else-if="job" class="max-w-6xl mx-auto px-4">
      <!-- Back Link -->
      <div class="mb-6">
        <router-link to="/" class="inline-flex items-center gap-2 text-sm font-semibold text-slate-500 hover:text-blue-600 transition-colors">
          <ArrowLeft class="w-4 h-4" />
          <span>Quay lại danh sách việc làm</span>
        </router-link>
      </div>

      <div class="grid grid-cols-1 lg:grid-cols-3 gap-6 items-start">
        <!-- Main Content -->
        <div class="lg:col-span-2 space-y-6">
          <!-- Job Header Card -->
          <div class="bg-white border border-slate-200 rounded-xl p-6 md:p-8 shadow-sm">
            <div class="flex flex-col sm:flex-row gap-5 items-start">
              <!-- Logo -->
              <div class="w-16 h-16 rounded-xl border border-slate-100 overflow-hidden flex-shrink-0 bg-slate-50 flex items-center justify-center">
                <img v-if="job.companyLogoUrl" :src="fullLogoUrl" :alt="job.companyName" class="w-full h-full object-cover" />
                <div v-else class="w-full h-full bg-gradient-to-br from-blue-500 to-indigo-600 flex items-center justify-center text-white text-2xl font-bold">
                  {{ job.companyName.charAt(0).toUpperCase() }}
                </div>
              </div>

              <!-- Header Info -->
              <div class="flex-grow space-y-2">
                <div class="flex items-center gap-2 flex-wrap">
                  <router-link :to="`/companies/${job.companyId}`" class="text-sm font-bold text-blue-600 hover:underline">
                    {{ job.companyName }}
                  </router-link>
                  <span v-if="job.isCompanyVerified" class="inline-flex items-center gap-1 text-[10px] font-bold text-emerald-700 bg-emerald-50 border border-emerald-200 px-2 py-0.5 rounded-full uppercase tracking-wider">
                    <CheckCircle2 class="w-3 h-3 fill-emerald-50" />
                    Đã xác minh
                  </span>
                </div>

                <h1 class="text-xl md:text-2xl font-extrabold text-slate-800 leading-tight">
                  {{ job.title }}
                </h1>

                <!-- Meta Row -->
                <div class="flex items-center gap-4 text-xs text-slate-500 flex-wrap">
                  <span class="flex items-center gap-1">
                    <MapPin class="w-4 h-4 text-slate-400" />
                    {{ job.location || 'Toàn quốc' }}
                  </span>
                  <span class="flex items-center gap-1">
                    <Calendar class="w-4 h-4 text-slate-400" />
                    Hạn nộp: {{ formatDate(job.expiredDate) }}
                  </span>
                  <span class="flex items-center gap-1">
                    <Eye class="w-4 h-4 text-slate-400" />
                    {{ job.viewCount }} lượt xem
                  </span>
                </div>
              </div>
            </div>

            <!-- Key Info Box -->
            <div class="grid grid-cols-1 sm:grid-cols-3 gap-4 bg-slate-50 rounded-xl p-4 border border-slate-100 mt-6">
              <div class="p-2">
                <span class="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-1">Mức lương</span>
                <span class="text-base font-extrabold text-emerald-600 flex items-center gap-1.5">
                  <CircleDollarSign class="w-5 h-5 text-emerald-500" />
                  {{ formatSalary(job.salaryMin, job.salaryMax) }}
                </span>
              </div>
              <div class="p-2 border-t sm:border-t-0 sm:border-l border-slate-200/50">
                <span class="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-1">Kinh nghiệm</span>
                <span class="text-base font-extrabold text-slate-800 flex items-center gap-1.5">
                  <GraduationCap class="w-5 h-5 text-slate-500" />
                  {{ job.experienceYear }} năm
                </span>
              </div>
              <div class="p-2 border-t sm:border-t-0 sm:border-l border-slate-200/50" v-if="job.quantity">
                <span class="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-1">Số lượng tuyển</span>
                <span class="text-base font-extrabold text-slate-800 flex items-center gap-1.5">
                  <Users class="w-5 h-5 text-slate-500" />
                  {{ job.quantity }} người
                </span>
              </div>
            </div>

            <!-- Skills -->
            <div class="mt-6 border-t border-slate-100 pt-6" v-if="job.skills?.length">
              <h3 class="text-xs font-bold text-slate-500 uppercase tracking-wider mb-3">Kỹ năng yêu cầu</h3>
              <div class="flex flex-wrap gap-2">
                <span v-for="skill in job.skills" :key="skill.id" class="text-xs font-semibold px-3 py-1 rounded-md bg-blue-50 text-blue-700 border border-blue-100/50">
                  {{ skill.name }}
                </span>
              </div>
            </div>

            <!-- Apply Section CTA -->
            <div class="mt-8 pt-6 border-t border-slate-100 flex items-center gap-3 flex-wrap">
              <BaseButton
                v-if="!hasApplied"
                variant="primary"
                size="lg"
                :disabled="!canApply"
                @click="isApplyModalOpen = true"
                class="shadow-lg shadow-blue-500/20 hover:shadow-blue-500/30 cursor-pointer"
              >
                Ứng tuyển ngay
              </BaseButton>
              <BaseButton
                v-else
                variant="primary"
                size="lg"
                disabled
                class="bg-emerald-600 hover:bg-emerald-600 text-white cursor-not-allowed"
              >
                <template #icon-left>
                  <CheckCircle2 class="w-5 h-5 mr-1.5 fill-emerald-50" />
                </template>
                Đã ứng tuyển thành công
              </BaseButton>

              <BaseButton
                v-if="authStore.isAuthenticated && authStore.role === 'Candidate'"
                variant="outline"
                size="lg"
                @click="toggleFavorite"
                class="cursor-pointer"
                :class="[isFavorite ? 'text-amber-500 border-amber-300 bg-amber-50 hover:bg-amber-50' : '']"
              >
                <template #icon-left>
                  <Bookmark class="w-4.5 h-4.5 mr-1.5" :class="{ 'fill-amber-500': isFavorite }" />
                </template>
                {{ isFavorite ? 'Đã lưu tin' : 'Lưu tin' }}
              </BaseButton>

              <span v-if="!authStore.isAuthenticated" class="text-xs text-slate-400">
                Vui lòng <router-link to="/login" class="text-blue-600 font-bold hover:underline">Đăng nhập</router-link> với tài khoản Ứng viên để ứng tuyển.
              </span>
              <span v-else-if="authStore.role !== 'Candidate'" class="text-xs text-amber-600 font-medium">
                Chỉ tài khoản Ứng viên mới được ứng tuyển việc làm.
              </span>
            </div>
          </div>

          <!-- Description -->
          <div v-if="job.description" class="bg-white border border-slate-200 rounded-xl p-6 md:p-8 shadow-sm">
            <h2 class="text-lg font-bold text-slate-800 border-b border-slate-100 pb-3 mb-4">Mô tả công việc</h2>
            <div class="text-sm text-slate-600 leading-relaxed space-y-2" v-html="formatText(job.description)"></div>
          </div>

          <!-- Requirements -->
          <div v-if="job.requirement" class="bg-white border border-slate-200 rounded-xl p-6 md:p-8 shadow-sm">
            <h2 class="text-lg font-bold text-slate-800 border-b border-slate-100 pb-3 mb-4">Yêu cầu ứng viên</h2>
            <div class="text-sm text-slate-600 leading-relaxed space-y-2" v-html="formatText(job.requirement)"></div>
          </div>

          <!-- Benefits -->
          <div v-if="job.benefit" class="bg-white border border-slate-200 rounded-xl p-6 md:p-8 shadow-sm">
            <h2 class="text-lg font-bold text-slate-800 border-b border-slate-100 pb-3 mb-4">Quyền lợi được hưởng</h2>
            <div class="text-sm text-slate-600 leading-relaxed space-y-2" v-html="formatText(job.benefit)"></div>
          </div>
        </div>

        <!-- Sidebar -->
        <div class="space-y-6">
          <!-- Company Card -->
          <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm text-center" v-if="job.company">
            <div class="w-16 h-16 rounded-xl border border-slate-100 overflow-hidden mx-auto mb-4 bg-slate-50 flex items-center justify-center">
              <img v-if="job.companyLogoUrl" :src="fullLogoUrl" :alt="job.companyName" class="w-full h-full object-cover" />
              <div v-else class="w-full h-full bg-gradient-to-br from-blue-500 to-indigo-600 flex items-center justify-center text-white text-2xl font-bold">
                {{ job.companyName.charAt(0).toUpperCase() }}
              </div>
            </div>
            <h3 class="font-bold text-slate-800 text-base mb-4">{{ job.companyName }}</h3>

            <div class="text-left space-y-3 mb-6 border-t border-slate-100 pt-4">
              <div v-if="job.company.employeeCount" class="flex items-start gap-2.5 text-xs text-slate-600">
                <Users class="w-4 h-4 text-slate-400 flex-shrink-0" />
                <span>Quy mô: {{ job.company.employeeCount }} nhân viên</span>
              </div>
              <div v-if="job.company.website" class="flex items-start gap-2.5 text-xs text-slate-600">
                <Globe class="w-4 h-4 text-slate-400 flex-shrink-0" />
                <a :href="job.company.website" target="_blank" class="text-blue-600 hover:underline break-all">{{ job.company.website }}</a>
              </div>
              <div v-if="job.company.address" class="flex items-start gap-2.5 text-xs text-slate-600">
                <MapPin class="w-4 h-4 text-slate-400 flex-shrink-0" />
                <span class="break-words">{{ job.company.address }}</span>
              </div>
            </div>

            <BaseButton variant="outline" size="sm" block @click="router.push(`/companies/${job.companyId}`)" class="cursor-pointer">
              Xem trang công ty
            </BaseButton>
          </div>

          <!-- Share Link Card -->
          <div class="bg-white border border-slate-200 rounded-xl p-5 shadow-sm">
            <h4 class="text-sm font-bold text-slate-800 mb-3">Chia sẻ tin tuyển dụng</h4>
            <BaseButton variant="outline" size="sm" block @click="copyLink" class="cursor-pointer">
              <template #icon-left>
                <Check v-if="copied" class="w-4 h-4 mr-1.5 text-emerald-600" />
                <Link2 v-else class="w-4 h-4 mr-1.5" />
              </template>
              {{ copied ? 'Đã sao chép link!' : 'Sao chép liên kết' }}
            </BaseButton>
          </div>
        </div>
      </div>
    </div>

    <!-- Apply Modal -->
    <ApplyModal
      v-if="job"
      :isOpen="isApplyModalOpen"
      :jobId="job.id"
      :jobTitle="job.title"
      @close="isApplyModalOpen = false"
      @applied="onApplied"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { jobApi } from '../api/jobApi'
import type { JobDetailResponse } from '../types/Job'
import { useAuthStore } from '@/stores/authStore'
import ApplyModal from '@/modules/application/components/ApplyModal.vue'
import { applicationApi } from '@/modules/application/api/applicationApi'
import { favoriteApi } from '@/modules/favorite/api/favoriteApi'
import BaseButton from '@/components/BaseButton.vue'
import EmptyState from '@/components/EmptyState.vue'
import {
  ArrowLeft,
  CheckCircle2,
  MapPin,
  Calendar,
  Eye,
  CircleDollarSign,
  GraduationCap,
  Users,
  Bookmark,
  Globe,
  Link2,
  Check
} from 'lucide-vue-next'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const job = ref<JobDetailResponse | null>(null)
const loading = ref(true)
const error = ref<string | null>(null)
const copied = ref(false)

const isApplyModalOpen = ref(false)
const hasApplied = ref(false)
const isFavorite = ref(false)

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'
const fullLogoUrl = computed(() =>
  job.value?.companyLogoUrl?.startsWith('http')
    ? job.value.companyLogoUrl
    : `${BASE_URL}/${job.value?.companyLogoUrl}`
)

const canApply = computed(() => authStore.isAuthenticated && authStore.role === 'Candidate')

onMounted(async () => {
  const id = route.params.id as string
  try {
    const res = await jobApi.getById(id)
    job.value = res.data.data

    if (authStore.isAuthenticated && authStore.role === 'Candidate') {
      // Check application status
      const appRes = await applicationApi.getMyApplications(1, 100)
      hasApplied.value = appRes.data.data.items.some(a => a.jobId === id)

      // Check favorite status
      const favRes = await favoriteApi.getMyFavorites(1, 100)
      isFavorite.value = favRes.data.data.items.some(f => f.id === id)
    }
  } catch (err: any) {
    error.value = err?.response?.data?.message || 'Không thể tải thông tin việc làm'
  } finally {
    loading.value = false
  }
})

function onApplied() {
  hasApplied.value = true
}

async function toggleFavorite() {
  if (!job.value) return
  try {
    if (isFavorite.value) {
      await favoriteApi.remove(job.value.id)
      isFavorite.value = false
    } else {
      await favoriteApi.add(job.value.id)
      isFavorite.value = true
    }
  } catch (err) {
    console.error('Failed to toggle favorite status:', err)
  }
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

function formatText(text: string): string {
  return text.replace(/\n/g, '<br/>')
}

async function copyLink() {
  await navigator.clipboard.writeText(window.location.href)
  copied.value = true
  setTimeout(() => (copied.value = false), 2000)
}
</script>
