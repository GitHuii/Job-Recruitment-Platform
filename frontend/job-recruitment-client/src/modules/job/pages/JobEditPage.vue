<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-4xl mx-auto space-y-6">
      <div v-if="loadingJob" class="bg-white border border-slate-200 rounded-xl p-8 h-96 animate-pulse space-y-4">
        <div class="h-6 bg-slate-100 rounded-full w-1/4"></div>
        <div class="h-8 bg-slate-100 rounded-full w-2/3"></div>
      </div>

      <template v-else-if="job">
        <!-- Header -->
        <div class="border-b border-slate-200 pb-6 flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
          <div>
            <router-link to="/employer/jobs" class="inline-flex items-center gap-2 text-sm font-semibold text-slate-500 hover:text-blue-600 transition-colors mb-3">
              <ArrowLeft class="w-4 h-4" />
              <span>Quản lý việc làm</span>
            </router-link>
            <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight">Chỉnh sửa tin tuyển dụng</h1>
            <p class="text-sm text-slate-500 mt-1">{{ job.title }}</p>
          </div>
          <div class="flex items-center gap-2.5 flex-wrap">
            <BaseBadge :variant="statusBadgeVariant(job.status)">
              {{ statusLabel }}
            </BaseBadge>
            <BaseButton
              v-if="job.status === 0"
              variant="primary"
              size="sm"
              @click="handlePublish"
              :disabled="actionLoading"
              class="cursor-pointer"
            >
              <template #icon-left>
                <Send class="w-4 h-4 mr-1.5" />
              </template>
              Phát hành tin
            </BaseButton>
            <BaseButton
              v-if="job.status === 1"
              variant="danger"
              size="sm"
              @click="handleClose"
              :disabled="actionLoading"
              class="cursor-pointer"
            >
              <template #icon-left>
                <Lock class="w-4 h-4 mr-1.5" />
              </template>
              Đóng tuyển dụng
            </BaseButton>
          </div>
        </div>

        <form class="space-y-6" @submit.prevent="handleSubmit">
          <!-- Job Details -->
          <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm space-y-4">
            <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider border-b border-slate-100 pb-3 flex items-center gap-2">
              <Briefcase class="w-5 h-5 text-blue-600" />
              <span>Chi tiết tin tuyển dụng</span>
            </h2>
            
            <BaseInput
              v-model="form.title"
              label="Tiêu đề tuyển dụng *"
              placeholder="VD: Senior Backend Engineer"
              required
              maxlength="255"
            />

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <BaseInput
                v-model="form.location"
                label="Địa điểm làm việc"
                placeholder="VD: Hà Nội, TP.HCM, Remote..."
                maxlength="255"
              />
              <BaseInput
                v-model.number="form.quantity"
                type="number"
                min="1"
                label="Số lượng tuyển dụng"
                placeholder="VD: 3"
              />
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <BaseInput
                v-model.number="form.salaryMin"
                type="number"
                min="0"
                label="Mức lương tối thiểu (VNĐ)"
                placeholder="VD: 15000000"
              />
              <BaseInput
                v-model.number="form.salaryMax"
                type="number"
                min="0"
                label="Mức lương tối đa (VNĐ)"
                placeholder="VD: 30000000"
              />
            </div>
            <p v-if="salaryError" class="text-xs text-red-600 font-semibold mt-1">{{ salaryError }}</p>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <BaseInput
                v-model.number="form.experienceYear"
                type="number"
                min="0"
                label="Số năm kinh nghiệm yêu cầu *"
                required
              />
              <BaseInput
                v-model="form.expiredDate"
                type="date"
                :min="minDate"
                label="Hạn nộp hồ sơ ứng tuyển *"
                required
              />
            </div>
          </div>

          <!-- Skills -->
          <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm">
            <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider mb-4 border-b border-slate-100 pb-3 flex items-center gap-2">
              <Target class="w-5 h-5 text-blue-600" />
              <span>Kỹ năng yêu cầu tuyển dụng</span>
            </h2>
            <div class="flex flex-wrap gap-2.5">
              <label
                v-for="skill in allSkills"
                :key="skill.id"
                class="flex items-center gap-2 px-3.5 py-2 rounded-lg border border-slate-200 text-sm font-semibold transition-all cursor-pointer bg-slate-50/50 text-slate-600 hover:bg-slate-50 hover:border-slate-300"
                :class="[form.skillIds.includes(skill.id) ? 'bg-blue-50 border-blue-300 text-blue-700' : '']"
              >
                <input
                  type="checkbox"
                  :value="skill.id"
                  v-model="form.skillIds"
                  class="rounded border-slate-300 text-blue-600 focus:ring-blue-500 accent-blue-600"
                />
                <span>{{ skill.name }}</span>
              </label>
            </div>
          </div>

          <!-- Content -->
          <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm space-y-4">
            <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider border-b border-slate-100 pb-3 flex items-center gap-2">
              <FileText class="w-5 h-5 text-blue-600" />
              <span>Nội dung mô tả công việc</span>
            </h2>
            
            <BaseTextarea
              v-model="form.description"
              label="Mô tả công việc"
              rows="6"
            />
            <BaseTextarea
              v-model="form.requirement"
              label="Yêu cầu ứng viên"
              rows="6"
            />
            <BaseTextarea
              v-model="form.benefit"
              label="Quyền lợi ứng viên"
              rows="5"
            />
          </div>

          <!-- Error Alert -->
          <div v-if="error" class="bg-red-50 border border-red-100 rounded-xl p-4 text-red-800 text-sm font-medium">
            {{ error }}
          </div>

          <!-- Form Actions -->
          <div class="flex items-center justify-end gap-3 pt-4 border-t border-slate-200 pb-10">
            <BaseButton variant="outline" size="md" @click="$router.push('/employer/jobs')" class="cursor-pointer">
              Hủy bỏ
            </BaseButton>
            <BaseButton type="submit" variant="primary" size="md" :loading="loading" class="cursor-pointer">
              <template #icon-left>
                <Save class="w-4.5 h-4.5 mr-1.5" />
              </template>
              Lưu thay đổi
            </BaseButton>
          </div>
        </form>
      </template>

      <div v-else class="py-12">
        <EmptyState
          title="Không tìm thấy việc làm"
          description="Đường dẫn tuyển dụng không tồn tại hoặc đã bị xóa khỏi hệ thống."
          iconType="briefcase"
        >
          <BaseButton variant="primary" size="sm" @click="$router.push('/employer/jobs')" class="mt-4 cursor-pointer">
            Quay lại danh sách
          </BaseButton>
        </EmptyState>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import { jobApi } from '../api/jobApi'
