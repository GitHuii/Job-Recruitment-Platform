<template>
  <div class="max-w-6xl mx-auto space-y-6 font-sans">
    <!-- Header -->
    <div class="border-b border-slate-200 pb-6">
      <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
        <UserCog class="w-6 h-6 text-blue-600" />
        <span>Quản lý người dùng</span>
      </h1>
      <p class="text-sm text-slate-500 mt-1">Xem danh sách, phân quyền và khóa/mở khóa tài khoản người dùng</p>
    </div>

    <!-- Filters Bar -->
    <div class="bg-white border border-slate-200 rounded-xl p-4 shadow-sm flex flex-wrap items-center gap-3">
      <!-- Search -->
      <div class="relative flex-grow max-w-sm">
        <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none text-slate-400">
          <Search class="w-4 h-4" />
        </div>
        <input
          v-model="keyword"
          @input="debouncedLoad"
          type="text"
          placeholder="Tìm theo email, họ tên..."
          class="w-full pl-9 pr-4 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
        />
      </div>

      <!-- Role Filter -->
      <div class="relative min-w-[160px]">
        <select
          v-model="roleFilter"
          @change="load"
          class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
        >
          <option value="">Tất cả vai trò</option>
          <option value="Admin">Admin</option>
          <option value="Employer">Employer</option>
          <option value="Candidate">Candidate</option>
        </select>
        <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
          <ChevronDown class="w-4 h-4" />
        </div>
      </div>

      <!-- Status Filter -->
      <div class="relative min-w-[160px]">
        <select
          v-model="activeFilter"
          @change="load"
          class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
        >
          <option value="">Tất cả trạng thái</option>
          <option value="true">Hoạt động</option>
          <option value="false">Đã khóa</option>
        </select>
        <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
          <ChevronDown class="w-4 h-4" />
        </div>
      </div>
    </div>

    <!-- Table Card -->
    <div class="bg-white border border-slate-200 rounded-xl shadow-sm overflow-hidden">
      <div v-if="loading" class="flex flex-col items-center justify-center py-20 gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải danh sách người dùng...</p>
      </div>

      <div v-else-if="!users.length" class="py-12">
        <EmptyState
          title="Không tìm thấy người dùng"
          description="Người dùng ứng với điều kiện tìm kiếm hiện tại không tồn tại."
          iconType="inbox"
        />
      </div>

      <div v-else class="overflow-x-auto">
        <table class="w-full border-collapse text-left text-sm text-slate-500">
          <thead class="bg-slate-50 border-b border-slate-200 text-xs font-bold text-slate-700 uppercase tracking-wider">
            <tr>
              <th class="px-6 py-4">Email</th>
              <th class="px-6 py-4">Họ tên</th>
              <th class="px-6 py-4">Vai trò</th>
              <th class="px-6 py-4">Trạng thái</th>
              <th class="px-6 py-4">Ngày tạo</th>
              <th class="px-6 py-4 text-right">Hành động</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100">
            <tr v-for="user in users" :key="user.id" class="hover:bg-slate-50/50 transition-colors">
              <td class="px-6 py-4 text-slate-800 font-medium">{{ user.email }}</td>
              <td class="px-6 py-4 text-slate-600">{{ user.fullName }}</td>
              <td class="px-6 py-4 whitespace-nowrap">
                <BaseBadge variant="primary">{{ user.roleName }}</BaseBadge>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <BaseBadge :variant="user.isActive ? 'success' : 'danger'" class="flex items-center gap-1.5 w-fit">
                  <span class="w-1.5 h-1.5 rounded-full" :class="user.isActive ? 'bg-emerald-500' : 'bg-rose-500'"></span>
                  <span>{{ user.isActive ? 'Hoạt động' : 'Đã khóa' }}</span>
                </BaseBadge>
              </td>
              <td class="px-6 py-4 text-xs text-slate-400 whitespace-nowrap">
                {{ formatDate(user.createdAt) }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-right">
                <div class="flex items-center justify-end gap-1.5">
                  <BaseButton
                    v-if="user.isActive"
                    variant="danger"
                    size="sm"
                    @click="confirmAction(user, 'lock')"
                    :disabled="actionLoading === user.id"
                    class="cursor-pointer flex items-center gap-1"
                  >
                    <Lock class="w-3 h-3" />
                    Khóa
                  </BaseButton>
                  <BaseButton
                    v-else
                    variant="primary"
                    size="sm"
                    @click="confirmAction(user, 'unlock')"
                    :disabled="actionLoading === user.id"
                    class="cursor-pointer bg-emerald-600 hover:bg-emerald-700 border-transparent text-white flex items-center gap-1"
                  >
                    <Unlock class="w-3 h-3" />
                    Mở khóa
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

    <!-- Confirm Modal -->
    <BaseModal
      v-model="showConfirmModal"
      :title="confirmType === 'lock' ? 'Xác nhận khóa tài khoản' : 'Xác nhận mở khóa tài khoản'"
    >
      <div class="space-y-4">
        <div class="flex items-start gap-3">
          <div class="p-2 rounded-full flex-shrink-0" :class="confirmType === 'lock' ? 'bg-rose-50 text-rose-600' : 'bg-emerald-50 text-emerald-600'">
            <Lock v-if="confirmType === 'lock'" class="w-6 h-6" />
            <Unlock v-else class="w-6 h-6" />
          </div>
          <div>
            <p class="text-sm text-slate-500">
              Bạn có chắc chắn muốn {{ confirmType === 'lock' ? 'khóa' : 'mở khóa' }} tài khoản của người dùng
              <strong class="text-slate-700 font-semibold">{{ confirmUser?.email }}</strong>?
            </p>
          </div>
        </div>

        <div v-if="confirmType === 'lock'" class="flex items-center gap-2 p-3 bg-amber-50 border border-amber-200 rounded-lg text-amber-800 text-xs">
          <AlertTriangle class="w-4 h-4 flex-shrink-0" />
          <span>Người dùng này sẽ bị đăng xuất ngay lập tức khỏi hệ thống.</span>
        </div>

        <div class="flex justify-end gap-2 pt-2">
          <BaseButton variant="outline" @click="showConfirmModal = false">Hủy bỏ</BaseButton>
          <BaseButton
            :variant="confirmType === 'lock' ? 'danger' : 'primary'"
            @click="doAction"
            :class="confirmType === 'unlock' ? 'bg-emerald-600 hover:bg-emerald-700 border-transparent text-white' : ''"
          >
            Xác nhận
          </BaseButton>
        </div>
      </div>
    </BaseModal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { adminApi } from '@/modules/admin/api/adminApi'
import { useToastStore } from '@/stores/toastStore'
import BaseButton from '@/components/BaseButton.vue'
import BaseBadge from '@/components/BaseBadge.vue'
import BaseModal from '@/components/BaseModal.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { UserCog, Search, Lock, Unlock, AlertTriangle, ChevronDown } from 'lucide-vue-next'

const users = ref<any[]>([])
const loading = ref(true)
const page = ref(1)
const totalPages = ref(1)
const keyword = ref('')
const roleFilter = ref('')
const activeFilter = ref('')
const actionLoading = ref<string | null>(null)
const confirmUser = ref<any>(null)
const confirmType = ref<'lock' | 'unlock'>('lock')
const showConfirmModal = ref(false)
const toastStore = useToastStore()

let debounceTimer: ReturnType<typeof setTimeout>
function debouncedLoad() {
  clearTimeout(debounceTimer)
  debounceTimer = setTimeout(() => { page.value = 1; load() }, 400)
}

async function load() {
  loading.value = true
  try {
    const res = await adminApi.getUsers({
      page: page.value, pageSize: 10,
      keyword: keyword.value || undefined,
      role: roleFilter.value || undefined,
      isActive: activeFilter.value !== '' ? activeFilter.value : undefined,
    })
    const data = res.data?.data ?? res.data
    users.value = data.items ?? []
    totalPages.value = data.totalPages ?? 1
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
}

function changePage(p: number) {
  page.value = p
  load()
}

function confirmAction(user: any, type: 'lock' | 'unlock') {
  confirmUser.value = user
  confirmType.value = type
  showConfirmModal.value = true
}

async function doAction() {
  const user = confirmUser.value
  if (!user) return
  actionLoading.value = user.id
  showConfirmModal.value = false
  try {
    if (confirmType.value === 'lock') {
      await adminApi.lockUser(user.id)
      toastStore.success('Đã khóa tài khoản thành công')
    } else {
      await adminApi.unlockUser(user.id)
      toastStore.success('Đã mở khóa tài khoản thành công')
    }
    await load()
  } catch (e: any) {
    toastStore.error(e?.response?.data?.message || 'Có lỗi xảy ra')
  } finally {
    actionLoading.value = null
    confirmUser.value = null
  }
}

function formatDate(d: string) {
  return new Date(d).toLocaleDateString('vi-VN')
}

onMounted(load)
</script>
