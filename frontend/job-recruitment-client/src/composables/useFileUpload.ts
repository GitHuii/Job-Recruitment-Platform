// src/composables/useFileUpload.ts
import axiosClient from '@/api/axiosClient'
import { ref } from 'vue'

export function useFileUpload() {
  const uploading = ref(false)
  const error = ref<string | null>(null)

  async function upload(file: File, endpoint: string, fieldName = 'file') {
    uploading.value = true
    error.value = null
    try {
      const formData = new FormData()
      formData.append(fieldName, file)
      const response = await axiosClient.post(endpoint, formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      })
      return response.data
    } catch (err: any) {
      error.value = err?.response?.data?.message || 'Upload failed.'
      throw err
    } finally {
      uploading.value = false
    }
  }

  return { upload, uploading, error }
}
