<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-3xl mx-auto space-y-6">
      <!-- Header -->
      <div class="border-b border-slate-200 pb-6 flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
            <Bell class="w-6 h-6 text-blue-600" />
            <span>Thông báo của bạn</span>
          </h1>
          <p class="text-sm text-slate-500 mt-1">Xem và quản lý các thông báo từ hệ thống tuyển dụng</p>
        </div>
      </div>

      <div class="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 border-b border-slate-200 pb-1">
        <!-- Filter Tabs -->
        <div class="flex gap-2">
          <button
            @click="changeFilter('all')"
            class="px-4 py-2.5 text-sm font-semibold border-b-2 -mb-px transition-all cursor-pointer"
            :class="[
              activeFilter === 'all'
                ? 'border-blue-600 text-blue-600 font-bold'
                : 'border-transparent text-slate-500 hover:text-slate-800'
            ]"
          >
            Tất cả
          </button>
          <button
            @click="changeFilter('unread')"
            class="px-4 py-2.5 text-sm font-semibold border-b-2 -mb-px transition-all cursor-pointer"
            :class="[
              activeFilter === 'unread'
                ? 'border-blue-600 text-blue-600 font-bold'
                : 'border-transparent text-slate-500 hover:text-slate-800'
            ]"
          >
            Chưa đọc
          </button>
        </div>

        <!-- Mark all as read button -->
        <BaseButton
          v-if="notifStore.unreadCount > 0"
          variant="outline"
          size="sm"
          @click="notifStore.markAllAsRead"
          class="cursor-pointer"
        >
          <template #icon-left>
            <CheckCheck class="w-4 h-4 mr-1.5" />
          </template>
          Đánh dấu tất cả đã đọc
        </BaseButton>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="flex flex-col items-center justify-center py-20 gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải thông báo...</p>
      </div>

      <!-- Empty state -->
      <div v-else-if="notifications.length === 0" class="py-12">
        <EmptyState
          title="Không có thông báo nào"
          :description="activeFilter === 'unread' ? 'Hộp thư của bạn không có thông báo chưa đọc nào.' : 'Hiện tại bạn chưa nhận được thông báo nào.'"
          iconType="inbox"
        />
      </div>

      <!-- Notifications List -->
      <div v-else class="space-y-3">
        <div
          v-for="item in notifications"
          :key="item.id"
          class="bg-white border border-slate-200 rounded-xl p-5 shadow-sm hover:shadow-md transition-all duration-200 cursor-pointer flex gap-4 relative overflow-hidden"
          :class="[!item.isRead ? 'border-l-4 border-l-blue-600 bg-blue-50/10' : '']"
          @click="handleNotifClick(item)"
        >
          <div class="p-2 rounded-lg bg-slate-100 text-slate-500 flex-shrink-0 self-start">
            <Bell class="w-5 h-5" :class="[!item.isRead ? 'text-blue-600 fill-blue-50' : '']" />
          </div>
          <div class="flex-grow space-y-1">
            <h4 class="text-sm font-bold text-slate-800" :class="[!item.isRead ? 'font-extrabold text-blue-900' : '']">
              {{ item.title }}
            </h4>
            <p class="text-xs text-slate-600 leading-relaxed">{{ item.content }}</p>
            <span class="text-[10px] text-slate-400 block pt-1 font-medium">{{ formatDate(item.createdAt) }}</span>
          </div>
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
import { notificationApi, type NotificationResponse } from '../api/notificationApi'
import { useNotificationStore } from '@/stores/notificationStore'
import BaseButton from '@/components/BaseButton.vue'
import Pagination from '@/components/Pagination.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { Bell, CheckCheck } from 'lucide-vue-next'

const notifStore = useNotificationStore()
const notifications = ref<NotificationResponse[]>([])
const loading = ref(true)
const activeFilter = ref<'all' | 'unread'>('all')
const currentPage = ref(1)
const totalPages = ref(1)
const pageSize = 8

onMounted(async () => {
  await fetchNotifications()
})

async function fetchNotifications() {
  loading.value = true
  try {
    const isReadParam = activeFilter.value === 'unread' ? false : undefined
    const res = await notificationApi.getMyNotifications(currentPage.value, pageSize, isReadParam)
    if (res.data.success) {
      notifications.value = res.data.data.items
      totalPages.value = res.data.data.totalPages
    }
    // Update store badge count
    await notifStore.fetchNotifications()
  } catch (err) {
    console.error('Failed to fetch notifications:', err)
  } finally {
    loading.value = false
  }
}

async function handleNotifClick(item: NotificationResponse) {
  if (!item.isRead) {
    await notifStore.markAsRead(item.id)
    item.isRead = true
  }
}

function formatDate(dateStr: string): string {
  return new Date(dateStr).toLocaleString('vi-VN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

async function changeFilter(filter: 'all' | 'unread') {
  activeFilter.value = filter
  currentPage.value = 1
  await fetchNotifications()
}

async function changePage(page: number) {
  currentPage.value = page
  await fetchNotifications()
}
</script>
