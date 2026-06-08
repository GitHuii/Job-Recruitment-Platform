import axiosClient from '../../../api/axiosClient'

export const skillApi = {
  getAll: (keyword?: string) => axiosClient.get('/skills', { params: { keyword } }),
  
  getById: (id: number) => axiosClient.get(`/skills/${id}`),
  
  create: (data: { name: string }) => axiosClient.post('/skills', data),
  
  update: (id: number, data: { name: string }) => axiosClient.put(`/skills/${id}`, data),
  
  delete: (id: number) => axiosClient.delete(`/skills/${id}`)
}
