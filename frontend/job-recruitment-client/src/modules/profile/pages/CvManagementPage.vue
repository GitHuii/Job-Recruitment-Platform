<template>
  <div class="max-w-4xl mx-auto py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <!-- Navigation Back Link -->
    <div class="flex items-center gap-4 mb-6">
      <router-link to="/profile" class="inline-flex items-center gap-2 text-sm font-semibold text-slate-500 hover:text-blue-600 transition-colors">
        <ArrowLeft class="w-4 h-4" />
        <span>Quay lại Hồ sơ cá nhân</span>
      </router-link>
    </div>

    <!-- Page Title & Header -->
    <div class="border-b border-slate-200 pb-6 mb-6">
      <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
        <FileText class="w-6 h-6 text-blue-600" />
        <span>Quản lý hồ sơ CV</span>
      </h1>
      <p class="text-sm text-slate-500 mt-1">Tải lên, tổ chức và quản lý các tệp CV cá nhân của bạn.</p>
    </div>

    <!-- Main CV Card Container -->
    <div class="bg-white rounded-2xl border border-slate-200 p-6 md:p-8 shadow-sm space-y-6">
      <div class="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 border-b border-slate-100 pb-6">
        <div>
          <h2 class="text-base font-bold text-slate-800">Danh sách tài liệu của bạn</h2>
          <p class="text-xs text-slate-500 mt-1">CV ở chế độ "Mặc định" sẽ tự động được chọn khi ứng tuyển việc làm mới.</p>
        </div>
        
        <!-- Upload CV Trigger Button -->
        <div class="relative overflow-hidden group">
          <button class="bg-blue-600 text-white px-4 py-2.5 rounded-xl text-xs font-bold flex items-center gap-2 hover:bg-blue-700 transition-colors cursor-pointer shadow-md shadow-blue-500/10">
            <Upload class="w-4 h-4" />
            Tải lên CV mới
          </button>
          <input 
            type="file" 
            @change="handleUploadCv" 
            accept=".pdf,.doc,.docx" 
            class="absolute inset-0 opacity-0 cursor-pointer" 
            :disabled="loading" 
          />
        </div>
      </div>

      <!-- Loading State -->
      <div v-if="loading && (!profile || !profile.cvs)" class="flex flex-col items-center justify-center py-12 gap-3 text-slate-400">
        <LoadingSpinner size="md" />
        <p class="text-sm font-medium">Đang tải danh sách hồ sơ...</p>
      </div>

      <!-- CV Items List -->
      <div v-else-if="profile && profile.cvs && profile.cvs.length > 0" class="space-y-4">
        <div 
          v-for="cv in profile.cvs" 
          :key="cv.id" 
          class="border rounded-xl p-4 md:p-5 flex flex-col md:flex-row items-center gap-4 transition-all duration-300"
          :class="cv.isDefault 
            ? 'border-blue-300 bg-blue-50/20 shadow-xs' 
            : 'border-slate-200 hover:border-slate-300 hover:bg-slate-50/30'"
        >
          <!-- File Icon -->
          <div class="flex-shrink-0" :class="cv.isDefault ? 'text-blue-500' : 'text-slate-400'">
            <FileText class="w-10 h-10 stroke-[1.5]" />
          </div>
          
          <!-- File Details -->
          <div class="flex-grow min-w-0 text-center md:text-left">
            <div class="flex flex-col md:flex-row md:items-center gap-2 justify-center md:justify-start">
              <router-link 
                :to="'/cv-viewer/' + cv.id" 
                class="text-slate-800 font-bold hover:text-blue-600 transition-colors truncate text-sm"
              >
                {{ cv.fileName }}
              </router-link>
              <span 
                v-if="cv.isDefault" 
                class="inline-flex items-center gap-1 text-[10px] font-bold text-blue-700 bg-blue-50 border border-blue-200 px-2 py-0.5 rounded-full uppercase tracking-wider self-center"
              >
                Mặc định
              </span>
            </div>
            <p class="text-xs text-slate-400 mt-1">
              Dung lượng: {{ formatBytes(cv.fileSize) }} &bull; Đã tải lên: {{ formatDate(cv.createdAt) }}
            </p>
          </div>
          
          <!-- Actions -->
          <div class="flex items-center gap-2 shrink-0 w-full md:w-auto justify-center md:justify-end border-t border-slate-100 pt-3 md:border-t-0 md:pt-0">
            <BaseButton 
              v-if="!cv.isDefault" 
              variant="outline" 
              size="sm" 
              @click="handleSetDefault(cv.id)" 
              :disabled="loading"
              class="cursor-pointer font-bold"
            >
              Đặt mặc định
            </BaseButton>
            <BaseButton 
              variant="danger" 
              size="sm" 
              @click="handleDeleteCv(cv.id)" 
              :disabled="loading"
              class="cursor-pointer font-bold"
            >
              <template #icon-left>
                <Trash2 class="w-4 h-4 mr-1" />
              </template>
              Xóa
            </BaseButton>
          </div>
        </div>
      </div>

      <!-- Empty State -->
      <div v-else class="text-center py-14 bg-slate-50 rounded-2xl border border-dashed border-slate-200 p-6">
        <FileText class="mx-auto h-12 w-12 text-slate-400 stroke-[1.2]" />
        <h3 class="mt-4 text-sm font-bold text-slate-700">Chưa có tệp CV nào</h3>
        <p class="mt-2 text-xs text-slate-400 max-w-sm mx-auto">
          Tài khoản của bạn hiện tại chưa có CV tải lên. Vui lòng thêm CV mới của bạn để ứng tuyển các công việc.
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useProfile } from '../composables/useProfile'
import { useToastStore } from '@/stores/toastStore'
import BaseButton from '@/components/BaseButton.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { ArrowLeft, FileText, Upload, Trash2 } from 'lucide-vue-next'

