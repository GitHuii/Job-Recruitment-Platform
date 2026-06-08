<template>
  <div class="max-w-2xl mx-auto py-8 px-4">
    <div class="flex items-center gap-4 mb-6">
      <router-link to="/companies" class="text-gray-500 hover:text-gray-900">
        &larr; Back to Companies
      </router-link>
      <h1 class="text-2xl font-bold text-gray-900">Edit Company Profile</h1>
    </div>

    <!-- Error state -->
    <div v-if="error" class="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-6 text-sm">
      {{ error }}
    </div>

    <div v-if="loading && !form.name" class="text-center py-10">
      <p class="text-gray-500">Loading company data...</p>
    </div>

    <div v-else class="bg-white rounded-xl shadow-sm border border-gray-100 p-6 space-y-8">
      <!-- Logo upload section -->
      <div>
        <h2 class="text-sm font-medium text-gray-700 mb-2">Company Logo</h2>
        <div class="flex items-center gap-6">
          <div class="w-24 h-24 rounded-xl bg-gray-50 border border-gray-100 flex items-center justify-center overflow-hidden shrink-0">
            <img v-if="previewLogoUrl" :src="previewLogoUrl" alt="Logo preview" class="w-full h-full object-cover" />
            <svg v-else class="w-12 h-12 text-gray-300" fill="currentColor" viewBox="0 0 24 24"><path d="M19 10.5V20H5V4h9.5L19 8.5v2zM14 9h4.5L14 4.5V9z"></path></svg>
          </div>
          <div class="space-y-2">
            <div class="relative overflow-hidden inline-block">
              <button class="bg-white border border-gray-300 text-gray-700 px-4 py-2 rounded-lg text-sm font-medium hover:bg-gray-50 transition-colors pointer-events-none">
                Upload Logo
              </button>
              <input type="file" @change="handleLogoChange" accept=".jpg,.jpeg,.png" class="absolute inset-0 opacity-0 cursor-pointer" :disabled="logoLoading" />
            </div>
            <p class="text-xs text-gray-400">Allowed formats: JPG, JPEG, PNG. Max size: 5MB.</p>
            <div v-if="logoLoading" class="text-xs text-primary font-medium">Uploading logo...</div>
          </div>
        </div>
      </div>

      <!-- Main form -->
      <form @submit.prevent="handleSubmit" class="space-y-6">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Company Name <span class="text-red-500">*</span></label>
          <input type="text" v-model="form.name" required placeholder="e.g. Acme Corporation" class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-primary focus:border-primary" />
        </div>

        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Website URL</label>
          <input type="url" v-model="form.website" placeholder="e.g. https://acme.com" class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-primary focus:border-primary" />
          <p class="text-xs text-gray-400 mt-1">Must start with http:// or https://</p>
        </div>

        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Employee Count</label>
            <input type="number" v-model.number="form.employeeCount" min="1" placeholder="e.g. 50" class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-primary focus:border-primary" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Address</label>
            <input type="text" v-model="form.address" placeholder="e.g. District 1, HCMC" class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-primary focus:border-primary" />
          </div>
        </div>

        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Description</label>
          <textarea v-model="form.description" rows="5" placeholder="Tell candidates about your company mission, culture, and what it's like to work here..." class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-primary focus:border-primary"></textarea>
        </div>

        <div class="flex justify-end gap-3 border-t pt-4">
          <router-link to="/companies" class="px-4 py-2 border border-gray-300 rounded-lg text-sm font-medium text-gray-700 hover:bg-gray-50 transition-colors">
            Cancel
          </router-link>
          <button type="submit" :disabled="loading" class="bg-primary hover:bg-blue-700 text-white px-5 py-2 rounded-lg text-sm font-medium transition-colors disabled:opacity-50">
            {{ loading ? 'Saving...' : 'Save Changes' }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useCompany } from '../composables/useCompany'

const route = useRoute()
const router = useRouter()
const companyId = route.params.id as string

const { currentCompany, fetchCompanyById, updateCompany, uploadLogo, loading, error } = useCompany()
const logoLoading = ref(false)
const previewLogoUrl = ref('')

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'
const getFullLogoUrl = (path?: string) => {
  if (!path) return ''
  return path.startsWith('http') ? path : `${BASE_URL}${path.startsWith('/') ? path : '/' + path}`
}

const form = ref({
  name: '',
  website: '',
  employeeCount: undefined as number | undefined,
  address: '',
  description: ''
})

onMounted(async () => {
  try {
    const data = await fetchCompanyById(companyId)
    if (data) {
      form.value.name = data.name || ''
      form.value.website = data.website || ''
      form.value.employeeCount = data.employeeCount
      form.value.address = data.address || ''
      form.value.description = data.description || ''
      if (data.logoUrl) {
        previewLogoUrl.value = getFullLogoUrl(data.logoUrl)
      }
    }
  } catch (err) {
    // Error is handled in composable
  }
})

const handleLogoChange = async (event: Event) => {
  const target = event.target as HTMLInputElement
  if (target.files && target.files.length > 0) {
    const file = target.files[0]
    
    // Client-side validations
    if (file.size > 5 * 1024 * 1024) {
      alert('Logo size must not exceed 5MB.')
      target.value = ''
      return
    }
    
    const allowedTypes = ['image/jpeg', 'image/png', 'image/jpg']
    if (!allowedTypes.includes(file.type)) {
      alert('Only JPG, JPEG, and PNG images are allowed.')
      target.value = ''
      return
    }

    logoLoading.value = true
    try {
      const logoPath = await uploadLogo(companyId, file)
      previewLogoUrl.value = 'http://localhost:5000' + logoPath
      alert('Logo uploaded successfully!')
    } catch (err: any) {
      alert(error.value || 'Failed to upload logo.')
    } finally {
      logoLoading.value = false
      target.value = ''
    }
  }
}

const handleSubmit = async () => {
  if (form.value.website && !form.value.website.startsWith('http://') && !form.value.website.startsWith('https://')) {
    alert('Website URL must start with http:// or https://')
    return
  }

  try {
    await updateCompany(companyId, {
      name: form.value.name,
      website: form.value.website || undefined,
      employeeCount: form.value.employeeCount || undefined,
      address: form.value.address || undefined,
      description: form.value.description || undefined
    })
    alert('Company profile updated successfully!')
    router.push('/companies')
  } catch (err) {
    // Error is handled in composable
  }
}
</script>
