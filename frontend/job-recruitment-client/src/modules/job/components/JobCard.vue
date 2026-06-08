<template>
  <router-link :to="`/jobs/${job.id}`" class="block group relative bg-white border border-slate-200 rounded-xl p-5 hover:-translate-y-1 hover:shadow-md hover:border-blue-200 transition-all duration-300 cursor-pointer">
    <div class="flex items-start gap-4">
      <!-- Company Logo -->
      <div class="w-12 h-12 rounded-lg border border-slate-100 overflow-hidden flex-shrink-0 bg-slate-50 flex items-center justify-center">
        <img v-if="job.companyLogoUrl" :src="fullLogoUrl" :alt="job.companyName" class="w-full h-full object-cover" />
        <div v-else class="w-full h-full bg-gradient-to-br from-blue-500 to-indigo-600 flex items-center justify-center text-white text-base font-bold">
          {{ job.companyName.charAt(0).toUpperCase() }}
        </div>
      </div>

      <!-- Job Info -->
      <div class="flex-grow min-w-0">
        <div class="flex items-center gap-1.5 flex-wrap">
          <span class="text-xs font-semibold text-slate-600 hover:text-blue-600 truncate max-w-[180px]">
            {{ job.companyName }}
          </span>
          <span v-if="job.isCompanyVerified" class="inline-flex items-center text-blue-600" title="Đã xác minh">
            <CheckCircle2 class="w-3.5 h-3.5 fill-blue-50" />
          </span>
        </div>

        <h3 class="text-sm font-bold text-slate-800 group-hover:text-blue-600 transition-colors mt-0.5 line-clamp-2 leading-snug">
          {{ job.title }}
        </h3>

        <!-- Meta info (Location) -->
        <div class="flex items-center gap-1 text-xs text-slate-400 mt-1.5">
          <MapPin class="w-3.5 h-3.5" />
          <span class="truncate">{{ job.location || 'Toàn quốc' }}</span>
        </div>
      </div>

      <!-- Save Button -->
      <button
        v-if="authStore.isAuthenticated && authStore.role === 'Candidate'"
        class="text-slate-400 hover:text-amber-500 p-1.5 rounded-lg hover:bg-slate-50 transition-all cursor-pointer flex-shrink-0"
        :class="{ 'text-amber-500 bg-amber-50/50': isFav }"
        @click.prevent="toggleFavorite"
        :title="isFav ? 'Bỏ lưu việc làm' : 'Lưu việc làm'"
      >
        <Bookmark class="w-4 h-4" :class="{ 'fill-amber-500': isFav }" />
      </button>
    </div>

    <!-- Tags -->
    <div class="flex flex-wrap gap-1.5 mt-4">
      <span class="inline-flex items-center gap-1 text-xs px-2.5 py-1 rounded-full bg-emerald-50 text-emerald-700 font-semibold border border-emerald-100/50">
        <CircleDollarSign class="w-3.5 h-3.5" />
        {{ formatSalary(job.salaryMin, job.salaryMax) }}
      </span>
      <span class="inline-flex items-center gap-1 text-xs px-2.5 py-1 rounded-full bg-blue-50 text-blue-700 font-semibold border border-blue-100/50">
        <GraduationCap class="w-3.5 h-3.5" />
        {{ job.experienceYear }} năm KN
      </span>
      <span v-if="job.quantity" class="inline-flex items-center gap-1 text-xs px-2.5 py-1 rounded-full bg-slate-100 text-slate-700 font-medium">
        <Users class="w-3.5 h-3.5" />
        {{ job.quantity }} chỉ tiêu
      </span>
    </div>

    <!-- Skills -->
    <div class="flex flex-wrap gap-1 mt-3.5" v-if="job.skills?.length">
      <span v-for="skill in job.skills.slice(0, 3)" :key="skill.id" class="text-[10px] font-semibold tracking-wide uppercase px-2 py-0.5 rounded bg-slate-100 text-slate-600 border border-slate-200/50">
        {{ skill.name }}
      </span>
      <span v-if="job.skills.length > 3" class="text-[10px] font-bold px-2 py-0.5 rounded bg-slate-50 text-slate-400">
        +{{ job.skills.length - 3 }}
      </span>
    </div>

    <!-- Footer -->
    <div class="flex justify-between items-center mt-5 pt-3.5 border-t border-slate-100 text-xs text-slate-400">
      <span class="flex items-center gap-1">
        <Calendar class="w-3.5 h-3.5" />
        Hạn nộp: {{ formatDate(job.expiredDate) }}
      </span>
      <span class="flex items-center gap-1">
        <Eye class="w-3.5 h-3.5" />
        {{ job.viewCount }} lượt xem
      </span>
    </div>
  </router-link>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import type { JobResponse } from '../types/Job'
import { useAuthStore } from '@/stores/authStore'
import { favoriteApi } from '@/modules/favorite/api/favoriteApi'
import { CheckCircle2, MapPin, Bookmark, CircleDollarSign, GraduationCap, Users, Calendar, Eye } from 'lucide-vue-next'

const props = defineProps<{ job: JobResponse }>()
const authStore = useAuthStore()

const isFav = ref(props.job.isFavorite ?? false)

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'

const fullLogoUrl = props.job.companyLogoUrl?.startsWith('http')
  ? props.job.companyLogoUrl
  : `${BASE_URL}/${props.job.companyLogoUrl}`

async function toggleFavorite() {
  try {
    if (isFav.value) {
      await favoriteApi.remove(props.job.id)
      isFav.value = false
    } else {
      await favoriteApi.add(props.job.id)
      isFav.value = true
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
</script>
