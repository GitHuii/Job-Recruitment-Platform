<template>
  <div class="max-w-5xl mx-auto py-8 px-4">
    <div class="flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">My Companies</h1>
        <p class="text-gray-500 text-sm mt-1">Manage your company profiles and recruitment accounts.</p>
      </div>
      <router-link to="/companies/create" class="bg-primary hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors flex items-center gap-2">
        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
        Add New Company
      </router-link>
    </div>

    <!-- Error state -->
    <div v-if="error" class="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-6">
      {{ error }}
    </div>

    <!-- Loading state -->
    <div v-if="loading && companies.length === 0" class="text-center py-12">
      <p class="text-gray-500">Loading your companies...</p>
    </div>

    <!-- List state -->
    <div v-else-if="companies.length > 0" class="grid grid-cols-1 md:grid-cols-2 gap-6">
      <div v-for="company in companies" :key="company.id" class="bg-white rounded-xl shadow-sm border border-gray-100 p-6 flex flex-col justify-between hover:shadow-md transition-shadow">
        <div>
          <div class="flex gap-4 items-start mb-4">
            <div class="w-16 h-16 rounded-lg bg-gray-50 border border-gray-100 flex items-center justify-center overflow-hidden shrink-0">
              <img v-if="company.logoUrl" :src="getFullLogoUrl(company.logoUrl)" :alt="company.name" class="w-full h-full object-cover" />
              <svg v-else class="w-8 h-8 text-gray-300" fill="currentColor" viewBox="0 0 24 24"><path d="M19 10.5V20H5V4h9.5L19 8.5v2zM14 9h4.5L14 4.5V9z"></path></svg>
            </div>
            <div>
              <div class="flex items-center gap-2 flex-wrap">
                <h3 class="text-lg font-bold text-gray-900">{{ company.name }}</h3>
                <span v-if="company.isVerified" class="bg-green-100 text-green-800 text-xs px-2 py-0.5 rounded-full font-medium">Verified</span>
                <span v-if="company.isDisabled" class="bg-red-100 text-red-800 text-xs px-2 py-0.5 rounded-full font-medium">Disabled</span>
              </div>
              <p class="text-gray-500 text-sm mt-1" v-if="company.website">
                <a :href="company.website" target="_blank" class="hover:underline text-primary">{{ company.website }}</a>
              </p>
              <p class="text-gray-400 text-xs mt-1" v-if="company.employeeCount">{{ company.employeeCount }} employees</p>
            </div>
          </div>
          <p class="text-gray-600 text-sm line-clamp-3 mb-4">{{ company.description || 'No description provided.' }}</p>
        </div>

        <div class="flex justify-between items-center border-t border-gray-50 pt-4 mt-2">
          <router-link :to="`/companies/${company.id}`" class="text-gray-500 hover:text-gray-900 text-sm font-medium">
            View Page &rarr;
          </router-link>
          
          <div class="flex gap-2">
            <router-link :to="`/companies/${company.id}/edit`" class="px-3 py-1.5 text-xs font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 transition-colors">
              Edit
            </router-link>
            <button @click="handleDelete(company.id)" :disabled="loading" class="px-3 py-1.5 text-xs font-medium text-red-600 bg-white border border-red-200 rounded-lg hover:bg-red-50 disabled:opacity-50 transition-colors">
              Delete
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Empty state -->
    <div v-else class="text-center py-16 bg-gray-50 rounded-2xl border border-dashed border-gray-200">
      <svg class="mx-auto h-16 w-16 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4"></path></svg>
      <h3 class="mt-4 text-lg font-medium text-gray-900">No Companies Yet</h3>
      <p class="mt-1 text-sm text-gray-500 max-w-xs mx-auto">Get started by building your first company profile to post jobs.</p>
      <router-link to="/companies/create" class="mt-6 inline-flex bg-primary hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors">
        Create Company Profile
      </router-link>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useCompany } from '../composables/useCompany'

const { companies, loading, error, fetchMyCompanies, deleteCompany } = useCompany()

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'
const getFullLogoUrl = (path?: string) => {
  if (!path) return ''
  return path.startsWith('http') ? path : `${BASE_URL}${path.startsWith('/') ? path : '/' + path}`
}

onMounted(async () => {
  await fetchMyCompanies()
})

const handleDelete = async (id: string) => {
  if (confirm('Are you sure you want to delete this company profile? This action cannot be undone.')) {
    try {
      await deleteCompany(id)
      alert('Company deleted successfully')
    } catch (err: any) {
      alert(error.value || 'Failed to delete company')
    }
  }
}
</script>
