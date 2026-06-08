<template>
  <div class="min-h-screen flex items-center justify-center bg-slate-50 py-12 px-4 sm:px-6 lg:px-8 font-sans relative">
    <!-- Blurry decorative blobs -->
    <div class="absolute inset-0 overflow-hidden pointer-events-none">
      <div class="absolute -top-40 -right-40 w-96 h-96 bg-blue-600 rounded-full opacity-5 blur-3xl"></div>
      <div class="absolute -bottom-40 -left-40 w-96 h-96 bg-indigo-600 rounded-full opacity-5 blur-3xl"></div>
    </div>

    <div class="relative w-full max-w-md space-y-8">
      <!-- Brand & Header -->
      <div class="text-center">
        <router-link to="/" class="inline-flex items-center justify-center w-16 h-16 rounded-2xl bg-blue-600 text-white mb-4 shadow-lg shadow-blue-500/25 cursor-pointer">
          <Briefcase class="w-8 h-8" />
        </router-link>
        <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Đăng nhập tài khoản</h1>
        <p class="text-sm text-slate-500 mt-2">Tìm kiếm cơ hội nghề nghiệp mới của bạn</p>
      </div>

      <!-- Main Login Card -->
      <div class="bg-white border border-slate-200 rounded-2xl p-8 shadow-md">
        <!-- Error alert -->
        <div v-if="errorMessage" class="mb-6 flex items-start gap-3 bg-red-50 border border-red-100 rounded-xl p-4 text-red-800">
          <AlertCircle class="w-5 h-5 flex-shrink-0 mt-0.5 text-red-500" />
          <div class="text-xs font-medium">{{ errorMessage }}</div>
        </div>

        <form @submit.prevent="handleLogin" class="space-y-5">
          <!-- Email -->
          <BaseInput
            id="login-email"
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

          <!-- Password -->
          <BaseInput
            id="login-password"
            v-model="form.password"
            :type="showPassword ? 'text' : 'password'"
            label="Mật khẩu"
            placeholder="••••••••"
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

          <!-- Submit Button -->
          <BaseButton
            id="login-submit"
            type="submit"
            :loading="isLoading"
            block
            class="mt-6 shadow-md shadow-blue-500/10 cursor-pointer"
          >
            Đăng nhập
          </BaseButton>
        </form>

        <div class="relative my-6 flex items-center justify-center">
          <div class="absolute inset-0 flex items-center">
            <div class="w-full border-t border-slate-100"></div>
          </div>
          <span class="relative bg-white px-3 text-xs font-semibold text-slate-400 uppercase tracking-wider">hoặc</span>
        </div>

        <p class="text-center text-sm text-slate-500">
          Bạn chưa có tài khoản?
          <router-link to="/register" class="text-blue-600 font-bold hover:underline ml-1">
            Đăng ký ngay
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
import { useAuthStore } from '@/stores/authStore'
import { authApi } from '../api/authApi'
import BaseInput from '@/components/BaseInput.vue'
import BaseButton from '@/components/BaseButton.vue'
import { Briefcase, AlertCircle, Mail, Lock, Eye, EyeOff } from 'lucide-vue-next'

const router = useRouter()
const authStore = useAuthStore()

const form = reactive({
  email: '',
  password: ''
})
const showPassword = ref(false)
const isLoading = ref(false)
const errorMessage = ref('')

async function handleLogin() {
  errorMessage.value = ''
  isLoading.value = true

  try {
    const response = await authApi.login({ email: form.email, password: form.password })
    const result = response.data

    const tokens = result.data
    if (!tokens) throw new Error('Invalid response from server')

    authStore.login({
      accessToken: tokens.accessToken,
      refreshToken: tokens.refreshToken
    })

    // Redirect based on role
    const role = authStore.role
    if (role === 'Admin') {
      router.push('/admin/dashboard')
    } else if (role === 'Employer') {
      router.push('/dashboard/employer')
    } else {
      router.push('/')
    }
  } catch (err: any) {
    const msg = err?.response?.data?.message || 'Đăng nhập thất bại. Vui lòng kiểm tra lại thông tin đăng nhập.'
    errorMessage.value = msg
  } finally {
    isLoading.value = false
  }
}
</script>
