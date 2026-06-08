<template>
  <div class="max-w-4xl mx-auto py-10 px-4 font-sans">
    <!-- Loading -->
    <div v-if="loading && !profile" class="flex justify-center items-center py-20">
      <LoadingSpinner size="lg" />
    </div>

    <div v-else-if="profile" class="space-y-6 animate-fade-in">
      <!-- Profile Header Card -->
      <div class="bg-white rounded-xl border border-slate-200 p-6 md:p-8 shadow-sm flex flex-col md:flex-row gap-6 items-center md:items-start">
        <!-- Avatar Section -->
        <div class="flex-shrink-0 flex flex-col items-center gap-3">
          <div class="w-32 h-32 rounded-full bg-slate-100 overflow-hidden relative group border-4 border-white shadow-md flex items-center justify-center">
            <img v-if="profile.avatarUrl" :src="fullAvatarUrl" class="w-full h-full object-cover" />
            <div v-else class="w-full h-full flex items-center justify-center bg-blue-50 text-blue-400">
              <User class="w-16 h-16" />
            </div>
            <label class="absolute inset-0 bg-black/60 opacity-0 group-hover:opacity-100 flex flex-col items-center justify-center text-white cursor-pointer transition-opacity duration-200 text-xs font-semibold gap-1">
              <Camera class="w-5 h-5" />
              <span>Thay đổi</span>
              <input type="file" class="hidden" accept="image/jpeg,image/png" @change="onAvatarChange" />
            </label>
          </div>
        </div>

        <!-- User Information -->
        <div class="flex-grow text-center md:text-left space-y-4">
          <div class="flex flex-col md:flex-row justify-between items-center md:items-start gap-4">
            <div>
              <h1 class="text-2xl font-bold text-slate-800 tracking-tight">{{ profile.fullName }}</h1>
              <p class="text-sm text-slate-500 mt-1 flex items-center gap-1.5 justify-center md:justify-start">
                <Mail class="w-4 h-4 text-slate-400" />
                {{ profile.email }}
              </p>
            </div>
            <BaseButton variant="outline" size="sm" @click="isEditing = true" class="cursor-pointer">
              <template #icon-left>
                <Edit3 class="w-4 h-4 mr-1.5" />
              </template>
              Chỉnh sửa thông tin
            </BaseButton>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4 text-sm border-t border-slate-100 pt-4">
            <div class="flex items-center gap-2.5 text-slate-600 justify-center md:justify-start">
              <Phone class="w-4 h-4 text-slate-400" />
              <div>
                <span class="block text-[10px] font-bold text-slate-400 uppercase tracking-wider">Số điện thoại</span>
                <span class="font-medium text-slate-700">{{ profile.phoneNumber || 'Chưa cung cấp' }}</span>
              </div>
            </div>
            <div class="flex items-start gap-2.5 text-slate-600 justify-center md:justify-start">
              <MapPin class="w-4 h-4 text-slate-400 mt-0.5" />
              <div>
                <span class="block text-[10px] font-bold text-slate-400 uppercase tracking-wider">Địa chỉ</span>
                <span class="font-medium text-slate-700">{{ profile.address || 'Chưa cung cấp' }}</span>
              </div>
            </div>
            <div class="flex items-center gap-2.5 text-slate-600 justify-center md:justify-start">
              <Briefcase class="w-4 h-4 text-slate-400" />
              <div>
                <span class="block text-[10px] font-bold text-slate-400 uppercase tracking-wider">Kinh nghiệm</span>
                <span class="font-medium text-slate-700">{{ profile.experienceYear }} năm làm việc</span>
              </div>
            </div>
            <div class="flex items-center gap-2.5 text-slate-600 justify-center md:justify-start">
              <CircleDollarSign class="w-4 h-4 text-slate-400" />
              <div>
                <span class="block text-[10px] font-bold text-slate-400 uppercase tracking-wider">Mức lương mong muốn</span>
                <span class="font-medium text-slate-700">{{ profile.expectedSalary ? `$${profile.expectedSalary}` : 'Chưa cung cấp' }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Professional Summary Card -->
      <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
        <h2 class="text-base font-bold text-slate-800 mb-3 flex items-center gap-2">
          <FileText class="w-5 h-5 text-blue-600" />
          <span>Giới thiệu bản thân</span>
        </h2>
        <p class="text-sm text-slate-600 leading-relaxed whitespace-pre-line">
          {{ profile.summary || 'Chưa cập nhật thông tin giới thiệu.' }}
        </p>
      </div>

      <!-- Education & Experience Card -->
      <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
        <h2 class="text-base font-bold text-slate-800 mb-4 flex items-center gap-2">
          <GraduationCap class="w-5 h-5 text-blue-600" />
          <span>Kinh nghiệm & Học vấn</span>
        </h2>
        <div class="space-y-6">
          <div>
            <h3 class="text-sm font-bold text-slate-700">Kinh nghiệm làm việc</h3>
            <p class="text-sm text-slate-600 whitespace-pre-line mt-1.5 bg-slate-50 p-4 rounded-lg border border-slate-100">
              {{ profile.experience || 'Chưa cung cấp kinh nghiệm.' }}
            </p>
          </div>
          <div class="border-t border-slate-100 pt-4">
            <h3 class="text-sm font-bold text-slate-700">Học vấn</h3>
            <p class="text-sm text-slate-600 whitespace-pre-line mt-1.5 bg-slate-50 p-4 rounded-lg border border-slate-100">
              {{ profile.education || 'Chưa cung cấp học vấn.' }}
            </p>
          </div>
        </div>
      </div>

      <!-- Skills Card -->
      <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
        <h2 class="text-base font-bold text-slate-800 mb-4 flex items-center gap-2">
          <Settings2 class="w-5 h-5 text-blue-600" />
          <span>Kỹ năng cá nhân</span>
        </h2>
        <div class="flex flex-wrap gap-2 mb-6">
          <span
            v-for="skill in profile.skills"
            :key="skill.id"
            class="inline-flex items-center gap-1.5 text-xs font-semibold bg-blue-50 text-blue-700 px-3 py-1.5 rounded-lg border border-blue-100/50"
          >
            {{ skill.name }}
            <button
              @click="handleRemoveSkill(skill.id)"
              class="text-blue-400 hover:text-blue-600 p-0.5 rounded hover:bg-blue-100 transition-colors cursor-pointer"
            >
              <X class="w-3 h-3" />
            </button>
          </span>
          <p v-if="profile.skills.length === 0" class="text-slate-400 text-sm italic">Chưa thêm kỹ năng nào.</p>
        </div>

        <div class="flex gap-2 max-w-md">
          <div class="relative flex-grow">
            <select
              v-model="selectedSkillId"
              class="w-full px-3.5 py-2.5 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800 appearance-none cursor-pointer"
            >
              <option value="">Chọn một kỹ năng để thêm...</option>
              <option v-for="skill in availableSkills" :key="skill.id" :value="skill.id">
                {{ skill.name }}
              </option>
            </select>
            <div class="pointer-events-none absolute inset-y-0 right-0 flex items-center px-3 text-slate-400">
              <ChevronDown class="w-4 h-4" />
            </div>
          </div>
          <BaseButton variant="primary" size="md" @click="handleAddSkill" :disabled="!selectedSkillId" class="cursor-pointer">
            <template #icon-left>
              <Plus class="w-4 h-4 mr-1.5" />
            </template>
            Thêm
          </BaseButton>
        </div>
      </div>

      <!-- CV Management Link Section -->
      <div class="flex justify-end pt-4" v-if="profile">
        <router-link to="/profile/cv" class="inline-flex items-center gap-1.5 text-sm font-bold text-blue-600 hover:text-blue-700 transition-colors">
          <span>Quản lý hồ sơ CV của tôi</span>
          <ArrowRight class="w-4 h-4" />
        </router-link>
      </div>
    </div>

    <!-- Edit Profile Modal -->
    <BaseModal
      v-if="profile"
      v-model="isEditing"
      title="Chỉnh sửa thông tin cá nhân"
      size="xl"
    >
      <form @submit.prevent="handleUpdateProfile" class="space-y-4">
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <BaseInput
            v-model="editForm.fullName"
            label="Họ và tên *"
            required
            placeholder="Nguyen Van A"
          />
          <BaseInput
            v-model="editForm.phoneNumber"
            label="Số điện thoại"
            placeholder="0912345678"
          />
        </div>

        <BaseInput
          v-model="editForm.address"
          label="Địa chỉ cư trú"
          placeholder="Hà Nội, Việt Nam"
        />

        <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <BaseInput
            v-model.number="editForm.experienceYear"
            type="number"
            min="0"
            label="Số năm kinh nghiệm *"
            required
          />
          <BaseInput
            v-model.number="editForm.expectedSalary"
            type="number"
            min="0"
            step="100"
            label="Mức lương mong muốn ($)"
            placeholder="VD: 1000"
          />
        </div>

        <BaseTextarea
          v-model="editForm.summary"
          label="Giới thiệu ngắn về bản thân"
          placeholder="Mô tả tóm tắt kỹ năng nổi bật..."
          rows="3"
        />

        <BaseTextarea
          v-model="editForm.experience"
          label="Kinh nghiệm làm việc chi tiết"
          placeholder="Các dự án và công ty đã làm..."
          rows="3"
        />

        <BaseTextarea
          v-model="editForm.education"
          label="Học vấn"
          placeholder="Trường đại học, bằng cấp, chứng chỉ..."
          rows="3"
        />
      </form>

      <template #footer>
        <BaseButton variant="outline" size="sm" @click="isEditing = false" class="cursor-pointer">
          Hủy bỏ
        </BaseButton>
        <BaseButton variant="primary" size="sm" @click="handleUpdateProfile" :loading="loading" class="cursor-pointer">
          Lưu thay đổi
        </BaseButton>
      </template>
    </BaseModal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, reactive, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useProfile } from '../composables/useProfile'
