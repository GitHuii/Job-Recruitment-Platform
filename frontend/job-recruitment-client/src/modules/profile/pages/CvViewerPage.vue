<template>
  <div class="flex flex-col h-screen bg-slate-900 text-white font-sans">
    <!-- Header -->
    <div class="bg-slate-800 border-b border-slate-700 px-6 py-4 flex items-center justify-between shadow-md shrink-0">
      <div class="flex items-center gap-3">
        <button @click="goBack" class="p-2 text-slate-400 hover:text-white rounded-lg hover:bg-slate-700 transition-colors cursor-pointer">
          <ArrowLeft class="w-5 h-5" />
        </button>
        <div>
          <h1 class="text-sm font-bold truncate max-w-md">{{ fileName || 'Đang tải tài liệu...' }}</h1>
          <p class="text-[10px] text-slate-400 uppercase tracking-wider font-semibold mt-0.5">Trình xem CV bảo mật</p>
        </div>
      </div>
      <div class="flex items-center gap-2" v-if="blobUrl">
        <a :href="blobUrl" :download="fileName" class="bg-blue-600 hover:bg-blue-700 text-white text-xs font-bold px-4 py-2 rounded-lg flex items-center gap-1.5 transition-colors cursor-pointer shadow-md shadow-blue-500/15">
          <Download class="w-4 h-4" />
          <span>Tải xuống</span>
        </a>
      </div>
    </div>

    <!-- Viewer Body -->
    <div class="flex-grow relative overflow-hidden flex items-center justify-center">
      <!-- Loading -->
      <div v-if="loading" class="flex flex-col items-center gap-3 text-slate-400">
        <LoadingSpinner size="lg" />
        <p class="text-sm">Đang tải và giải mã tài liệu bảo mật...</p>
      </div>

      <!-- Error -->
      <div v-else-if="error" class="max-w-md text-center p-6 space-y-4">
        <div class="w-12 h-12 rounded-full bg-red-500/10 border border-red-500/20 flex items-center justify-center mx-auto text-red-500">
          <AlertCircle class="w-6 h-6" />
        </div>
        <h2 class="text-lg font-bold">Không thể hiển thị tài liệu</h2>
        <p class="text-sm text-slate-400 leading-relaxed">{{ error }}</p>
        <BaseButton variant="primary" size="sm" @click="goBack" class="cursor-pointer">
          Quay lại
        </BaseButton>
      </div>

      <!-- PDF Iframe -->
      <iframe
        v-else-if="blobUrl && isPdf"
        :src="blobUrl"
        class="w-full h-full border-none"
      ></iframe>

      <!-- Non-PDF (DOCX) Download Trigger -->
      <div v-else class="max-w-md text-center p-6 space-y-4 bg-slate-800 border border-slate-700 rounded-2xl">
        <div class="w-12 h-12 rounded-full bg-blue-500/10 border border-blue-500/20 flex items-center justify-center mx-auto text-blue-500">
          <FileText class="w-6 h-6" />
        </div>
        <h2 class="text-lg font-bold">Tài liệu Word (.doc/.docx)</h2>
        <p class="text-sm text-slate-400 leading-relaxed">
          Tài liệu này ở định dạng tài liệu Word và không thể xem trực tiếp trên trình duyệt. Bạn có muốn tải xuống để xem?
        </p>
        <div class="flex justify-center gap-3 pt-2">
          <BaseButton variant="outline" size="sm" @click="goBack" class="cursor-pointer">
            Quay lại
          </BaseButton>
          <a :href="blobUrl" :download="fileName" class="bg-blue-600 hover:bg-blue-700 text-white text-xs font-bold px-4 py-2 rounded-lg flex items-center gap-1.5 transition-colors cursor-pointer">
            <Download class="w-4 h-4" />
            <span>Tải xuống ngay</span>
          </a>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { profileApi } from '../api/profileApi'
import BaseButton from '@/components/BaseButton.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { ArrowLeft, Download, AlertCircle, FileText } from 'lucide-vue-next'

const route = useRoute()
const router = useRouter()

const fileName = ref<string>('')
const blobUrl = ref<string>('')
const isPdf = ref<boolean>(true)
const loading = ref<boolean>(true)
const error = ref<string | null>(null)

onMounted(async () => {
  const id = route.params.id as string
  if (!id) {
    error.value = 'Mã hồ sơ không hợp lệ.'
    loading.value = false
    return
  }

  try {
    const res = await profileApi.viewCv(id)
    
    // Get file name from response headers Content-Disposition if present, or fallback
    const disposition = res.headers['content-disposition']
    let name = 'CV-Document'
    if (disposition && disposition.indexOf('filename=') !== -1) {
      const match = disposition.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/)
      if (match && match[1]) {
        name = match[1].replace(/['"]/g, '')
      }
    }
    fileName.value = decodeURIComponent(name)

    // Check if PDF based on response Content-Type or file extension
    const contentType = res.headers['content-type'] || ''
    isPdf.value = contentType.includes('application/pdf') || fileName.value.toLowerCase().endsWith('.pdf')

    // Create secure Blob URL
    const blob = new Blob([res.data], { type: contentType || 'application/octet-stream' })
    blobUrl.value = URL.createObjectURL(blob)
  } catch (err: any) {
    console.error('Failed to view CV:', err)
    error.value = 'Bạn không có quyền truy cập hồ sơ này hoặc tài liệu đã bị xóa.'
  } finally {
    loading.value = false
  }
})

onUnmounted(() => {
  // Revoke Blob URL to free memory
  if (blobUrl.value) {
    URL.revokeObjectURL(blobUrl.value)
  }
})

function goBack() {
  router.back()
}
</script>
