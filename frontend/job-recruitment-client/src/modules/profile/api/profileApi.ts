import axiosClient from '../../../api/axiosClient'
import type { UpdateProfileRequest } from '../types/Profile'

export const profileApi = {
  getProfile: () => axiosClient.get('/profile'),
  
  updateProfile: (data: UpdateProfileRequest) => axiosClient.put('/profile', data),
  
  uploadAvatar: (file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return axiosClient.post('/profile/avatar', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
  },
  
  uploadCv: (file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return axiosClient.post('/profile/cv', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
  },
  
  getCvs: () => axiosClient.get('/profile/cvs'),
  
  viewCv: (id: string) => axiosClient.get(`/profile/cv/${id}/view`, { responseType: 'blob' }),
  
  setDefaultCv: (id: string) => axiosClient.put(`/profile/cv/${id}/set-default`),
  
  deleteCv: (id: string) => axiosClient.delete(`/profile/cv/${id}`),
  
  addSkill: (skillId: number) => axiosClient.post('/profile/skills', { skillId }),
  
  removeSkill: (skillId: number) => axiosClient.delete(`/profile/skills/${skillId}`)
}