import type { UpdateProfileRequest } from '../types/Profile'
import { useToastStore } from '@/stores/toastStore'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import EmptyState from '@/components/EmptyState.vue'
import BaseButton from '@/components/BaseButton.vue'
import BaseInput from '@/components/BaseInput.vue'
import BaseTextarea from '@/components/BaseTextarea.vue'
import BaseModal from '@/components/BaseModal.vue'
import {
  User,
  Camera,
  Mail,
  Phone,
  MapPin,
  Briefcase,
  CircleDollarSign,
  FileText,
  GraduationCap,
  Settings2,
  X,
  Plus,
  ChevronDown,
  ArrowRight,
  Edit3,
  ArrowLeft
} from 'lucide-vue-next'

const router = useRouter()
const toastStore = useToastStore()

const {
  profile,
  loading,
  error,
  allSkills,
  fetchProfile,
  updateProfile,
  uploadAvatar,
  addSkill,
  removeSkill,
  fetchAllSkills
} = useProfile()

const isEditing = ref(false)
const selectedSkillId = ref<number | ''>('')
const editForm = reactive<UpdateProfileRequest>({
  fullName: '',
  phoneNumber: '',
  summary: '',
  education: '',
  experience: '',
  experienceYear: 0,
  expectedSalary: undefined,
  address: ''
})

