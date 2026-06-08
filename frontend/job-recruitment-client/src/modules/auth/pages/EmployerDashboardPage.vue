<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-6xl mx-auto space-y-8">
      <!-- Header -->
      <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 border-b border-slate-200 pb-6">
        <div>
          <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
            <LayoutDashboard class="w-6 h-6 text-blue-600" />
            <span>Bảng điều khiển Nhà tuyển dụng</span>
          </h1>
          <p class="text-sm text-slate-500 mt-1">Tổng quan hoạt động và dữ liệu tuyển dụng của bạn</p>
        </div>
        <BaseButton variant="primary" size="md" @click="$router.push('/jobs/create')" class="cursor-pointer">
          <template #icon-left>
            <Plus class="w-4 h-4 mr-1.5" />
          </template>
          Đăng tin mới
        </BaseButton>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
        <div v-for="i in 4" :key="i" class="bg-white border border-slate-200 rounded-xl p-6 h-32 animate-pulse flex flex-col justify-between">
          <div class="h-4 bg-slate-100 rounded-full w-2/3"></div>
          <div class="h-8 bg-slate-100 rounded-full w-1/3"></div>
        </div>
      </div>

      <!-- Stats Grid -->
      <div v-else class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
        <!-- Companies Stat -->
        <div
          class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="$router.push('/companies')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Công ty</span>
            <div class="p-2 rounded-lg bg-blue-50 text-blue-600">
              <Building2 class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalCompanies }}</span>
            <span class="text-xs text-blue-600 font-semibold mt-2 inline-flex items-center gap-1 group-hover:underline">
              Quản lý danh sách
              <ArrowRight class="w-3 h-3" />
            </span>
          </div>
        </div>

        <!-- Jobs Stat -->
        <div
          class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
          @click="$router.push('/employer/jobs')"
        >
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Tin tuyển dụng</span>
            <div class="p-2 rounded-lg bg-amber-50 text-amber-600">
              <Briefcase class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalJobs }}</span>
            <span class="text-xs text-amber-600 font-semibold mt-2 inline-flex items-center gap-1 group-hover:underline">
              Quản lý tin đăng
              <ArrowRight class="w-3 h-3" />
            </span>
          </div>
        </div>

        <!-- Applications Stat -->
        <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm flex flex-col justify-between">
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Hồ sơ ứng tuyển</span>
            <div class="p-2 rounded-lg bg-indigo-50 text-indigo-600">
              <FileText class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalApplications }}</span>
            <span class="text-xs text-slate-400 font-medium mt-2 block">CV nhận được qua các tin tuyển dụng</span>
          </div>
        </div>

        <!-- Candidates Stat -->
        <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm flex flex-col justify-between">
          <div class="flex justify-between items-start">
            <span class="text-sm font-semibold text-slate-400 uppercase tracking-wider">Ứng viên đã nộp</span>
            <div class="p-2 rounded-lg bg-emerald-50 text-emerald-600">
              <Users class="w-5 h-5" />
            </div>
          </div>
          <div class="mt-4">
            <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalCandidates }}</span>
            <span class="text-xs text-slate-400 font-medium mt-2 block">Số lượng ứng viên không trùng lặp</span>
          </div>
        </div>
      </div>

      <!-- Quick Actions Card -->
      <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm">
        <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider mb-4">Thao tác nhanh</h2>
        <div class="flex flex-wrap gap-3">
          <BaseButton variant="outline" size="md" @click="$router.push('/companies')" class="cursor-pointer">
            <template #icon-left>
              <Building2 class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
            </template>
            Quản lý công ty
          </BaseButton>
          <BaseButton variant="outline" size="md" @click="$router.push('/employer/jobs')" class="cursor-pointer">
            <template #icon-left>
              <Briefcase class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
            </template>
            Quản lý tin tuyển dụng
          </BaseButton>
          <BaseButton variant="primary" size="md" @click="$router.push('/jobs/create')" class="cursor-pointer">
            <template #icon-left>
              <Plus class="w-4 h-4 mr-1.5" />
            </template>
            Đăng tin tuyển dụng mới
          </BaseButton>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { dashboardApi } from '@/modules/auth/api/dashboardApi'
import BaseButton from '@/components/BaseButton.vue'
import { LayoutDashboard, Building2, Briefcase, FileText, Users, Plus, ArrowRight } from 'lucide-vue-next'

const loading = ref(true)
const stats = ref({
  totalCompanies: 0,
  totalJobs: 0,
  totalApplications: 0,
  totalCandidates: 0,
})

async function loadStats() {
  try {
    const res = await dashboardApi.getEmployerDashboard()
    stats.value = res.data?.data ?? res.data
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
}

onMounted(loadStats)
</script>
