<template>
  <div class="app-wrapper bg-slate-50 min-h-screen flex flex-col font-sans">
    <!-- Navbar Header -->
    <header class="main-header border-b border-slate-200 bg-white/80 backdrop-blur-md sticky top-0 z-50" v-if="showHeader">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between h-16 items-center">
          <!-- Logo & Desktop Navigation -->
          <div class="flex items-center gap-8">
            <router-link to="/" class="flex items-center gap-2 text-xl font-bold text-blue-600 tracking-tight cursor-pointer">
              <Briefcase class="w-6 h-6 text-blue-600" />
              <span>JobRecruit</span>
            </router-link>

            <!-- Desktop Nav Links -->
            <nav class="hidden md:flex items-center gap-6">
              <!-- Candidate links -->
              <template v-if="authStore.isAuthenticated && authStore.role === 'Candidate'">
                <router-link to="/" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Tìm việc làm</router-link>
                <router-link to="/applications" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Hồ sơ đã nộp</router-link>
                <router-link to="/favorites" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Việc làm đã lưu</router-link>
                <router-link to="/profile" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Hồ sơ của tôi</router-link>
              </template>

              <!-- Employer links -->
              <template v-else-if="authStore.isAuthenticated && authStore.role === 'Employer'">
                <router-link to="/dashboard/employer" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Dashboard</router-link>
                <router-link to="/employer/jobs" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Công việc đã đăng</router-link>
                <router-link to="/jobs/create" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Đăng việc mới</router-link>
                <router-link to="/companies" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Công ty của tôi</router-link>
                <router-link to="/profile" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Tài khoản</router-link>
              </template>

              <!-- Default links -->
              <template v-else>
                <router-link to="/" class="text-sm font-medium text-slate-600 hover:text-blue-600 transition-colors py-1.5 px-1 relative nav-link">Việc làm mới nhất</router-link>
              </template>
            </nav>
          </div>

          <!-- Actions -->
          <div class="hidden md:flex items-center gap-4">
            <!-- Notification Bell -->
            <NotificationDropdown v-slot="{ unreadCount }" v-if="authStore.isAuthenticated" />

            <!-- Auth Buttons or Profile info -->
            <div v-if="authStore.isAuthenticated" class="flex items-center gap-3">
              <div class="flex flex-col items-end">
                <span class="text-xs font-bold uppercase tracking-wider text-slate-400">{{ authStore.role === 'Employer' ? 'Nhà tuyển dụng' : 'Ứng viên' }}</span>
                <span class="text-sm font-semibold text-slate-700 max-w-[150px] truncate" :title="authStore.user?.fullName">
                  {{ authStore.user?.fullName }}
                </span>
              </div>
              <BaseButton variant="outline" size="sm" @click="handleLogout" class="cursor-pointer">
                <template #icon-right>
                  <LogOut class="w-4 h-4 ml-1.5" />
                </template>
                Đăng xuất
              </BaseButton>
            </div>

            <div v-else class="flex items-center gap-3">
              <router-link to="/login" class="text-sm font-semibold text-slate-600 hover:text-slate-900 transition-colors py-2 px-3">
                Đăng nhập
              </router-link>
              <BaseButton variant="primary" size="sm" @click="router.push('/register')" class="cursor-pointer">
                Đăng ký
              </BaseButton>
            </div>
          </div>

          <!-- Mobile Menu Button -->
          <div class="flex items-center md:hidden gap-3">
            <NotificationDropdown v-if="authStore.isAuthenticated" />
            <button @click="mobileMenuOpen = !mobileMenuOpen" class="text-slate-600 hover:text-slate-900 p-2 rounded-lg hover:bg-slate-100 transition-colors focus:outline-none cursor-pointer">
              <Menu v-if="!mobileMenuOpen" class="w-6 h-6" />
              <X v-else class="w-6 h-6" />
            </button>
          </div>
        </div>
      </div>

      <!-- Mobile Dropdown Menu -->
      <div v-if="mobileMenuOpen" class="md:hidden border-t border-slate-200 bg-white px-4 py-3 space-y-2 shadow-lg">
        <!-- Links -->
        <template v-if="authStore.isAuthenticated && authStore.role === 'Candidate'">
          <router-link to="/" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Tìm việc làm</router-link>
          <router-link to="/applications" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Hồ sơ đã nộp</router-link>
          <router-link to="/favorites" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Việc làm đã lưu</router-link>
          <router-link to="/profile" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Hồ sơ của tôi</router-link>
        </template>

        <template v-else-if="authStore.isAuthenticated && authStore.role === 'Employer'">
          <router-link to="/dashboard/employer" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Dashboard</router-link>
          <router-link to="/employer/jobs" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Công việc đã đăng</router-link>
          <router-link to="/jobs/create" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Đăng việc mới</router-link>
          <router-link to="/companies" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Công ty của tôi</router-link>
          <router-link to="/profile" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Tài khoản</router-link>
        </template>

        <template v-else>
          <router-link to="/" class="block px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 hover:bg-slate-50 hover:text-blue-600" @click="mobileMenuOpen = false">Việc làm mới nhất</router-link>
        </template>

        <!-- Profile / Auth section -->
        <div class="border-t border-slate-100 pt-3 mt-3">
          <div v-if="authStore.isAuthenticated" class="flex flex-col gap-2">
            <div class="px-3 py-1.5 flex flex-col">
              <span class="text-xs text-slate-400 font-bold uppercase tracking-wider">{{ authStore.role === 'Employer' ? 'Nhà tuyển dụng' : 'Ứng viên' }}</span>
              <span class="text-sm font-bold text-slate-800">{{ authStore.user?.fullName }}</span>
            </div>
            <BaseButton variant="outline" size="sm" @click="handleLogoutMobile" block class="cursor-pointer">
              Đăng xuất
            </BaseButton>
          </div>
          <div v-else class="flex flex-col gap-2">
            <BaseButton variant="outline" size="sm" @click="goTo('/login')" block class="cursor-pointer">
              Đăng nhập
            </BaseButton>
            <BaseButton variant="primary" size="sm" @click="goTo('/register')" block class="cursor-pointer">
              Đăng ký
            </BaseButton>
          </div>
        </div>
      </div>
    </header>

    <!-- Main Content Area -->
    <main class="main-content flex-grow">
      <RouterView />
    </main>

    <!-- Footer -->
    <footer class="bg-white border-t border-slate-200 py-12 mt-auto" v-if="showFooter">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="grid grid-cols-1 md:grid-cols-4 gap-8">
          <!-- Logo & Brand info -->
          <div class="md:col-span-2">
            <div class="flex items-center gap-2 text-lg font-bold text-blue-600 mb-4">
              <Briefcase class="w-5 h-5 text-blue-600" />
              <span>JobRecruit</span>
            </div>
            <p class="text-slate-500 text-sm max-w-sm leading-relaxed">
              Nền tảng tuyển dụng và kết nối việc làm hàng đầu cho các nhà phát triển và doanh nghiệp công nghệ tại Việt Nam.
            </p>
          </div>

          <!-- Links Column 1: Company -->
          <div>
            <h4 class="text-xs font-bold uppercase text-slate-700 tracking-wider mb-4">Về JobRecruit</h4>
            <ul class="space-y-2 text-sm text-slate-500">
              <li><a href="#" class="hover:text-blue-600 transition-colors">Giới thiệu</a></li>
              <li><a href="#" class="hover:text-blue-600 transition-colors">Liên hệ</a></li>
              <li><a href="#" class="hover:text-blue-600 transition-colors">Quy chế hoạt động</a></li>
              <li><a href="#" class="hover:text-blue-600 transition-colors">Điều khoản dịch vụ</a></li>
            </ul>
          </div>

          <!-- Links Column 2: Legal -->
          <div>
            <h4 class="text-xs font-bold uppercase text-slate-700 tracking-wider mb-4">Hỗ trợ</h4>
            <ul class="space-y-2 text-sm text-slate-500">
              <li><a href="#" class="hover:text-blue-600 transition-colors">Chính sách bảo mật</a></li>
              <li><a href="#" class="hover:text-blue-600 transition-colors">Câu hỏi thường gặp</a></li>
              <li><a href="#" class="hover:text-blue-600 transition-colors">Báo cáo vi phạm</a></li>
              <li><a href="#" class="hover:text-blue-600 transition-colors">Đóng góp ý kiến</a></li>
            </ul>
          </div>
        </div>

        <div class="border-t border-slate-100 pt-8 mt-8 flex flex-col sm:flex-row justify-between items-center gap-4">
          <p class="text-xs text-slate-400">
            &copy; 2026 JobRecruit. Bản quyền được bảo lưu.
          </p>
          <div class="flex items-center gap-4 text-xs text-slate-400">
            <span>Thiết kế bởi Antigravity</span>
          </div>
        </div>
      </div>
    </footer>

    <!-- Toast Notifications global mount -->
    <ToastNotification />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import NotificationDropdown from '@/modules/notification/components/NotificationDropdown.vue'
