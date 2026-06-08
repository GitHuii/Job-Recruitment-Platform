import axiosClient from '@/api/axiosClient'
import type { CreateJobRequest, UpdateJobRequest, JobSearchRequest } from '../types/Job'

export const jobApi = {
  create: (data: CreateJobRequest) => axiosClient.post('/jobs', data),
  update: (id: string, data: UpdateJobRequest) => axiosClient.put(`/jobs/${id}`, data),
  delete: (id: string) => axiosClient.delete(`/jobs/${id}`),
  getById: (id: string) => axiosClient.get(`/jobs/${id}`),
  search: (params: JobSearchRequest) => axiosClient.get('/jobs', { params }),
  publish: (id: string) => axiosClient.put(`/jobs/${id}/publish`),
  close: (id: string) => axiosClient.put(`/jobs/${id}/close`),
  getMyJobs: () => axiosClient.get('/jobs/my'),
}
