import { ref } from 'vue'
import { profileApi } from '../api/profileApi'
import type { ProfileResponse, UpdateProfileRequest } from '../types/Profile'
import { skillApi } from '../api/skillApi'

export function useProfile() {
  const profile = ref<ProfileResponse | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)
  const allSkills = ref<Array<{ id: number, name: string }>>([])

  const fetchProfile = async () => {
    loading.value = true
    error.value = null
    try {
      const response = await profileApi.getProfile()
      profile.value = response.data.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch profile'
    } finally {
      loading.value = false
    }
  }

  const updateProfile = async (data: UpdateProfileRequest) => {
    loading.value = true
    error.value = null
    try {
      const response = await profileApi.updateProfile(data)
      profile.value = response.data.data
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to update profile'
      return false
    } finally {
      loading.value = false
    }
  }

  const uploadAvatar = async (file: File) => {
    loading.value = true
    error.value = null
    try {
      const response = await profileApi.uploadAvatar(file)
      if (profile.value) {
        profile.value.avatarUrl = response.data.data
      }
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to upload avatar'
      return false
    } finally {
      loading.value = false
    }
  }

  const uploadCv = async (file: File) => {
    loading.value = true
    error.value = null
    try {
      await profileApi.uploadCv(file)
      await fetchProfile() // Refresh profile to get updated CVs
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to upload CV'
      return false
    } finally {
      loading.value = false
    }
  }

  const setDefaultCv = async (id: string) => {
    loading.value = true
    error.value = null
    try {
      await profileApi.setDefaultCv(id)
      await fetchProfile() // Refresh profile
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to set default CV'
      return false
    } finally {
      loading.value = false
    }
  }

  const deleteCv = async (id: string) => {
    loading.value = true
    error.value = null
    try {
      await profileApi.deleteCv(id)
      await fetchProfile() // Refresh profile
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to delete CV'
      return false
    } finally {
      loading.value = false
    }
  }

  const addSkill = async (skillId: number) => {
    loading.value = true
    error.value = null
    try {
      await profileApi.addSkill(skillId)
      await fetchProfile() // Refresh profile
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to add skill'
      return false
    } finally {
      loading.value = false
    }
  }

  const removeSkill = async (skillId: number) => {
    loading.value = true
    error.value = null
    try {
      await profileApi.removeSkill(skillId)
      await fetchProfile() // Refresh profile
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to remove skill'
      return false
    } finally {
      loading.value = false
    }
  }

  const fetchAllSkills = async (keyword?: string) => {
    try {
      const response = await skillApi.getAll(keyword)
      allSkills.value = response.data.data
    } catch (err) {
      console.error(err)
    }
  }

  return {
    profile,
    loading,
    error,
    allSkills,
    fetchProfile,
    updateProfile,
    uploadAvatar,
    uploadCv,
    setDefaultCv,
    deleteCv,
    addSkill,
    removeSkill,
    fetchAllSkills
  }
}
