<template>
  <div class="notification-dropdown-container" v-click-outside="closeDropdown">
    <!-- Bell Icon with Badge -->
    <button class="bell-btn" @click="toggleDropdown" title="Thông báo">
      <Bell class="w-5 h-5" />
      <span v-if="notifStore.unreadCount > 0" class="badge">
        {{ notifStore.unreadCount > 9 ? '9+' : notifStore.unreadCount }}
      </span>
    </button>

    <!-- Dropdown Panel -->
    <div v-if="isOpen" class="dropdown-panel">
      <div class="dropdown-header">
        <h4>Thông báo</h4>
        <button
          v-if="notifStore.unreadCount > 0"
          class="btn-read-all"
          @click="notifStore.markAllAsRead"
        >
          Đọc tất cả
        </button>
      </div>

      <div class="dropdown-body">
        <div v-if="notifStore.loading && notifStore.notifications.length === 0" class="loading-state">
          Đang tải...
        </div>
        <div v-else-if="notifStore.notifications.length === 0" class="empty-state">
          Không có thông báo nào
        </div>
        <div v-else class="notif-items">
          <div
            v-for="item in notifStore.notifications.slice(0, 5)"
            :key="item.id"
            class="notif-item"
            :class="{ 'notif-item--unread': !item.isRead }"
            @click="handleNotifClick(item)"
          >
            <div class="notif-item__dot" v-if="!item.isRead"></div>
            <div class="notif-item__text">
              <p class="notif-title">{{ item.title }}</p>
              <p class="notif-content">{{ item.content }}</p>
              <span class="notif-time">{{ formatTime(item.createdAt) }}</span>
            </div>
          </div>
        </div>
      </div>

      <div class="dropdown-footer">
        <router-link to="/notifications" class="view-all-link" @click="closeDropdown">
          <span>Xem tất cả thông báo</span>
          <ArrowRight class="w-3.5 h-3.5 ml-1" />
        </router-link>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useNotificationStore } from '@/stores/notificationStore'
import { useAuthStore } from '@/stores/authStore'
import { Bell, ArrowRight } from 'lucide-vue-next'

const notifStore = useNotificationStore()
const authStore = useAuthStore()
const isOpen = ref(false)
let pollInterval: any = null

onMounted(() => {
  if (authStore.isAuthenticated) {
    notifStore.fetchNotifications()
    // Poll notifications every 30 seconds
    pollInterval = setInterval(() => {
      notifStore.fetchNotifications()
    }, 30000)
  }
})

onUnmounted(() => {
  if (pollInterval) clearInterval(pollInterval)
})

function toggleDropdown() {
  isOpen.value = !isOpen.value
  if (isOpen.value) {
    notifStore.fetchNotifications()
  }
}

function closeDropdown() {
  isOpen.value = false
}

async function handleNotifClick(item: any) {
  if (!item.isRead) {
    await notifStore.markAsRead(item.id)
  }
}

function formatTime(dateStr: string): string {
  const diffMs = new Date().getTime() - new Date(dateStr).getTime()
  const diffMins = Math.floor(diffMs / 60000)
  const diffHours = Math.floor(diffMins / 600)
  
  if (diffMins < 1) return 'Vừa xong'
  if (diffMins < 60) return `${diffMins} phút trước`
  if (diffHours < 24) return `${diffHours} giờ trước`
  return new Date(dateStr).toLocaleDateString('vi-VN')
}

// Click outside directive implementation helper
const vClickOutside = {
  mounted(el: any, binding: any) {
    el.clickOutsideEvent = (event: Event) => {
      if (!(el === event.target || el.contains(event.target))) {
        binding.value()
      }
    }
    document.addEventListener('click', el.clickOutsideEvent)
  },
  unmounted(el: any) {
    document.removeEventListener('click', el.clickOutsideEvent)
  }
}
</script>

<style scoped>
.notification-dropdown-container {
  position: relative;
  display: inline-block;
}

.bell-btn {
  background: transparent;
  border: none;
  color: var(--color-text-muted, #a0a0b0);
  cursor: pointer;
  padding: 0.5rem;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.2s;
  position: relative;
}

.bell-btn:hover {
  background: rgba(255, 255, 255, 0.05);
  color: #fff;
}

.badge {
  position: absolute;
  top: 2px;
  right: 2px;
  background: var(--color-primary, #6366f1);
  color: #fff;
  font-size: 0.68rem;
  font-weight: 700;
  width: 16px;
  height: 16px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  border: 2px solid var(--color-bg, #0f0f1a);
}

.dropdown-panel {
  position: absolute;
  top: 100%;
  right: 0;
  margin-top: 0.5rem;
  width: 320px;
  background: var(--color-surface, #1e1e2e);
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 12px;
  box-shadow: 0 10px 25px rgba(0, 0, 0, 0.3);
  z-index: 100;
  overflow: hidden;
  animation: fadeIn 0.2s ease;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(5px); }
  to { opacity: 1; transform: translateY(0); }
}

.dropdown-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem 1rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
}

.dropdown-header h4 {
  margin: 0;
  color: #fff;
  font-size: 0.95rem;
}

.btn-read-all {
  background: transparent;
  border: none;
  color: var(--color-primary, #6366f1);
  font-size: 0.8rem;
  cursor: pointer;
  padding: 0;
}

.btn-read-all:hover {
  text-decoration: underline;
}

.dropdown-body {
  max-height: 350px;
  overflow-y: auto;
}

.loading-state, .empty-state {
  padding: 2rem;
  text-align: center;
  color: var(--color-text-muted, #a0a0b0);
  font-size: 0.9rem;
}

.notif-items {
  display: flex;
  flex-direction: column;
}

.notif-item {
  display: flex;
  gap: 0.75rem;
  padding: 0.85rem 1rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
  cursor: pointer;
  transition: background-color 0.2s;
  position: relative;
}

.notif-item:hover {
  background: rgba(255, 255, 255, 0.02);
}

.notif-item--unread {
  background: rgba(99, 102, 241, 0.03);
}

.notif-item__dot {
  width: 6px;
  height: 6px;
  background: var(--color-primary, #6366f1);
  border-radius: 50%;
  margin-top: 5px;
  flex-shrink: 0;
}

.notif-item__text {
  flex-grow: 1;
}

.notif-title {
  margin: 0 0 0.2rem 0;
  font-size: 0.88rem;
  font-weight: 600;
  color: #fff;
}

.notif-content {
  margin: 0 0 0.35rem 0;
  font-size: 0.8rem;
  color: var(--color-text-muted, #a0a0b0);
  line-height: 1.3;
}

.notif-time {
  font-size: 0.7rem;
  color: rgba(255, 255, 255, 0.35);
}

.dropdown-footer {
  padding: 0.75rem;
  background: rgba(0, 0, 0, 0.15);
  text-align: center;
  border-top: 1px solid rgba(255, 255, 255, 0.05);
}

.view-all-link {
  color: var(--color-text-muted, #a0a0b0);
  text-decoration: none;
  font-size: 0.82rem;
  transition: color 0.2s;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.view-all-link:hover {
  color: #fff;
}
</style>
