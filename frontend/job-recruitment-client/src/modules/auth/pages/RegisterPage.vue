<template>
  <div class="min-h-screen flex items-center justify-center bg-slate-50 py-12 px-4 sm:px-6 lg:px-8 font-sans relative">
    <!-- Blurry decorative blobs -->
    <div class="absolute inset-0 overflow-hidden pointer-events-none">
      <div class="absolute -top-40 -right-40 w-96 h-96 bg-blue-600 rounded-full opacity-5 blur-3xl"></div>
      <div class="absolute -bottom-40 -left-40 w-96 h-96 bg-indigo-600 rounded-full opacity-5 blur-3xl"></div>
    </div>

    <div class="relative w-full max-w-lg space-y-8">
      <!-- Brand & Header -->
      <div class="text-center">
        <router-link to="/" class="inline-flex items-center justify-center w-16 h-16 rounded-2xl bg-blue-600 text-white mb-4 shadow-lg shadow-blue-500/25 cursor-pointer">
          <Briefcase class="w-8 h-8" />
        </router-link>
        <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Đăng ký tài khoản</h1>
        <p class="text-sm text-slate-500 mt-2">Bắt đầu kết nối với hàng ngàn cơ hội ngay hôm nay</p>
      </div>

      <!-- Main Register Card -->
      <div class="bg-white border border-slate-200 rounded-2xl p-8 shadow-md">
        <!-- Error Alert -->
        <div v-if="errorMessage" class="mb-6 flex items-start gap-3 bg-red-50 border border-red-100 rounded-xl p-4 text-red-800">
          <AlertCircle class="w-5 h-5 flex-shrink-0 mt-0.5 text-red-500" />
          <div class="text-xs font-medium">{{ errorMessage }}</div>
        </div>

        <!-- Success Alert -->
        <div v-if="successMessage" class="mb-6 flex items-start gap-3 bg-emerald-50 border border-emerald-100 rounded-xl p-4 text-emerald-800">
          <CheckCircle2 class="w-5 h-5 flex-shrink-0 mt-0.5 text-emerald-500" />
          <div class="text-xs font-medium">{{ successMessage }}</div>
        </div>

        <form @submit.prevent="handleRegister" class="space-y-5">
          <!-- Full Name -->
          <BaseInput
            id="register-fullname"
            v-model="form.fullName"
            type="text"
            label="Họ và tên"
            placeholder="Nguyen Van A"
            required
          >
            <template #icon-left>
              <User class="w-4 h-4" />
            </template>
          </BaseInput>

          <!-- Email -->
          <BaseInput
            id="register-email"
            v-model="form.email"
            type="email"
            label="Địa chỉ email"
            placeholder="you@example.com"
            required
          >
            <template #icon-left>
              <Mail class="w-4 h-4" />
            </template>
          </BaseInput>

          <!-- Role -->
          <div class="space-y-2">
            <label class="text-xs font-semibold text-slate-700 tracking-wide uppercase">Tôi muốn đăng ký làm...</label>
            <div class="grid grid-cols-2 gap-3">
              <button
                type="button"
                @click="form.role = 'Candidate'"
                :class="[
                  'py-3 px-4 rounded-xl border text-sm font-semibold transition-all duration-200 flex items-center justify-center gap-2 cursor-pointer',
                  form.role === 'Candidate'
                    ? 'bg-blue-50 border-blue-300 text-blue-700 shadow-xs'
                    : 'bg-slate-50 border-slate-200 text-slate-500 hover:bg-slate-100/70 hover:text-slate-700'
                ]"
              >
                <User class="w-4 h-4" />
                Ứng viên
              </button>
              <button
                type="button"
                @click="form.role = 'Employer'"
                :class="[
                  'py-3 px-4 rounded-xl border text-sm font-semibold transition-all duration-200 flex items-center justify-center gap-2 cursor-pointer',
                  form.role === 'Employer'
                    ? 'bg-blue-50 border-blue-300 text-blue-700 shadow-xs'
                    : 'bg-slate-50 border-slate-200 text-slate-500 hover:bg-slate-100/70 hover:text-slate-700'
                ]"
              >
                <Building2 class="w-4 h-4" />
                Nhà tuyển dụng
              </button>
            </div>
          </div>

          <!-- Password -->
          <BaseInput
            id="register-password"
            v-model="form.password"
            :type="showPassword ? 'text' : 'password'"
            label="Mật khẩu"
            placeholder="Tối thiểu 8 ký tự, chữ hoa, thường & số"
            required
          >
            <template #icon-left>
              <Lock class="w-4 h-4" />
            </template>
            <template #icon-right>
              <span @click.stop="showPassword = !showPassword" class="p-1 hover:text-slate-600 text-slate-400 select-none">
                <Eye v-if="!showPassword" class="w-4 h-4" />
                <EyeOff v-else class="w-4 h-4" />
              </span>
            </template>
          </BaseInput>

          <!-- Confirm Password -->
          <BaseInput
            id="register-confirm-password"
            v-model="form.confirmPassword"
            :type="showConfirmPassword ? 'text' : 'password'"
            label="Xác nhận mật khẩu"
            placeholder="Nhập lại mật khẩu phía trên"
            required
          >
            <template #icon-left>
              <Lock class="w-4 h-4" />
            </template>
            <template #icon-right>
              <span @click.stop="showConfirmPassword = !showConfirmPassword" class="p-1 hover:text-slate-600 text-slate-400 select-none">
                <Eye v-if="!showConfirmPassword" class="w-4 h-4" />
                <EyeOff v-else class="w-4 h-4" />
              </span>
            </template>
          </BaseInput>

          <!-- Submit Button -->
          <BaseButton
            id="register-submit"
            type="submit"
            :loading="isLoading"
            block
            class="mt-6 shadow-md shadow-blue-500/10 cursor-pointer"
          >
            Đăng ký
          </BaseButton>
        </form>

        <div class="relative my-6 flex items-center justify-center">
          <div class="absolute inset-0 flex items-center">
            <div class="w-full border-t border-slate-100"></div>
          </div>
          <span class="relative bg-white px-3 text-xs font-semibold text-slate-400 uppercase tracking-wider">hoặc</span>
        </div>

        <p class="text-center text-sm text-slate-500">
          Bạn đã có tài khoản?
          <router-link to="/login" class="text-blue-600 font-bold hover:underline ml-1">
            Đăng nhập ngay
          </router-link>
        </p>
      </div>

      <p class="text-center text-xs text-slate-400">
        &copy; 2026 JobRecruit. Bản quyền được bảo lưu.
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { authApi } from '../api/authApi'
import BaseInput from '@/components/BaseInput.vue'
import BaseButton from '@/components/BaseButton.vue'
import { Briefcase, AlertCircle, CheckCircle2, User, Mail, Lock, Eye, EyeOff, Building2 } from 'lucide-vue-next'

const router = useRouter()

const form = reactive({
  fullName: '',
  email: '',
  password: '',
  confirmPassword: '',
  role: 'Candidate' as 'Candidate' | 'Employer'
})
const showPassword = ref(false)
const showConfirmPassword = ref(false)
const isLoading = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

async function handleRegister() {
  errorMessage.value = ''
  successMessage.value = ''

  if (form.password !== form.confirmPassword) {
    errorMessage.value = 'Mật khẩu xác nhận không trùng khớp.'
    return
  }

  isLoading.value = true
  try {
    await authApi.register({
      email: form.email,
      password: form.password,
      confirmPassword: form.confirmPassword,
      fullName: form.fullName,
      role: form.role
    })
    successMessage.value = 'Đăng ký tài khoản thành công! Đang chuyển hướng sang Đăng nhập...'
    setTimeout(() => router.push('/login'), 1500)
  } catch (err: any) {
    const msg = err?.response?.data?.message || 'Đăng ký tài khoản thất bại. Vui lòng thử lại.'
    errorMessage.value = msg
  } finally {
    isLoading.value = false
  }
}
</script>
