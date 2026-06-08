import axiosClient from '@/api/axiosClient'
import type { JobResponse } from '../../job/types/Job'

export const favoriteApi = {
  add: (jobId: string) =>
    axiosClient.post<{ success: boolean; message: string }>(`/favorites/${jobId}`),

  remove: (jobId: string) =>
    axiosClient.delete<{ success: boolean; message: string }>(`/favorites/${jobId}`),

  getMyFavorites: (page: number, pageSize: number) =>
    axiosClient.get<{ success: boolean; message: string; data: { items: JobResponse[]; page: number; pageSize: number; totalItems: number; totalPages: number } }>('/favorites', {
      params: { page, pageSize }
    })
}
