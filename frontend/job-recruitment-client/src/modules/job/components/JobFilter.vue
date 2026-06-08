<template>
  <div class="bg-white border border-slate-200 rounded-xl p-5 shadow-sm mb-6">
    <div class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4 mb-4">
      <!-- Keyword -->
      <div class="sm:col-span-2 md:col-span-3 lg:col-span-2">
        <label class="block text-xs font-bold text-slate-500 uppercase tracking-wider mb-1.5">Từ khóa</label>
        <div class="relative">
          <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none text-slate-400">
            <Search class="w-4 h-4" />
          </div>
          <input
            v-model="localFilters.keyword"
            type="text"
            placeholder="Tìm kiếm theo tên, mô tả..."
            @keyup.enter="apply"
            class="w-full pl-10 pr-3.5 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
          />
        </div>
      </div>

      <!-- Location -->
      <div>
        <label class="block text-xs font-bold text-slate-500 uppercase tracking-wider mb-1.5">Địa điểm</label>
        <div class="relative">
          <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none text-slate-400">
            <MapPin class="w-4 h-4" />
          </div>
          <input
            v-model="localFilters.location"
            type="text"
            placeholder="Hà Nội, TP.HCM..."
            @keyup.enter="apply"
            class="w-full pl-10 pr-3.5 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
          />
        </div>
      </div>

      <!-- Skill -->
      <div>
        <label class="block text-xs font-bold text-slate-500 uppercase tracking-wider mb-1.5">Kỹ năng</label>
        <div class="relative">
          <select
            v-model="localFilters.skillId"
            class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
          >
            <option :value="undefined">-- Tất cả kỹ năng --</option>
            <option v-for="skill in skills" :key="skill.id" :value="skill.id">
              {{ skill.name }}
            </option>
          </select>
          <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
            <ChevronDown class="w-4 h-4" />
          </div>
        </div>
      </div>

      <!-- Salary Min -->
      <div>
        <label class="block text-xs font-bold text-slate-500 uppercase tracking-wider mb-1.5">Lương tối thiểu</label>
        <input
          v-model.number="localFilters.salaryMin"
          type="number"
          placeholder="VD: 5000000"
          min="0"
          class="w-full px-3.5 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <!-- Salary Max -->
      <div>
        <label class="block text-xs font-bold text-slate-500 uppercase tracking-wider mb-1.5">Lương tối đa</label>
        <input
          v-model.number="localFilters.salaryMax"
          type="number"
          placeholder="VD: 30000000"
          min="0"
          class="w-full px-3.5 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <!-- Experience -->
      <div>
        <label class="block text-xs font-bold text-slate-500 uppercase tracking-wider mb-1.5">Kinh nghiệm (năm)</label>
        <input
          v-model.number="localFilters.experienceYear"
          type="number"
          placeholder="0, 1, 2, 3..."
          min="0"
          class="w-full px-3.5 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <!-- Sort -->
      <div>
        <label class="block text-xs font-bold text-slate-500 uppercase tracking-wider mb-1.5">Sắp xếp</label>
        <div class="relative">
          <select
            v-model="localFilters.sort"
            class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
          >
            <option value="newest">Mới nhất</option>
            <option value="salary_desc">Lương cao nhất</option>
            <option value="salary_asc">Lương thấp nhất</option>
            <option value="most_viewed">Xem nhiều nhất</option>
          </select>
          <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
            <ChevronDown class="w-4 h-4" />
          </div>
        </div>
      </div>
    </div>

    <!-- Actions -->
    <div class="flex items-center justify-end gap-3 pt-3 border-t border-slate-100">
      <BaseButton variant="outline" size="sm" @click="reset" class="cursor-pointer">
        <template #icon-left>
          <RotateCcw class="w-4 h-4 mr-1.5" />
        </template>
        Xóa bộ lọc
      </BaseButton>
      <BaseButton variant="primary" size="sm" @click="apply" class="cursor-pointer">
        <template #icon-left>
          <Search class="w-4 h-4 mr-1.5" />
        </template>
        Tìm kiếm
      </BaseButton>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import type { JobSearchRequest } from '../types/Job'
import { skillApi } from '@/modules/profile/api/skillApi'
import BaseButton from '@/components/BaseButton.vue'
import { Search, MapPin, ChevronDown, RotateCcw } from 'lucide-vue-next'

interface SkillItem { id: number; name: string }

const props = defineProps<{ currentFilters: JobSearchRequest }>()
const emit = defineEmits<{ (e: 'filter-change', filters: JobSearchRequest): void }>()

const skills = ref<SkillItem[]>([])
const localFilters = ref<JobSearchRequest>({ ...props.currentFilters })

onMounted(async () => {
  try {
    const res = await skillApi.getAll()
    skills.value = res.data.data || []
  } catch {}
})

function apply() {
  emit('filter-change', { ...localFilters.value })
}

function reset() {
  localFilters.value = { sort: 'newest' }
  emit('filter-change', { sort: 'newest' })
}
</script>
