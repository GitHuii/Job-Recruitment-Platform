import axiosClient from '@/api/axiosClient'

export interface NotificationResponse {
  id: string
  title: string
  content: string
  isRead: boolean
  readAt?: string
  createdAt: string
}

export const notificationApi = {
  getMyNotifications: (page: number, pageSize: number, isRead?: boolean) =>
    axiosClient.get<{ success: boolean; message: string; data: { items: NotificationResponse[]; page: number; pageSize: number; totalItems: number; totalPages: number } }>('/notifications', {
      params: { page, pageSize, isRead }
    }),

  markAsRead: (id: string) =>
    axiosClient.put<{ success: boolean; message: string }>(`/notifications/${id}/read`),

  markAllAsRead: () =>
    axiosClient.put<{ success: boolean; message: string }>('/notifications/read-all')
}
