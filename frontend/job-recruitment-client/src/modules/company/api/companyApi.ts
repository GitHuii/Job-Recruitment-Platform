import axiosClient from '@/api/axiosClient'
import type { CreateCompanyRequest, UpdateCompanyRequest } from '../types/Company'

export const companyApi = {
  create: (data: CreateCompanyRequest) => axiosClient.post('/companies', data),
  getMine: () => axiosClient.get('/companies/mine'),
  getAll: (params?: { page?: number; pageSize?: number; keyword?: string }) =>
    axiosClient.get('/companies', { params }),
  getById: (id: string) => axiosClient.get(`/companies/${id}`),
  update: (id: string, data: UpdateCompanyRequest) => axiosClient.put(`/companies/${id}`, data),
  delete: (id: string) => axiosClient.delete(`/companies/${id}`),
  uploadLogo: (id: string, file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return axiosClient.post(`/companies/${id}/logo`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    })
  }
}
