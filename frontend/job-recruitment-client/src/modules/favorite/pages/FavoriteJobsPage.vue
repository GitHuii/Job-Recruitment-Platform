<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-6xl mx-auto space-y-6">
      <!-- Header -->
      <div class="border-b border-slate-200 pb-6">
        <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
          <Bookmark class="w-6 h-6 text-blue-600 fill-blue-50" />
          <span>Việc làm đã lưu</span>
        </h1>
        <p class="text-sm text-slate-500 mt-1">Xem lại và ứng tuyển các cơ hội việc làm bạn đã quan tâm</p>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="flex flex-col items-center justify-center py-20 gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải danh sách việc làm đã lưu...</p>
      </div>

      <!-- Empty State -->
      <div v-else-if="favoriteJobs.length === 0" class="py-12">
        <EmptyState
          title="Chưa lưu việc làm nào"
          description="Hãy lưu lại các công việc phù hợp khi tìm kiếm để dễ dàng theo dõi và ứng tuyển sau."
          iconType="briefcase"
        >
          <BaseButton variant="primary" size="sm" @click="$router.push('/')" class="mt-4 cursor-pointer">
            Tìm việc ngay
          </BaseButton>
        </EmptyState>
      </div>

      <!-- List -->
      <div v-else class="space-y-6">
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          <!-- Inject isFavorite = true directly -->
          <JobCard
            v-for="job in favoriteJobs"
            :key="job.id"
            :job="{ ...job, isFavorite: true }"
          />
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
import { favoriteApi } from '../api/favoriteApi'
import type { JobResponse } from '@/modules/job/types/Job'
import JobCard from '@/modules/job/components/JobCard.vue'
import BaseButton from '@/components/BaseButton.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { Bookmark } from 'lucide-vue-next'

const favoriteJobs = ref<JobResponse[]>([])
const loading = ref(true)
const currentPage = ref(1)
const totalPages = ref(1)
const pageSize = 6

onMounted(async () => {
  await fetchFavoriteJobs()
})

async function fetchFavoriteJobs() {
  loading.value = true
  try {
    const res = await favoriteApi.getMyFavorites(currentPage.value, pageSize)
    if (res.data.success) {
      favoriteJobs.value = res.data.data.items
      totalPages.value = res.data.data.totalPages
    }
  } catch (err) {
    console.error('Failed to load favorite jobs:', err)
  } finally {
    loading.value = false
  }
}

async function changePage(page: number) {
  currentPage.value = page
  await fetchFavoriteJobs()
}
</script>
