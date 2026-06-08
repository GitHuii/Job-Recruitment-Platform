import axios from 'axios'
import { useAuthStore } from '@/stores/authStore'

const axiosClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api',
  headers: {
    'Content-Type': 'application/json'
  }
})

// Refresh token queue to handle race conditions
let isRefreshing = false
let failedQueue: Array<{
  resolve: (token: string) => void
  reject: (err: unknown) => void
}> = []

function processQueue(error: unknown, token: string | null) {
  failedQueue.forEach(p => {
    if (error) p.reject(error)
    else p.resolve(token!)
  })
  failedQueue = []
}

// Request interceptor: add Authorization header
axiosClient.interceptors.request.use(
  (config) => {
    try {
      const authStore = useAuthStore()
      if (authStore.accessToken) {
        config.headers['Authorization'] = `Bearer ${authStore.accessToken}`
      }
    } catch {
      // Store may not be available during setup
    }
    return config
  },
  (error) => Promise.reject(error)
)

// Response interceptor: handle 401 with refresh token
axiosClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config

    if (error.response?.status === 401 && !originalRequest._retry) {
      if (isRefreshing) {
        // Queue this request until refresh completes
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject })
        }).then((token) => {
          originalRequest.headers['Authorization'] = `Bearer ${token}`
          return axiosClient(originalRequest)
        })
      }

      originalRequest._retry = true
      isRefreshing = true

      try {
        const authStore = useAuthStore()
        const refreshToken = authStore.getRefreshToken()

        if (!refreshToken) {
          throw new Error('No refresh token available')
        }

        // Call refresh-token endpoint directly (not via axiosClient to avoid infinite loop)
        const response = await axios.post(
          `${import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api'}/auth/refresh-token`,
          { refreshToken }
        )

        const { data: result } = response
        const newAccessToken = result.data?.accessToken || result.accessToken
        const newRefreshToken = result.data?.refreshToken || result.refreshToken

        if (newAccessToken) {
          authStore.setAccessToken(newAccessToken)
          authStore.loadUserFromToken(newAccessToken)
          if (newRefreshToken) authStore.saveRefreshToken(newRefreshToken)

          processQueue(null, newAccessToken)
          originalRequest.headers['Authorization'] = `Bearer ${newAccessToken}`
          return axiosClient(originalRequest)
        } else {
          throw new Error('Failed to refresh token')
        }
      } catch (err) {
        processQueue(err, null)
        try {
          const authStore = useAuthStore()
          authStore.logout()
        } catch { /* ignore */ }
        // Redirect to login
        if (typeof window !== 'undefined') {
          window.location.href = '/login'
        }
        return Promise.reject(err)
      } finally {
        isRefreshing = false
      }
    }

    return Promise.reject(error)
  }
)

export default axiosClient
