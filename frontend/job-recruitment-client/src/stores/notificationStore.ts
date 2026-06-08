import { defineStore } from 'pinia'
import { ref } from 'vue'
import { notificationApi, type NotificationResponse } from '@/modules/notification/api/notificationApi'
import { useAuthStore } from './authStore'

export const useNotificationStore = defineStore('notification', () => {
  const notifications = ref<NotificationResponse[]>([])
  const unreadCount = ref(0)
  const loading = ref(false)
  const authStore = useAuthStore()

  async function fetchNotifications() {
    if (!authStore.isAuthenticated) return
    loading.value = true
    try {
      const res = await notificationApi.getMyNotifications(1, 10)
      notifications.value = res.data.data.items

      const unreadRes = await notificationApi.getMyNotifications(1, 100, false)
      unreadCount.value = unreadRes.data.data.totalItems
    } catch (err) {
      console.error('Failed to fetch notifications:', err)
    } finally {
      loading.value = false
    }
  }

  async function markAsRead(id: string) {
    try {
      await notificationApi.markAsRead(id)
      const notif = notifications.value.find(n => n.id === id)
      if (notif && !notif.isRead) {
        notif.isRead = true
        unreadCount.value = Math.max(0, unreadCount.value - 1)
      }
    } catch (err) {
      console.error('Failed to mark notification as read:', err)
    }
  }

  async function markAllAsRead() {
    try {
      await notificationApi.markAllAsRead()
      notifications.value.forEach(n => {
        n.isRead = true
      })
      unreadCount.value = 0
    } catch (err) {
      console.error('Failed to mark all notifications as read:', err)
    }
  }

  return {
    notifications,
    unreadCount,
    loading,
    fetchNotifications,
    markAsRead,
    markAllAsRead
  }
})