import { skillApi } from '@/modules/profile/api/skillApi'
import { useJobManagement } from '../composables/useJobManagement'
import type { JobDetailResponse, UpdateJobRequest } from '../types/Job'
import BaseButton from '@/components/BaseButton.vue'
import BaseInput from '@/components/BaseInput.vue'
import BaseTextarea from '@/components/BaseTextarea.vue'
import BaseBadge from '@/components/BaseBadge.vue'
import EmptyState from '@/components/EmptyState.vue'
import { ArrowLeft, Send, Lock, Briefcase, Target, FileText, Save } from 'lucide-vue-next'

const route = useRoute()
const { loading, error, updateJob, publishJob, closeJob } = useJobManagement()

interface SkillItem { id: number; name: string }
const job = ref<JobDetailResponse | null>(null)
const loadingJob = ref(true)
const actionLoading = ref(false)
const allSkills = ref<SkillItem[]>([])

const form = ref<UpdateJobRequest & { skillIds: number[] }>({
  title: '',
  description: '',
  requirement: '',
  benefit: '',
  salaryMin: undefined,
  salaryMax: undefined,
  location: '',
  experienceYear: 0,
  quantity: undefined,
  expiredDate: '',
  skillIds: [],
})

const minDate = new Date(Date.now() + 86400000).toISOString().split('T')[0]

const salaryError = computed(() => {
  if (form.value.salaryMin && form.value.salaryMax && form.value.salaryMin > form.value.salaryMax) {
    return 'Lương tối thiểu không được lớn hơn lương tối đa'
  }
  return null
})

const statusLabel = computed(() => {
  if (!job.value) return ''
  return ['Bản nháp', 'Đang đăng tuyển', 'Đã đóng'][job.value.status] || ''
})

function statusBadgeVariant(status: number): 'neutral' | 'success' | 'danger' | 'warning' | 'primary' | 'info' {
  return (['neutral', 'success', 'danger'] as const)[status] || 'neutral'
}

onMounted(async () => {
  try {
    const id = route.params.id as string
    const [jobRes, skillRes] = await Promise.all([
      jobApi.getById(id),
      skillApi.getAll()
    ])
    job.value = jobRes.data.data
    allSkills.value = skillRes.data.data || []

    if (job.value) {
      form.value = {
        title: job.value.title,
        description: job.value.description || '',
        requirement: job.value.requirement || '',
        benefit: job.value.benefit || '',
        salaryMin: job.value.salaryMin,
        salaryMax: job.value.salaryMax,
        location: job.value.location || '',
        experienceYear: job.value.experienceYear,
        quantity: job.value.quantity,
        expiredDate: job.value.expiredDate.split('T')[0],
        skillIds: job.value.skills.map((s) => s.id),
      }
    }
  } catch (e) {
    console.error(e)
  } finally {
    loadingJob.value = false
  }
})

async function handleSubmit() {
  if (!job.value || salaryError.value) return
  await updateJob(job.value.id, {
    ...form.value,
    skillIds: form.value.skillIds?.length ? form.value.skillIds : undefined,
    salaryMin: form.value.salaryMin || undefined,
    salaryMax: form.value.salaryMax || undefined,
    quantity: form.value.quantity || undefined,
    description: form.value.description || undefined,
    requirement: form.value.requirement || undefined,
    benefit: form.value.benefit || undefined,
    location: form.value.location || undefined,
  })
  // Reload
  const res = await jobApi.getById(job.value.id)
  job.value = res.data.data
}

async function handlePublish() {
  if (!job.value) return
  actionLoading.value = true
  try {
    await publishJob(job.value.id)
    job.value.status = 1
  } finally {
    actionLoading.value = false
  }
}

async function handleClose() {
  if (!job.value) return
  actionLoading.value = true
  try {
    await closeJob(job.value.id)
    job.value.status = 2
  } finally {
    actionLoading.value = false
  }
}
</script>