const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace('/api', '') || 'http://localhost:5000'
const fullAvatarUrl = computed(() => {
  if (!profile.value?.avatarUrl) return ''
  return profile.value.avatarUrl.startsWith('http')
    ? profile.value.avatarUrl
    : `${BASE_URL}${profile.value.avatarUrl}`
})

const availableSkills = computed(() => {
  if (!profile.value) return allSkills.value
  const profileSkillIds = profile.value.skills.map(s => s.id)
  return allSkills.value.filter(s => !profileSkillIds.includes(s.id))
})

watch(profile, (newProfile) => {
  if (newProfile) {
    editForm.fullName = newProfile.fullName
    editForm.phoneNumber = newProfile.phoneNumber || ''
    editForm.summary = newProfile.summary || ''
    editForm.education = newProfile.education || ''
    editForm.experience = newProfile.experience || ''
    editForm.experienceYear = newProfile.experienceYear
    editForm.expectedSalary = newProfile.expectedSalary
    editForm.address = newProfile.address || ''
  }
}, { immediate: true })

onMounted(async () => {
  await Promise.all([
    fetchProfile(),
    fetchAllSkills()
  ])
})

const onAvatarChange = async (event: Event) => {
  const target = event.target as HTMLInputElement
  if (target.files && target.files.length > 0) {
    const file = target.files[0]
    if (file.size > 5 * 1024 * 1024) {
      toastStore.error('Dung lượng ảnh đại diện không vượt quá 5MB')
      return
    }
    const success = await uploadAvatar(file)
    if (success) {
      toastStore.success('Cập nhật ảnh đại diện thành công!')
    } else {
      toastStore.error(error.value || 'Không thể cập nhật ảnh đại diện')
    }
  }
}

const handleUpdateProfile = async () => {
  if (!editForm.fullName || editForm.experienceYear < 0) {
    toastStore.error('Họ tên và số năm kinh nghiệm là bắt buộc')
    return
  }

  const success = await updateProfile(editForm)
  if (success) {
    isEditing.value = false
    toastStore.success('Cập nhật thông tin cá nhân thành công!')
  } else {
    toastStore.error(error.value || 'Có lỗi xảy ra khi cập nhật thông tin')
  }
}

const handleAddSkill = async () => {
  if (selectedSkillId.value) {
    const success = await addSkill(selectedSkillId.value as number)
    if (success) {
      selectedSkillId.value = ''
      toastStore.success('Thêm kỹ năng thành công!')
    } else {
      toastStore.error(error.value || 'Không thể thêm kỹ năng')
    }
  }
}

const handleRemoveSkill = async (skillId: number) => {
  if (window.confirm('Bạn có chắc chắn muốn xóa kỹ năng này khỏi hồ sơ?')) {
    const success = await removeSkill(skillId)
    if (success) {
      toastStore.success('Đã xóa kỹ năng khỏi hồ sơ!')
    } else {
      toastStore.error(error.value || 'Không thể xóa kỹ năng')
    }
  }
}
</script>
