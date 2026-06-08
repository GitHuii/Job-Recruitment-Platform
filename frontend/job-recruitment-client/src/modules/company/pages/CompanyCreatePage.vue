<template>
  <div class="max-w-2xl mx-auto py-8 px-4">
    <div class="flex items-center gap-4 mb-6">
      <router-link to="/companies" class="text-gray-500 hover:text-gray-900">
        &larr; Back to Companies
      </router-link>
      <h1 class="text-2xl font-bold text-gray-900">Create Company Profile</h1>
    </div>

    <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
      <!-- Error display -->
      <div v-if="error" class="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-6 text-sm">
        {{ error }}
      </div>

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
            {{ loading ? 'Creating...' : 'Create Company' }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useCompany } from '../composables/useCompany'

const router = useRouter()
const { createCompany, loading, error } = useCompany()

const form = ref({
  name: '',
  website: '',
  employeeCount: undefined as number | undefined,
  address: '',
  description: ''
})

const handleSubmit = async () => {
  if (form.value.website && !form.value.website.startsWith('http://') && !form.value.website.startsWith('https://')) {
    alert('Website URL must start with http:// or https://')
    return
  }
  
  try {
    await createCompany({
      name: form.value.name,
      website: form.value.website || undefined,
      employeeCount: form.value.employeeCount || undefined,
      address: form.value.address || undefined,
      description: form.value.description || undefined
    })
    alert('Company created successfully!')
    router.push('/companies')
  } catch (err) {
    // Error is handled in composable
  }
}
</script>
