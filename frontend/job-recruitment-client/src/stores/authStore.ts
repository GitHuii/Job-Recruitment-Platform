import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { UserInfo } from '@/modules/auth/types/Auth'

const REFRESH_TOKEN_KEY = 'refreshToken'

export const useAuthStore = defineStore('auth', () => {
  // State
  const accessToken = ref<string | null>(null)  // in-memory only — NOT in localStorage
  const user = ref<UserInfo | null>(null)

  // Getters
  const isAuthenticated = computed(() => !!accessToken.value && !!user.value)
  const role = computed(() => user.value?.role ?? null)

  // Actions
  function setAccessToken(token: string | null) {
    accessToken.value = token
  }

  function setUser(u: UserInfo | null) {
    user.value = u
  }

  function loadUserFromToken(token: string) {
    try {
      const parts = token.split('.')
      if (parts.length !== 3) return null

      const payload = JSON.parse(atob(parts[1]))
      const parsedUser: UserInfo = {
        id: payload['UserId'] || payload['nameid'] || '',
        email: payload['Email'] || payload['email'] || '',
        fullName: payload['FullName'] || '',
        role: payload['Role'] || payload['role'] || '',
      }
      user.value = parsedUser
      return parsedUser
    } catch {
      return null
    }
  }

  function getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH_TOKEN_KEY)
  }

  function saveRefreshToken(token: string) {
    localStorage.setItem(REFRESH_TOKEN_KEY, token)
  }

  function removeRefreshToken() {
    localStorage.removeItem(REFRESH_TOKEN_KEY)
  }

  function login(tokens: { accessToken: string; refreshToken: string }) {
    accessToken.value = tokens.accessToken
    saveRefreshToken(tokens.refreshToken)
    loadUserFromToken(tokens.accessToken)
  }

  function logout() {
    accessToken.value = null
    user.value = null
    removeRefreshToken()
  }

  return {
    accessToken,
    user,
    isAuthenticated,
    role,
    setAccessToken,
    setUser,
    loadUserFromToken,
    getRefreshToken,
    saveRefreshToken,
    removeRefreshToken,
    login,
    logout,
  }
})