import ToastNotification from '@/components/ToastNotification.vue'
import BaseButton from '@/components/BaseButton.vue'
import { Briefcase, LogOut, Menu, X } from 'lucide-vue-next'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()
const mobileMenuOpen = ref(false)

// Restore session from localStorage refresh token on every page load (fixes F5 session loss)
onMounted(async () => {
  if (!authStore.isAuthenticated) {
    const refreshToken = authStore.getRefreshToken()
    if (refreshToken) {
      try {
        const { authApi } = await import('@/modules/auth/api/authApi')
        const response = await authApi.refreshToken(refreshToken)
        const tokens = response.data?.data
        if (tokens?.accessToken) {
          authStore.login({
            accessToken: tokens.accessToken,
            refreshToken: tokens.refreshToken
          })
        }
      } catch {
        authStore.logout()
      }
    }
  }
})

const showHeader = computed(() => {
  // Hide header on login, register, cv-viewer, and admin pages
  return route.name !== 'Login'
    && route.name !== 'Register'
    && route.name !== 'NotFound'
    && !route.path.startsWith('/cv-viewer')
    && !route.path.startsWith('/admin')
})

const showFooter = computed(() => {
  return showHeader.value
})

function handleLogout() {
  authStore.logout()
  router.push('/login')
}

function handleLogoutMobile() {
  mobileMenuOpen.value = false
  handleLogout()
}

function goTo(path: string) {
  mobileMenuOpen.value = false
  router.push(path)
}
</script>

<style>
/* Active link line indicator in Desktop header */
.nav-link.router-link-active::after {
  content: '';
  position: absolute;
  bottom: -6px;
  left: 4px;
  right: 4px;
  height: 2px;
  background-color: var(--color-primary);
  border-radius: 2px;
}
</style>
