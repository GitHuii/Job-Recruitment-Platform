import { ref } from 'vue'
import { companyApi } from '../api/companyApi'
import type { CompanyResponse, CreateCompanyRequest, UpdateCompanyRequest } from '../types/Company'

export function useCompany() {
  const companies = ref<CompanyResponse[]>([])
  const currentCompany = ref<CompanyResponse | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  const fetchMyCompanies = async () => {
    loading.value = true
    error.value = null
    try {
      const response = await companyApi.getMine()
      companies.value = response.data.data || []
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch companies.'
      throw err;
    } finally {
      loading.value = false
    }
  }

  const createCompany = async (data: CreateCompanyRequest) => {
    loading.value = true
    error.value = null
    try {
      const response = await companyApi.create(data)
      return response.data.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to create company.'
      throw err;
    } finally {
      loading.value = false
    }
  }

  const updateCompany = async (id: string, data: UpdateCompanyRequest) => {
    loading.value = true
    error.value = null
    try {
      const response = await companyApi.update(id, data)
      return response.data.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to update company.'
      throw err;
    } finally {
      loading.value = false
    }
  }

  const deleteCompany = async (id: string) => {
    loading.value = true
    error.value = null
    try {
      await companyApi.delete(id)
      companies.value = companies.value.filter(c => c.id !== id)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to delete company.'
      throw err;
    } finally {
      loading.value = false
    }
  }

  const uploadLogo = async (id: string, file: File) => {
    loading.value = true
    error.value = null
    try {
      const response = await companyApi.uploadLogo(id, file)
      const newLogoUrl = response.data.data
      if (currentCompany.value && currentCompany.value.id === id) {
        currentCompany.value.logoUrl = newLogoUrl
      }
      return newLogoUrl
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to upload logo.'
      throw err;
    } finally {
      loading.value = false
    }
  }

  const fetchCompanyById = async (id: string) => {
    loading.value = true
    error.value = null
    try {
      const response = await companyApi.getById(id)
      currentCompany.value = response.data.data
      return response.data.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch company details.'
      throw err;
    } finally {
      loading.value = false
    }
  }

  return {
    companies,
    currentCompany,
    loading,
    error,
    fetchMyCompanies,
    createCompany,
    updateCompany,
    deleteCompany,
    uploadLogo,
    fetchCompanyById
  }
}
