<template>
  <div class="max-w-6xl mx-auto space-y-6 font-sans">
    <!-- Header -->
    <div class="border-b border-slate-200 pb-6">
      <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
        <Briefcase class="w-6 h-6 text-blue-600" />
        <span>Quản lý tin tuyển dụng</span>
      </h1>
      <p class="text-sm text-slate-500 mt-1">Quản lý trạng thái ẩn hiển các tin đăng tuyển trên toàn hệ thống</p>
    </div>

    <!-- Filters Bar -->
    <div class="bg-white border border-slate-200 rounded-xl p-4 shadow-sm flex flex-wrap items-center gap-3">
      <div class="relative flex-grow max-w-sm">
        <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none text-slate-400">
          <Search class="w-4 h-4" />
        </div>
        <input
          v-model="keyword"
          @input="debouncedLoad"
          type="text"
          placeholder="Tìm theo tiêu đề..."
          class="w-full pl-9 pr-4 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <div class="relative min-w-[160px]">
        <select
          v-model="isHidden"
          @change="load"
          class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
        >
          <option value="">Tất cả hiển thị</option>
          <option value="false">Đang hiển thị</option>
          <option value="true">Đã ẩn</option>
        </select>
        <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
          <ChevronDown class="w-4 h-4" />
        </div>
      </div>
    </div>

    <!-- Table -->
    <div class="bg-white border border-slate-200 rounded-xl shadow-sm overflow-hidden">
      <div v-if="loading" class="flex flex-col items-center justify-center py-20 gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải danh sách tin tuyển dụng...</p>
      </div>

      <div v-else-if="!jobs.length" class="py-12">
        <EmptyState
          title="Không tìm thấy tin tuyển dụng"
          description="Chưa có tin đăng tuyển nào khớp với bộ lọc tìm kiếm hiện tại."
          iconType="briefcase"
        />
      </div>

      <div v-else class="overflow-x-auto">
        <table class="w-full border-collapse text-left text-sm text-slate-500">
          <thead class="bg-slate-50 border-b border-slate-200 text-xs font-bold text-slate-700 uppercase tracking-wider">
            <tr>
              <th class="px-6 py-4">Tiêu đề tin</th>
              <th class="px-6 py-4">Doanh nghiệp</th>
              <th class="px-6 py-4">Trạng thái tuyển</th>
              <th class="px-6 py-4">Ẩn / Hiện</th>
              <th class="px-6 py-4">Hạn nộp</th>
              <th class="px-6 py-4 text-right">Thao tác</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100">
            <tr v-for="j in jobs" :key="j.id" class="hover:bg-slate-50/50 transition-colors">
              <td class="px-6 py-4 font-bold text-slate-800 max-w-xs truncate" :title="j.title">
                {{ j.title }}
              </td>
              <td class="px-6 py-4 text-slate-600">{{ j.companyName }}</td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-slate-100 text-slate-700">
                  {{ statusLabel(j.status) }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <BaseBadge :variant="j.isHidden ? 'warning' : 'success'">
                  {{ j.isHidden ? 'Đã ẩn' : 'Hiển thị' }}
                </BaseBadge>
              </td>
              <td class="px-6 py-4 text-xs text-slate-400 whitespace-nowrap">
                {{ formatDate(j.expiredDate) }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-right">
                <div class="flex items-center justify-end gap-1.5">
                  <BaseButton
                    v-if="!j.isHidden"
                    variant="danger"
                    size="sm"
                    @click="act(j.id, 'hide')"
                    :disabled="busy === j.id"
                    class="cursor-pointer"
                  >
                    <template #icon-left>
                      <EyeOff class="w-4 h-4 mr-1.5" />
                    </template>
                    Ẩn tin
                  </BaseButton>
                  <BaseButton
                    v-else
                    variant="primary"
                    size="sm"
                    @click="act(j.id, 'unhide')"
                    :disabled="busy === j.id"
                    class="cursor-pointer bg-emerald-600 hover:bg-emerald-700 border-transparent text-white"
                  >
                    <template #icon-left>
                      <Eye class="w-4 h-4 mr-1.5" />
                    </template>
                    Hiện tin
                  </BaseButton>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Pagination -->
    <Pagination
      v-if="totalPages > 1"
      v-model:currentPage="page"
      :totalPages="totalPages"
      @change="changePage"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { adminApi } from '@/modules/admin/api/adminApi'
import { useToastStore } from '@/stores/toastStore'
import BaseButton from '@/components/BaseButton.vue'
import BaseBadge from '@/components/BaseBadge.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { Briefcase, Search, ChevronDown, Eye, EyeOff } from 'lucide-vue-next'

const jobs = ref<any[]>([])
const loading = ref(true)
const page = ref(1)
const totalPages = ref(1)
const keyword = ref('')
const isHidden = ref('')
const busy = ref<string | null>(null)
const toastStore = useToastStore()

let dt: ReturnType<typeof setTimeout>
function debouncedLoad() { clearTimeout(dt); dt = setTimeout(() => { page.value = 1; load() }, 400) }

async function load() {
  loading.value = true
  try {
    const res = await adminApi.getJobs({ page: page.value, pageSize: 10, keyword: keyword.value || undefined, isHidden: isHidden.value !== '' ? isHidden.value : undefined })
    const data = res.data?.data ?? res.data
    jobs.value = data.items ?? []
    totalPages.value = data.totalPages ?? 1
  } catch (e) { console.error(e) }
  finally { loading.value = false }
}

function changePage(p: number) { page.value = p; load() }

async function act(id: string, action: 'hide' | 'unhide') {
  busy.value = id
  try {
    if (action === 'hide')   await adminApi.hideJob(id)
    if (action === 'unhide') await adminApi.unhideJob(id)
    toastStore.success('Cập nhật trạng thái tin thành công!')
    await load()
  } catch (e: any) {
    toastStore.error(e?.response?.data?.message || 'Lỗi thao tác')
  } finally { busy.value = null }
}

function statusLabel(status: number) {
  return ['Bản nháp', 'Đang tuyển', 'Đã đóng'][status] || 'Không rõ'
}

function formatDate(d: string) { return new Date(d).toLocaleDateString('vi-VN') }
onMounted(load)
</script>
