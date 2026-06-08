import axiosClient from '@/api/axiosClient'

export const adminApi = {
  // ── Users ────────────────────────────────────────────────────────────────
  getUsers: (params: object) => axiosClient.get('/admin/users', { params }),
  getUserById: (id: string) => axiosClient.get(`/admin/users/${id}`),
  lockUser: (id: string) => axiosClient.put(`/admin/users/${id}/lock`),
  unlockUser: (id: string) => axiosClient.put(`/admin/users/${id}/unlock`),

  // ── Companies ────────────────────────────────────────────────────────────
  getCompanies: (params: object) => axiosClient.get('/admin/companies', { params }),
  verifyCompany: (id: string) => axiosClient.put(`/admin/companies/${id}/verify`),
  disableCompany: (id: string) => axiosClient.put(`/admin/companies/${id}/disable`),
  enableCompany: (id: string) => axiosClient.put(`/admin/companies/${id}/enable`),

  // ── Jobs ─────────────────────────────────────────────────────────────────
  getJobs: (params: object) => axiosClient.get('/admin/jobs', { params }),
  hideJob: (id: string) => axiosClient.put(`/admin/jobs/${id}/hide`),
  unhideJob: (id: string) => axiosClient.put(`/admin/jobs/${id}/unhide`),

  // ── Audit Logs ────────────────────────────────────────────────────────────
  getAuditLogs: (params: object) => axiosClient.get('/admin/audit-logs', { params }),

  // ── Dashboard ─────────────────────────────────────────────────────────────
  getDashboard: () => axiosClient.get('/dashboard/admin'),
}
