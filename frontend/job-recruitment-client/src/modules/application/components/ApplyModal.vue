<template>
  <BaseModal
    v-model="localIsOpen"
    :title="`Ứng tuyển vị trí: ${jobTitle}`"
    size="md"
  >
    <!-- Error alert -->
    <div v-if="error" class="mb-4 flex items-start gap-3 bg-red-50 border border-red-100 rounded-xl p-4 text-red-800 text-xs">
      <AlertCircle class="w-4.5 h-4.5 text-red-500 flex-shrink-0 mt-0.5" />
      <p class="font-medium">{{ error }}</p>
    </div>

    <!-- CV Selection -->
    <div class="space-y-1.5 mb-4">
      <label class="text-xs font-semibold text-slate-700 tracking-wide uppercase">Chọn CV ứng tuyển <span class="text-red-500">*</span></label>
      <div v-if="loadingCvs" class="text-slate-400 text-xs italic">Đang tải danh sách CV...</div>
      <div v-else-if="cvs.length === 0" class="p-3 bg-red-50 border border-red-100 rounded-lg text-red-700 text-xs leading-normal">
        Bạn chưa có CV nào. Hãy <router-link to="/profile" class="text-blue-600 font-bold hover:underline">tải lên CV</router-link> trong trang hồ sơ trước khi ứng tuyển.
      </div>
      <div class="relative" v-else>
        <select
          id="cvSelect"
          v-model="selectedCvId"
          class="w-full px-3 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
          required
        >
          <option value="" disabled>-- Chọn CV của bạn --</option>
          <option v-for="cv in cvs" :key="cv.id" :value="cv.id">
            {{ cv.fileName }} {{ cv.isDefault ? '(Mặc định)' : '' }}
          </option>
        </select>
        <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
          <ChevronDown class="w-4 h-4" />
        </div>
      </div>
    </div>

    <!-- Cover Letter -->
    <BaseTextarea
      v-model="coverLetter"
      label="Thư giới thiệu (Cover Letter)"
      placeholder="Giới thiệu bản thân và lý do bạn phù hợp với công việc này..."
      rows="5"
    />

    <template #footer>
      <BaseButton variant="outline" size="sm" @click="close" :disabled="submitting" class="cursor-pointer">
        Hủy bỏ
      </BaseButton>
      <BaseButton variant="primary" size="sm" @click="handleSubmit" :disabled="!selectedCvId" :loading="submitting" class="cursor-pointer">
        Nộp hồ sơ
      </BaseButton>
    </template>
  </BaseModal>
</template>

<script setup lang="ts">
import { ref, watch, computed } from 'vue'
import { profileApi } from '@/modules/profile/api/profileApi'
import { applicationApi } from '../api/applicationApi'
import BaseModal from '@/components/BaseModal.vue'
import BaseButton from '@/components/BaseButton.vue'
import BaseTextarea from '@/components/BaseTextarea.vue'
import { AlertCircle, ChevronDown } from 'lucide-vue-next'

const props = defineProps<{
  isOpen: boolean
  jobId: string
  jobTitle: string
}>()

const emit = defineEmits<{
  (e: 'close'): void
  (e: 'applied'): void
  (e: 'update:isOpen', value: boolean): void
}>()

const localIsOpen = computed({
  get: () => props.isOpen,
  set: (val) => {
    if (!val) close()
  }
})

const cvs = ref<any[]>([])
const selectedCvId = ref<string>('')
const coverLetter = ref<string>('')
const loadingCvs = ref(false)
const submitting = ref(false)
const error = ref<string | null>(null)

// Watch open state to load CVs
watch(() => props.isOpen, async (newVal) => {
  if (newVal) {
    error.value = null
    coverLetter.value = ''
    selectedCvId.value = ''
    await loadCvs()
  }
})

async function loadCvs() {
  loadingCvs.value = true
  try {
    const res = await profileApi.getCvs()
    cvs.value = res.data.data || []
    
    // Select default CV if available
    const defaultCv = cvs.value.find(c => c.isDefault)
    if (defaultCv) {
      selectedCvId.value = defaultCv.id
    } else if (cvs.value.length > 0) {
      selectedCvId.value = cvs.value[0].id
    }
  } catch (err: any) {
    error.value = 'Không thể tải danh sách CV. Hãy thử lại sau.'
  } finally {
    loadingCvs.value = false
  }
}

function close() {
  if (!submitting.value) {
    emit('close')
  }
}

async function handleSubmit() {
  if (!selectedCvId.value) {
    error.value = 'Vui lòng chọn CV ứng tuyển.'
    return
  }

  submitting.value = true
  error.value = null
  try {
    await applicationApi.apply({
      jobId: props.jobId,
      cvId: selectedCvId.value,
      coverLetter: coverLetter.value
    })
    emit('applied')
    emit('close')
  } catch (err: any) {
    error.value = err?.response?.data?.message || 'Có lỗi xảy ra khi ứng tuyển. Vui lòng thử lại.'
  } finally {
    submitting.value = false
  }
}
</script>
