import axiosClient from '@/api/axiosClient'
import type { ApplyJobRequest, ApplicationResponse, ApplicantResponse } from '../types/Application'

export const applicationApi = {
  apply: (data: ApplyJobRequest) =>
    axiosClient.post<{ success: boolean; message: string; data: ApplicationResponse }>('/applications', data),

  getMyApplications: (page: number, pageSize: number, status?: string) =>
    axiosClient.get<{ success: boolean; message: string; data: { items: ApplicationResponse[]; page: number; pageSize: number; totalItems: number; totalPages: number } }>('/applications/my', {
      params: { page, pageSize, status }
    }),

  getApplicantsByJob: (jobId: string, page: number, pageSize: number, status?: string) =>
    axiosClient.get<{ success: boolean; message: string; data: { items: ApplicantResponse[]; page: number; pageSize: number; totalItems: number; totalPages: number } }>(`/applications/job/${jobId}`, {
      params: { page, pageSize, status }
    }),

  updateStatus: (id: string, status: string) =>
    axiosClient.put<{ success: boolean; message: string; data: ApplicationResponse }>(`/applications/${id}/status`, { status })
}