const toastStore = useToastStore()
const { profile, loading, error, fetchProfile, uploadCv, setDefaultCv, deleteCv } = useProfile()

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'

onMounted(async () => {
  await fetchProfile()
})

const getFullUrl = (url?: string): string => {
  if (!url) return ''
  return url.startsWith('http') ? url : `${BASE_URL}${url.startsWith('/') ? '' : '/'}${url}`
}

const formatBytes = (bytes: number, decimals = 2) => {
  if (bytes === 0) return '0 Bytes'
  const k = 1024
  const dm = decimals < 0 ? 0 : decimals
  const sizes = ['Bytes', 'KB', 'MB', 'GB']
  const i = Math.floor(Math.log(bytes) / Math.log(k))
  return parseFloat((bytes / Math.pow(k, i)).toFixed(dm)) + ' ' + sizes[i]
}

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return new Intl.DateTimeFormat('vi-VN', {
    year: 'numeric', month: 'short', day: 'numeric'
  }).format(date)
}

const handleUploadCv = async (event: Event) => {
  const target = event.target as HTMLInputElement
  if (target.files && target.files.length > 0) {
    const file = target.files[0]
    
    // Client-side validation
    if (file.size > 10 * 1024 * 1024) {
      toastStore.error('Dung lượng tệp tải lên vượt quá giới hạn 10MB')
      target.value = ''
      return
    }
    
    const validExtensions = ['.pdf', '.doc', '.docx']
    const fileName = file.name.toLowerCase()
    if (!validExtensions.some(ext => fileName.endsWith(ext))) {
      toastStore.error('Chỉ chấp nhận các định dạng tệp .pdf, .doc, hoặc .docx')
      target.value = ''
      return
    }

    const success = await uploadCv(file)
    if (success) {
      toastStore.success('Tải lên tệp CV thành công!')
    } else {
      toastStore.error(error.value || 'Không thể tải lên tệp CV. Vui lòng thử lại.')
    }
    target.value = ''
  }
}

const handleSetDefault = async (cvId: string) => {
  const success = await setDefaultCv(cvId)
  if (success) {
    toastStore.success('Đặt CV mặc định thành công!')
  } else {
    toastStore.error(error.value || 'Không thể cài đặt CV mặc định.')
  }
}

const handleDeleteCv = async (cvId: string) => {
  if (window.confirm('Bạn có chắc chắn muốn xóa hồ sơ CV này? Thao tác này không thể hoàn tác.')) {
    const success = await deleteCv(cvId)
    if (success) {
      toastStore.success('Xóa CV thành công!')
    } else {
      toastStore.error(error.value || 'Không thể xóa CV. CV có thể đang được sử dụng trong hồ sơ ứng tuyển hoạt động.')
    }
  }
}
</script>
