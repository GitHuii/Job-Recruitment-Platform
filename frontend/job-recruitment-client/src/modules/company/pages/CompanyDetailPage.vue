<template>
  <div class="max-w-4xl mx-auto py-8 px-4">
    <!-- Loading state -->
    <div v-if="loading && !currentCompany" class="text-center py-12">
      <p class="text-gray-500">Loading company details...</p>
    </div>

    <!-- Error state -->
    <div v-else-if="error" class="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg text-sm">
      {{ error }}
    </div>

    <div v-else-if="currentCompany" class="space-y-6">
      <!-- Back button -->
      <div>
        <button @click="goBack" class="text-gray-500 hover:text-gray-900 flex items-center gap-1 text-sm font-medium">
          &larr; Back
        </button>
      </div>

      <!-- Disabled Warning Banner -->
      <div v-if="currentCompany.isDisabled" class="bg-amber-50 border border-amber-200 text-amber-800 p-4 rounded-xl flex gap-3 items-start">
        <svg class="w-5 h-5 text-amber-500 shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"></path></svg>
        <div>
          <h4 class="font-bold text-sm">This company profile is currently disabled</h4>
          <p class="text-xs text-amber-700 mt-0.5">Some operations or postings for this company might not be active or visible.</p>
        </div>
      </div>

      <!-- Main Header -->
      <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-6 md:p-8">
        <div class="flex flex-col md:flex-row gap-6 items-start md:items-center">
          <div class="w-24 h-24 rounded-2xl bg-gray-50 border border-gray-100 flex items-center justify-center overflow-hidden shrink-0">
            <img v-if="currentCompany.logoUrl" :src="getFullLogoUrl(currentCompany.logoUrl)" :alt="currentCompany.name" class="w-full h-full object-cover" />
            <svg v-else class="w-12 h-12 text-gray-300" fill="currentColor" viewBox="0 0 24 24"><path d="M19 10.5V20H5V4h9.5L19 8.5v2zM14 9h4.5L14 4.5V9z"></path></svg>
          </div>
          
          <div class="space-y-2 flex-grow">
            <div class="flex items-center gap-3 flex-wrap">
              <h1 class="text-2xl md:text-3xl font-bold text-gray-900">{{ currentCompany.name }}</h1>
              <span v-if="currentCompany.isVerified" class="bg-green-100 text-green-800 text-xs px-2.5 py-0.5 rounded-full font-medium flex items-center gap-1">
                <svg class="w-3.5 h-3.5 text-green-600" fill="currentColor" viewBox="0 0 20 20"><path fill-rule="evenodd" d="M6.267 3.455a.75.75 0 00-.708.522L4.547 7.22a.75.75 0 00.328.847l2.825 1.766a.75.75 0 00.803 0l2.825-1.766a.75.75 0 00.328-.847L10.44 3.977a.75.75 0 00-.708-.522H6.267zm5.72 10.373a.75.75 0 011.06 0l3 3a.75.75 0 11-1.06 1.06l-3-3a.75.75 0 010-1.06z" clip-rule="evenodd"></path><path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd"></path></svg>
                Verified
              </span>
            </div>

            <!-- Website link -->
            <p v-if="currentCompany.website" class="text-sm">
              <a :href="currentCompany.website" target="_blank" class="text-primary hover:underline flex items-center gap-1 font-medium">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 12a9 9 0 01-9 9m9-9a9 9 0 00-9-9m9 9H3m9 9a9 9 0 01-9-9m9 9c1.657 0 3-4.03 3-9s-1.343-9-3-9m0 18c-1.657 0-3-4.03-3-9s1.343-9 3-9m-9 9a9 9 0 019-9"></path></svg>
                {{ currentCompany.website }}
              </a>
            </p>

            <div class="flex flex-wrap gap-x-6 gap-y-2 pt-2 text-sm text-gray-500">
              <span v-if="currentCompany.employeeCount" class="flex items-center gap-1">
                <svg class="w-4.5 h-4.5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"></path></svg>
                Size: {{ currentCompany.employeeCount }} Employees
              </span>
              <span v-if="currentCompany.address" class="flex items-center gap-1">
                <svg class="w-4.5 h-4.5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z"></path><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z"></path></svg>
                Address: {{ currentCompany.address }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- About section -->
      <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-6 md:p-8">
        <h2 class="text-lg font-bold text-gray-900 border-b pb-3 mb-4">About the Company</h2>
        <p class="text-gray-600 leading-relaxed whitespace-pre-line">{{ currentCompany.description || 'No company description is available at the moment.' }}</p>
      </div>

      <!-- Additional Details -->
      <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-6 md:p-8">
        <h2 class="text-lg font-bold text-gray-900 border-b pb-3 mb-4">Additional Details</h2>
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4 text-sm">
          <div class="flex justify-between border-b border-gray-50 pb-2 md:pb-0 md:border-0">
            <span class="text-gray-500">Representative / Employer:</span>
            <span class="font-medium text-gray-900">{{ currentCompany.ownerName }}</span>
          </div>
          <div class="flex justify-between border-b border-gray-50 pb-2 md:pb-0 md:border-0">
            <span class="text-gray-500">Member Since:</span>
            <span class="font-medium text-gray-900">{{ formatDate(currentCompany.createdAt) }}</span>
          </div>
          <div class="flex justify-between md:col-span-2">
            <span class="text-gray-500">Active Job Postings:</span>
            <span class="font-medium text-gray-900">{{ (currentCompany as any).totalJobs ?? 0 }} positions</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useCompany } from '../composables/useCompany'

const route = useRoute()
const router = useRouter()
const companyId = route.params.id as string

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'
const getFullLogoUrl = (path?: string) => {
  if (!path) return ''
  return path.startsWith('http') ? path : `${BASE_URL}${path.startsWith('/') ? path : '/' + path}`
}

const { currentCompany, fetchCompanyById, loading, error } = useCompany()

onMounted(async () => {
  await fetchCompanyById(companyId)
})

const goBack = () => {
  if (window.history.length > 1) {
    router.back()
  } else {
    router.push('/companies')
  }
}

const formatDate = (dateString: string) => {
  if (!dateString) return ''
  const date = new Date(dateString)
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric', month: 'long', day: 'numeric'
  }).format(date)
}
</script>
