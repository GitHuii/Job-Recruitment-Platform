import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { jobApi } from '../api/jobApi'
import type { CreateJobRequest, UpdateJobRequest } from '../types/Job'

export function useJobManagement() {
  const router = useRouter()
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function createJob(data: CreateJobRequest) {
    loading.value = true
    error.value = null
    try {
      const response = await jobApi.create(data)
      const job = response.data.data
      router.push(`/jobs/${job.id}/edit`)
      return job
    } catch (err: any) {
      error.value = err?.response?.data?.message || 'Failed to create job'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function updateJob(id: string, data: UpdateJobRequest) {
    loading.value = true
    error.value = null
    try {
      const response = await jobApi.update(id, data)
      return response.data.data
    } catch (err: any) {
      error.value = err?.response?.data?.message || 'Failed to update job'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function deleteJob(id: string) {
    loading.value = true
    error.value = null
    try {
      await jobApi.delete(id)
    } catch (err: any) {
      error.value = err?.response?.data?.message || 'Failed to delete job'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function publishJob(id: string) {
    loading.value = true
    error.value = null
    try {
      await jobApi.publish(id)
    } catch (err: any) {
      error.value = err?.response?.data?.message || 'Failed to publish job'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function closeJob(id: string) {
    loading.value = true
    error.value = null
    try {
      await jobApi.close(id)
    } catch (err: any) {
      error.value = err?.response?.data?.message || 'Failed to close job'
      throw err
    } finally {
      loading.value = false
    }
  }

  return { loading, error, createJob, updateJob, deleteJob, publishJob, closeJob }
}
