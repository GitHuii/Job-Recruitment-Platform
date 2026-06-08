import axiosClient from '@/api/axiosClient'

export const dashboardApi = {
  getCandidateDashboard: () => axiosClient.get('/dashboard/candidate'),
  getEmployerDashboard: () => axiosClient.get('/dashboard/employer'),
  getAdminDashboard: () => axiosClient.get('/dashboard/admin'),
}
