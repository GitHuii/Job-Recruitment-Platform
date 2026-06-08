import axiosClient from '@/api/axiosClient'
import type { LoginRequest, RegisterRequest, LoginResponse, ChangePasswordRequest } from '../types/Auth'

export const authApi = {
  register: (data: RegisterRequest) =>
    axiosClient.post('/auth/register', data),

  login: (data: LoginRequest) =>
    axiosClient.post<{ success: boolean; message: string; data: LoginResponse }>('/auth/login', data),

  refreshToken: (refreshToken: string) =>
    axiosClient.post<{ success: boolean; message: string; data: LoginResponse }>('/auth/refresh-token', { refreshToken }),

  logout: (refreshToken: string) =>
    axiosClient.post('/auth/logout', { refreshToken }),

  changePassword: (data: ChangePasswordRequest) =>
    axiosClient.put('/auth/change-password', data),
}
