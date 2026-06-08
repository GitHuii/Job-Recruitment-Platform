<template>
  <div class="max-w-6xl mx-auto space-y-8 font-sans">
    <!-- Header -->
    <div class="border-b border-slate-200 pb-6">
      <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
        <ShieldAlert class="w-6 h-6 text-blue-600" />
        <span>Hệ thống quản trị (Admin Dashboard)</span>
      </h1>
      <p class="text-sm text-slate-500 mt-1">Tổng quan toàn bộ hoạt động hệ thống tuyển dụng</p>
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
      <!-- Users -->
      <div
        class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
        @click="$router.push('/admin/users')"
      >
        <div class="flex justify-between items-start">
          <span class="text-xs font-bold text-slate-400 uppercase tracking-wider">Người dùng</span>
          <div class="p-2 rounded-lg bg-blue-50 text-blue-600">
            <Users class="w-5 h-5" />
          </div>
        </div>
        <div class="mt-4">
          <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalUsers }}</span>
          <span class="text-xs text-blue-600 font-semibold mt-2 inline-flex items-center gap-1 group-hover:underline">
            Quản lý người dùng &rarr;
          </span>
        </div>
      </div>

      <!-- Companies -->
      <div
        class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
        @click="$router.push('/admin/companies')"
      >
        <div class="flex justify-between items-start">
          <span class="text-xs font-bold text-slate-400 uppercase tracking-wider">Công ty</span>
          <div class="p-2 rounded-lg bg-amber-50 text-amber-600">
            <Building2 class="w-5 h-5" />
          </div>
        </div>
        <div class="mt-4">
          <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalCompanies }}</span>
          <span class="text-xs text-amber-600 font-semibold mt-2 inline-flex items-center gap-1 group-hover:underline">
            Quản lý công ty &rarr;
          </span>
        </div>
      </div>

      <!-- Jobs -->
      <div
        class="bg-white border border-slate-200 hover:border-blue-200 rounded-xl p-6 shadow-sm hover:shadow-md transition-all duration-300 cursor-pointer flex flex-col justify-between group"
        @click="$router.push('/admin/jobs')"
      >
        <div class="flex justify-between items-start">
          <span class="text-xs font-bold text-slate-400 uppercase tracking-wider">Tin tuyển dụng</span>
          <div class="p-2 rounded-lg bg-indigo-50 text-indigo-600">
            <Briefcase class="w-5 h-5" />
          </div>
        </div>
        <div class="mt-4">
          <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalJobs }}</span>
          <span class="text-xs text-indigo-600 font-semibold mt-2 inline-flex items-center gap-1 group-hover:underline">
            Quản lý tin tuyển dụng &rarr;
          </span>
        </div>
      </div>

      <!-- Applications -->
      <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm flex flex-col justify-between">
        <div class="flex justify-between items-start">
          <span class="text-xs font-bold text-slate-400 uppercase tracking-wider">Hồ sơ ứng tuyển</span>
          <div class="p-2 rounded-lg bg-emerald-50 text-emerald-600">
            <FileText class="w-5 h-5" />
          </div>
        </div>
        <div class="mt-4">
          <span class="block text-3xl font-extrabold text-slate-800 leading-none">{{ stats.totalApplications }}</span>
          <span class="text-xs text-slate-400 font-medium mt-2 block">CV ứng viên đã nộp</span>
        </div>
      </div>
    </div>

    <!-- Management Portal Navigation -->
    <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm space-y-4">
      <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider">Danh mục quản lý</h2>
      <div class="flex flex-wrap gap-3">
        <BaseButton variant="outline" size="md" @click="$router.push('/admin/users')" class="cursor-pointer">
          <template #icon-left>
            <Users class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
          </template>
          Quản lý người dùng
        </BaseButton>
        <BaseButton variant="outline" size="md" @click="$router.push('/admin/companies')" class="cursor-pointer">
          <template #icon-left>
            <Building2 class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
          </template>
          Quản lý công ty
        </BaseButton>
        <BaseButton variant="outline" size="md" @click="$router.push('/admin/jobs')" class="cursor-pointer">
          <template #icon-left>
            <Briefcase class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
          </template>
          Quản lý tin tuyển dụng
        </BaseButton>
        <BaseButton variant="outline" size="md" @click="$router.push('/admin/skills')" class="cursor-pointer">
          <template #icon-left>
            <Wrench class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
          </template>
          Quản lý kỹ năng
        </BaseButton>
        <BaseButton variant="outline" size="md" @click="$router.push('/admin/audit-logs')" class="cursor-pointer">
          <template #icon-left>
            <History class="w-4.5 h-4.5 mr-1.5 text-slate-500" />
          </template>
          Audit Log hệ thống
        </BaseButton>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { adminApi } from '@/modules/admin/api/adminApi'
import BaseButton from '@/components/BaseButton.vue'
import { ShieldAlert, Users, Building2, Briefcase, FileText, Wrench, History } from 'lucide-vue-next'

const loading = ref(true)
const stats = ref({ totalUsers: 0, totalCompanies: 0, totalJobs: 0, totalApplications: 0 })

onMounted(async () => {
  try {
    const res = await adminApi.getDashboard()
    stats.value = res.data?.data ?? res.data
  } catch (e) { console.error(e) }
  finally { loading.value = false }
})
</script>
