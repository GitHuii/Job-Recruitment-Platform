import { ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { jobApi } from '../api/jobApi'
import type { JobResponse, JobSearchRequest } from '../types/Job'

export function useJobSearch() {
  const route = useRoute()
  const router = useRouter()

  const jobs = ref<JobResponse[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  const pagination = ref({
    page: 1,
    pageSize: 20,
    totalItems: 0,
    totalPages: 0,
  })

  const filters = ref<JobSearchRequest>({
    page: Number(route.query.page) || 1,
    pageSize: 20,
    keyword: (route.query.keyword as string) || undefined,
    location: (route.query.location as string) || undefined,
    skillId: route.query.skillId ? Number(route.query.skillId) : undefined,
    salaryMin: route.query.salaryMin ? Number(route.query.salaryMin) : undefined,
    salaryMax: route.query.salaryMax ? Number(route.query.salaryMax) : undefined,
    experienceYear: route.query.experienceYear ? Number(route.query.experienceYear) : undefined,
    sort: (route.query.sort as JobSearchRequest['sort']) || 'newest',
  })

  async function search() {
    loading.value = true
    error.value = null
    try {
      const params: JobSearchRequest = {
        ...filters.value,
        page: pagination.value.page,
        pageSize: pagination.value.pageSize,
      }
      const response = await jobApi.search(params)
      const data = response.data.data
      jobs.value = data.items || []
      pagination.value.totalItems = data.totalItems || 0
      pagination.value.totalPages = data.totalPages || 0
    } catch (err: any) {
      error.value = err?.response?.data?.message || 'Failed to load jobs'
    } finally {
      loading.value = false
    }
  }

  function updateFilter(newFilters: Partial<JobSearchRequest>) {
    filters.value = { ...filters.value, ...newFilters }
    pagination.value.page = 1
    syncUrl()
    search()
  }

  function changePage(page: number) {
    pagination.value.page = page
    syncUrl()
    search()
  }

  function syncUrl() {
    const query: Record<string, string> = {}
    if (filters.value.keyword) query.keyword = filters.value.keyword
    if (filters.value.location) query.location = filters.value.location
    if (filters.value.skillId) query.skillId = String(filters.value.skillId)
    if (filters.value.salaryMin) query.salaryMin = String(filters.value.salaryMin)
    if (filters.value.salaryMax) query.salaryMax = String(filters.value.salaryMax)
    if (filters.value.experienceYear) query.experienceYear = String(filters.value.experienceYear)
    if (filters.value.sort && filters.value.sort !== 'newest') query.sort = filters.value.sort
    if (pagination.value.page > 1) query.page = String(pagination.value.page)
    router.replace({ query })
  }

  return { jobs, loading, error, filters, pagination, search, updateFilter, changePage }
}
