<template>
  <div class="job-list-page bg-slate-50 min-h-screen">
    <!-- Hero Section -->
    <section class="relative bg-slate-900 overflow-hidden py-16 md:py-24 text-center">
      <!-- Decorative blurry background elements -->
      <div class="absolute inset-0 pointer-events-none overflow-hidden">
        <div class="absolute -top-40 -right-40 w-96 h-96 bg-blue-600 rounded-full opacity-20 blur-3xl"></div>
        <div class="absolute -bottom-40 -left-40 w-96 h-96 bg-indigo-600 rounded-full opacity-20 blur-3xl"></div>
      </div>

      <div class="relative max-w-4xl mx-auto px-4">
        <h1 class="text-3xl md:text-5xl font-extrabold text-white leading-tight tracking-tight mb-4">
          Khám phá <span class="bg-gradient-to-r from-blue-400 to-indigo-400 bg-clip-text text-transparent">hàng ngàn cơ hội</span><br/>việc làm hấp dẫn
        </h1>
        <p class="text-base md:text-lg text-slate-300 max-w-2xl mx-auto mb-8 leading-relaxed">
          Tìm công việc phù hợp với kỹ năng và nguyện vọng của bạn. Bắt đầu xây dựng tương lai ngay hôm nay.
        </p>

        <!-- Quick Search Box -->
        <div class="max-w-lg mx-auto flex gap-2 mb-10">
          <div class="relative flex-grow">
            <div class="absolute inset-y-0 left-0 pl-3.5 flex items-center pointer-events-none text-slate-400">
              <Search class="w-5 h-5" />
            </div>
            <input
              v-model="quickKeyword"
              type="text"
              placeholder="Nhập tên công việc, kỹ năng..."
              @keyup.enter="onQuickSearch"
              class="w-full pl-11 pr-4 py-3 bg-white/10 border border-white/20 rounded-xl text-white placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500/50 focus:border-blue-500 transition-all text-sm backdrop-blur-md"
            />
          </div>
          <BaseButton variant="primary" size="lg" @click="onQuickSearch" class="shadow-lg shadow-blue-500/25 hover:shadow-blue-500/35 cursor-pointer">
            <template #icon-left>
              <Search class="w-4.5 h-4.5 mr-1.5" />
            </template>
            Tìm ngay
          </BaseButton>
        </div>

        <!-- Stats Counter -->
        <div class="flex items-center justify-center gap-8 text-white max-w-md mx-auto border-t border-white/10 pt-8">
          <div class="text-center">
            <span class="block text-2xl md:text-3xl font-extrabold text-blue-400">{{ pagination.totalItems }}</span>
            <span class="text-xs text-slate-400 font-medium">Việc làm đang tuyển</span>
          </div>
          <div class="w-px h-8 bg-white/10"></div>
          <div class="text-center">
            <span class="block text-2xl md:text-3xl font-extrabold text-blue-400">500+</span>
            <span class="text-xs text-slate-400 font-medium">Công ty công nghệ</span>
          </div>
          <div class="w-px h-8 bg-white/10"></div>
          <div class="text-center">
            <span class="block text-2xl md:text-3xl font-extrabold text-blue-400">10K+</span>
            <span class="text-xs text-slate-400 font-medium">Ứng viên kết nối</span>
          </div>
        </div>
      </div>
    </section>

    <!-- Main Section -->
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
      <!-- Filter Sidebar/Header -->
      <JobFilter :currentFilters="filters" @filter-change="onFilterChange" />

      <!-- Results Header -->
      <div class="flex justify-between items-center mb-6">
        <h2 class="text-lg font-bold text-slate-800 flex items-center gap-2">
          <Briefcase class="w-5 h-5 text-blue-600" />
          <span>Kết quả tìm kiếm</span>
          <span v-if="!loading" class="bg-blue-50 text-blue-700 text-xs font-semibold px-2.5 py-0.5 rounded-full ml-1 border border-blue-100">
            {{ pagination.totalItems }} việc làm
          </span>
        </h2>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
        <div v-for="n in 6" :key="n" class="bg-white border border-slate-200 rounded-xl p-5 h-56 flex flex-col justify-between">
          <div class="space-y-3">
            <div class="flex items-center gap-3">
              <div class="w-12 h-12 bg-slate-100 rounded-lg animate-pulse"></div>
              <div class="space-y-2 flex-1">
                <div class="h-3 bg-slate-100 rounded-full w-24 animate-pulse"></div>
                <div class="h-4 bg-slate-100 rounded-full w-3/4 animate-pulse"></div>
              </div>
            </div>
            <div class="h-3 bg-slate-100 rounded-full w-full animate-pulse"></div>
            <div class="h-3 bg-slate-100 rounded-full w-5/6 animate-pulse"></div>
          </div>
          <div class="flex justify-between items-center border-t border-slate-50 pt-3">
            <div class="h-3 bg-slate-100 rounded-full w-24 animate-pulse"></div>
            <div class="h-3 bg-slate-100 rounded-full w-16 animate-pulse"></div>
          </div>
        </div>
      </div>

      <!-- Error State -->
      <div v-else-if="error" class="py-12 text-center">
        <EmptyState
          title="Đã xảy ra lỗi khi tải việc làm"
          :description="error"
          iconType="file"
        >
          <BaseButton variant="outline" size="sm" @click="search" class="mt-4 cursor-pointer">
            Thử lại
          </BaseButton>
        </EmptyState>
      </div>

      <!-- Empty State -->
      <div v-else-if="jobs.length === 0" class="py-12">
        <EmptyState
          title="Không tìm thấy việc làm phù hợp"
          description="Hãy thử thay đổi từ khóa hoặc xóa bớt bộ lọc để tìm kiếm nhiều cơ hội hơn."
          iconType="search"
        />
      </div>

      <!-- Job Cards Grid -->
      <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
        <JobCard v-for="job in jobs" :key="job.id" :job="job" />
      </div>

      <!-- Pagination component -->
      <Pagination
        v-if="pagination.totalPages > 1"
        v-model:currentPage="pagination.page"
        :totalPages="pagination.totalPages"
        @change="changePage"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import JobCard from '../components/JobCard.vue'
import JobFilter from '../components/JobFilter.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import BaseButton from '@/components/BaseButton.vue'
import { useJobSearch } from '../composables/useJobSearch'
import type { JobSearchRequest } from '../types/Job'
import { Search, Briefcase } from 'lucide-vue-next'

const { jobs, loading, error, filters, pagination, search, updateFilter, changePage } = useJobSearch()

const quickKeyword = ref(filters.value.keyword || '')

function onQuickSearch() {
  updateFilter({ keyword: quickKeyword.value })
}

function onFilterChange(newFilters: JobSearchRequest) {
  updateFilter(newFilters)
  quickKeyword.value = newFilters.keyword || ''
}

onMounted(() => search())
</script>
