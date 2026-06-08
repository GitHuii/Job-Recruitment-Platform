<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-6xl mx-auto space-y-8">
      <!-- Header -->
      <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 border-b border-slate-200 pb-6">
        <div>
          <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
            <LayoutDashboard class="w-6 h-6 text-blue-600" />
            <span>Bảng điều khiển Ứng viên</span>
          </h1>
          <p class="text-sm text-slate-500 mt-1">Theo dõi trạng thái và quản lý hồ sơ ứng tuyển của bạn</p>
        </div>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
        <div v-for="i in 6" :key="i" class="bg-white border border-slate-200 rounded-xl p-6 h-32 animate-pulse flex flex-col justify-between">
          <div class="h-4 bg-slate-100 rounded-full w-2/3"></div>
          <div class="h-8 bg-slate-100 rounded-full w-1/3"></div>
        </div>
      </div>

      <!-- Stats Grid -->
      <div v-else class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
        <!-- Total Applications -->
        <div
          class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="$router.push('/applications')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Tổng hồ sơ đã nộp</span>
            <div class="p-2 rounded-lg bg-blue-50 text-blue-600">
              <Folder class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalApplications }}</span>
            <span class="text-xs text-blue-600 font-semibold mt-2 inline-flex items-center gap-1 group-hover:underline">
              Xem chi tiết hồ sơ
              <ArrowRight class="w-3 h-3" />
            </span>
          </div>
        </div>

        <!-- Pending Applications -->
        <div
          class="bg-white border border-slate-200 hover:border-slate-300 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="goToApplications('Pending')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Chờ xem xét</span>
            <div class="p-2 rounded-lg bg-slate-100 text-slate-600">
              <Clock class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.pendingApplications }}</span>
            <span class="text-xs text-slate-400 font-medium mt-2 block">Đang đợi nhà tuyển dụng phản hồi</span>
          </div>
        </div>

        <!-- Reviewing Applications -->
        <div
          class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="goToApplications('Reviewing')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Đang xem xét</span>
            <div class="p-2 rounded-lg bg-indigo-50 text-indigo-600">
              <Search class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.reviewingApplications }}</span>
            <span class="text-xs text-slate-400 font-medium mt-2 block">Hồ sơ đã được mở xem xét</span>
          </div>
        </div>

        <!-- Interview Applications -->
        <div
          class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="goToApplications('Interview')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Lên lịch phỏng vấn</span>
            <div class="p-2 rounded-lg bg-amber-50 text-amber-600">
              <CalendarCheck class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.interviewApplications }}</span>
            <span class="text-xs text-slate-400 font-medium mt-2 block">Có lời mời phỏng vấn mới</span>
          </div>
        </div>

        <!-- Accepted Applications -->
        <div
          class="bg-white border border-slate-200 hover:border-emerald-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="goToApplications('Accepted')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Được nhận</span>
            <div class="p-2 rounded-lg bg-emerald-50 text-emerald-600">
              <CheckCircle2 class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.acceptedApplications }}</span>
            <span class="text-xs text-slate-400 font-medium mt-2 block">Chúc mừng! Bạn đã trúng tuyển</span>
          </div>
        </div>

        <!-- Rejected Applications -->
        <div
          class="bg-white border border-slate-200 hover:border-red-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="goToApplications('Rejected')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Bị từ chối</span>
            <div class="p-2 rounded-lg bg-red-50 text-red-600">
              <XCircle class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.rejectedApplications }}</span>
            <span class="text-xs text-slate-400 font-medium mt-2 block">Hồ sơ không được thông qua</span>
          </div>
        </div>
      </div>

      <!-- Quick Actions -->
      <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm">
        <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider mb-4">Thao tác nhanh</h2>
        <div class="flex flex-wrap gap-3">
          <BaseButton variant="outline" size="md" @click="$router.push('/applications')" class="cursor-pointer">
            <template #icon-left>
              <FileText class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
            </template>
            Xem danh sách hồ sơ
          </BaseButton>
          <BaseButton variant="outline" size="md" @click="$router.push('/profile/cv')" class="cursor-pointer">
            <template #icon-left>
              <FileText class="w-4.5 h-4.5 mr-1.5 text-blue-500" />
            </template>
            Quản lý CV của tôi
          </BaseButton>
          <BaseButton variant="outline" size="md" @click="$router.push('/')" class="cursor-pointer">
            <template #icon-left>
              <Search class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
            </template>
            Tìm việc làm mới
          </BaseButton>
          <BaseButton variant="outline" size="md" @click="$router.push('/favorites')" class="cursor-pointer">
            <template #icon-left>
              <Heart class="w-4.5 h-4.5 mr-1.5 text-rose-500 fill-rose-50" />
            </template>
            Việc làm đã lưu
          </BaseButton>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { dashboardApi } from '@/modules/auth/api/dashboardApi'
import BaseButton from '@/components/BaseButton.vue'
import {
  LayoutDashboard,
  Folder,
  Clock,
  Search,
  CalendarCheck,
  CheckCircle2,
  XCircle,
  ArrowRight,
  FileText,
  Heart
} from 'lucide-vue-next'

const router = useRouter()
const loading = ref(true)
const stats = ref({
  totalApplications: 0,
  pendingApplications: 0,
  reviewingApplications: 0,
  interviewApplications: 0,
  acceptedApplications: 0,
  rejectedApplications: 0,
})

async function loadStats() {
  try {
    const res = await dashboardApi.getCandidateDashboard()
    stats.value = res.data?.data ?? res.data
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
}

function goToApplications(status: string) {
  router.push({ path: '/applications', query: { status } })
}

onMounted(loadStats)
</script>
