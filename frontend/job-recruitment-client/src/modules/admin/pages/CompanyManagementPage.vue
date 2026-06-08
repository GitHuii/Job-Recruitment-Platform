<template>
  <div class="max-w-6xl mx-auto space-y-6 font-sans">
    <!-- Header -->
    <div class="border-b border-slate-200 pb-6">
      <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
        <Building2 class="w-6 h-6 text-blue-600" />
        <span>Quản lý doanh nghiệp</span>
      </h1>
      <p class="text-sm text-slate-500 mt-1">Duyệt thông tin, xác minh và cấp quyền hoạt động của doanh nghiệp</p>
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
          placeholder="Tìm theo tên công ty..."
          class="w-full pl-9 pr-4 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <div class="relative min-w-[160px]">
        <select
          v-model="isVerified"
          @change="load"
          class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
        >
          <option value="">Tất cả xác minh</option>
          <option value="true">Đã xác minh</option>
          <option value="false">Chưa xác minh</option>
        </select>
        <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
          <ChevronDown class="w-4 h-4" />
        </div>
      </div>

      <div class="relative min-w-[160px]">
        <select
          v-model="isDisabled"
          @change="load"
          class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
        >
          <option value="">Tất cả trạng thái</option>
          <option value="false">Đang hoạt động</option>
          <option value="true">Đã vô hiệu hóa</option>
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
        <p class="text-sm">Đang tải danh sách công ty...</p>
      </div>

      <div v-else-if="!companies.length" class="py-12">
        <EmptyState
          title="Không tìm thấy công ty"
          description="Doanh nghiệp ứng với điều kiện tìm kiếm hiện tại chưa được tạo."
          iconType="inbox"
        />
      </div>

      <div v-else class="overflow-x-auto">
        <table class="w-full border-collapse text-left text-sm text-slate-500">
          <thead class="bg-slate-50 border-b border-slate-200 text-xs font-bold text-slate-700 uppercase tracking-wider">
            <tr>
              <th class="px-6 py-4">Công ty</th>
              <th class="px-6 py-4">Chủ sở hữu</th>
              <th class="px-6 py-4">Xác minh</th>
              <th class="px-6 py-4">Trạng thái</th>
              <th class="px-6 py-4">Ngày tạo</th>
              <th class="px-6 py-4 text-right">Hành động</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100">
            <tr v-for="c in companies" :key="c.id" class="hover:bg-slate-50/50 transition-colors">
              <td class="px-6 py-4 font-semibold text-slate-800">
                <div class="flex items-center gap-3">
                  <img v-if="c.logoUrl" :src="getFullLogoUrl(c.logoUrl)" class="w-9 h-9 rounded-lg object-cover border border-slate-100" />
                  <div v-else class="w-9 h-9 rounded-lg bg-gradient-to-br from-blue-500 to-indigo-600 flex items-center justify-center text-white text-sm font-bold">
                    {{ c.name.charAt(0).toUpperCase() }}
                  </div>
                  <span>{{ c.name }}</span>
                </div>
              </td>
              <td class="px-6 py-4 text-slate-600">{{ c.ownerName }}</td>
              <td class="px-6 py-4 whitespace-nowrap">
                <BaseBadge :variant="c.isVerified ? 'success' : 'warning'">
                  {{ c.isVerified ? 'Đã xác minh' : 'Chờ xác minh' }}
                </BaseBadge>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <BaseBadge :variant="c.isDisabled ? 'danger' : 'success'">
                  {{ c.isDisabled ? 'Vô hiệu hóa' : 'Đang hoạt động' }}
                </BaseBadge>
              </td>
              <td class="px-6 py-4 text-xs text-slate-400 whitespace-nowrap">
                {{ formatDate(c.createdAt) }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-right">
                <div class="flex items-center justify-end gap-1.5">
                  <BaseButton
                    v-if="!c.isVerified"
                    variant="outline"
                    size="sm"
                    @click="act(c.id, 'verify')"
                    :disabled="busy === c.id"
                    class="cursor-pointer border-emerald-200 hover:border-emerald-300 hover:bg-emerald-50 text-emerald-700"
                  >
                    Xác minh
                  </BaseButton>
                  <BaseButton
                    v-if="!c.isDisabled"
                    variant="danger"
                    size="sm"
                    @click="act(c.id, 'disable')"
                    :disabled="busy === c.id"
                    class="cursor-pointer"
                  >
                    Vô hiệu
                  </BaseButton>
                  <BaseButton
                    v-if="c.isDisabled"
                    variant="primary"
                    size="sm"
                    @click="act(c.id, 'enable')"
                    :disabled="busy === c.id"
                    class="cursor-pointer bg-emerald-600 hover:bg-emerald-700 border-transparent text-white"
                  >
                    Kích hoạt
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
import { Building2, Search, ChevronDown } from 'lucide-vue-next'

const companies = ref<any[]>([])
const loading = ref(true)
const page = ref(1)
const totalPages = ref(1)
const keyword = ref('')
const isVerified = ref('')
const isDisabled = ref('')
const busy = ref<string | null>(null)
const toastStore = useToastStore()

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'
const getFullLogoUrl = (path?: string) => {
  if (!path) return ''
  return path.startsWith('http') ? path : `${BASE_URL}${path.startsWith('/') ? path : '/' + path}`
}

let debounceTimer: ReturnType<typeof setTimeout>
function debouncedLoad() {
  clearTimeout(debounceTimer)
  debounceTimer = setTimeout(() => { page.value = 1; load() }, 400)
}

async function load() {
  loading.value = true
  try {
    const res = await adminApi.getCompanies({
      page: page.value, pageSize: 10,
      keyword: keyword.value || undefined,
      isVerified: isVerified.value !== '' ? isVerified.value : undefined,
      isDisabled: isDisabled.value !== '' ? isDisabled.value : undefined,
    })
    const data = res.data?.data ?? res.data
    companies.value = data.items ?? []
    totalPages.value = data.totalPages ?? 1
  } catch (e) { console.error(e) }
  finally { loading.value = false }
}

function changePage(p: number) { page.value = p; load() }

async function act(id: string, action: 'verify' | 'disable' | 'enable') {
  busy.value = id
  try {
    if (action === 'verify')  await adminApi.verifyCompany(id)
    if (action === 'disable') await adminApi.disableCompany(id)
    if (action === 'enable')  await adminApi.enableCompany(id)
    toastStore.success('Thực hiện hành động thành công!')
    await load()
  } catch (e: any) {
    toastStore.error(e?.response?.data?.message || 'Có lỗi xảy ra')
  } finally { busy.value = null }
}

function formatDate(d: string) { return new Date(d).toLocaleDateString('vi-VN') }

onMounted(load)
</script>
