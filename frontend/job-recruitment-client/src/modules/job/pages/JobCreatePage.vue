<template>
  <div class="bg-slate-50 min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans">
    <div class="max-w-4xl mx-auto space-y-6">
      <!-- Header -->
      <div class="border-b border-slate-200 pb-6">
        <router-link to="/employer/jobs" class="inline-flex items-center gap-2 text-sm font-semibold text-slate-500 hover:text-blue-600 transition-colors mb-3">
          <ArrowLeft class="w-4 h-4" />
          <span>Quản lý việc làm</span>
        </router-link>
        <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight">Đăng tin tuyển dụng mới</h1>
        <p class="text-sm text-slate-500 mt-1">Điền đầy đủ thông tin để tiếp cận và thu hút những ứng viên tiềm năng nhất</p>
      </div>

      <form class="space-y-6" @submit.prevent="handleSubmit">
        <!-- Company Selection -->
        <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm">
          <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider mb-4 border-b border-slate-100 pb-3 flex items-center gap-2">
            <Building2 class="w-5 h-5 text-blue-600" />
            <span>Thông tin công ty đăng tuyển</span>
          </h2>
          <div class="space-y-2">
            <label class="text-xs font-semibold text-slate-700 tracking-wide uppercase">Chọn công ty <span class="text-red-500">*</span></label>
            <div class="relative">
              <select
                v-model="form.companyId"
                class="w-full px-3 py-2.5 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
                required
              >
                <option value="">-- Chọn công ty của bạn --</option>
                <option v-for="c in companies" :key="c.id" :value="c.id">{{ c.name }}</option>
              </select>
              <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
                <ChevronDown class="w-4 h-4" />
              </div>
            </div>
            <span v-if="companies.length === 0" class="text-xs text-slate-400 mt-1 block">
              Bạn chưa đăng ký công ty nào.
              <router-link to="/companies/create" class="text-blue-600 font-bold hover:underline ml-1">Đăng ký công ty ngay &rarr;</router-link>
            </span>
          </div>
        </div>

        <!-- Job Details -->
        <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm space-y-4">
          <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider border-b border-slate-100 pb-3 flex items-center gap-2">
            <Briefcase class="w-5 h-5 text-blue-600" />
            <span>Chi tiết tin tuyển dụng</span>
          </h2>
          
          <BaseInput
            v-model="form.title"
            label="Tiêu đề tuyển dụng *"
            placeholder="VD: Senior Backend Engineer (NodeJS/Java)"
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

        <!-- Content Rich text replacement -->
        <div class="bg-white border border-slate-200 rounded-xl p-6 shadow-sm space-y-4">
          <h2 class="text-sm font-bold text-slate-800 uppercase tracking-wider border-b border-slate-100 pb-3 flex items-center gap-2">
            <FileText class="w-5 h-5 text-blue-600" />
            <span>Nội dung mô tả công việc</span>
          </h2>
          
          <BaseTextarea
            v-model="form.description"
            label="Mô tả công việc"
            placeholder="Mô tả chi tiết các đầu việc, vai trò, trách nhiệm hàng ngày..."
            rows="6"
          />
          <BaseTextarea
            v-model="form.requirement"
            label="Yêu cầu ứng viên"
            placeholder="Kỹ năng chuyên môn, kinh nghiệm thực chiến, bằng cấp, thái độ..."
            rows="6"
          />
          <BaseTextarea
            v-model="form.benefit"
            label="Quyền lợi của ứng viên"
            placeholder="Chính sách lương thưởng, chế độ bảo hiểm, lộ trình đào tạo thăng tiến..."
            rows="5"
          />
        </div>

        <!-- Error alert -->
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
              <Plus class="w-4 h-4 mr-1.5" />
            </template>
            Tạo tin tuyển dụng
          </BaseButton>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { companyApi } from '@/modules/company/api/companyApi'
import { skillApi } from '@/modules/profile/api/skillApi'
import { useJobSearch } from '../composables/useJobSearch'
import { useJobManagement } from '../composables/useJobManagement'
import type { CreateJobRequest } from '../types/Job'
import type { CompanyResponse } from '@/modules/company/types/Company'
import BaseButton from '@/components/BaseButton.vue'
import BaseInput from '@/components/BaseInput.vue'
import BaseTextarea from '@/components/BaseTextarea.vue'
import { ArrowLeft, Building2, Briefcase, ChevronDown, Target, FileText, Plus } from 'lucide-vue-next'

const { loading, error, createJob } = useJobManagement()

interface SkillItem { id: number; name: string }
const companies = ref<CompanyResponse[]>([])
const allSkills = ref<SkillItem[]>([])

const form = ref<CreateJobRequest & { skillIds: number[] }>({
  companyId: '',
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

onMounted(async () => {
  try {
    const [compRes, skillRes] = await Promise.all([
      companyApi.getMine(),
      skillApi.getAll()
    ])
    companies.value = compRes.data.data || []
    allSkills.value = skillRes.data.data || []
  } catch {}
})

async function handleSubmit() {
  if (salaryError.value) return
  await createJob({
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
}
</script>
