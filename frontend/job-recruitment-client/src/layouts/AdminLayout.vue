<template>
  <div class="admin-layout flex min-h-screen bg-slate-50 font-sans">
    <!-- Sidebar -->
    <aside
      class="sidebar bg-slate-900 flex flex-col transition-all duration-300 ease-in-out border-r border-slate-800 text-slate-400 z-30"
      :class="[sidebarCollapsed ? 'w-16' : 'w-64']"
    >
      <!-- Header -->
      <div class="sidebar-header flex items-center justify-between h-16 px-4 border-b border-slate-800">
        <div class="flex items-center gap-2" v-if="!sidebarCollapsed">
          <Shield class="w-6 h-6 text-blue-500" />
          <span class="text-white font-bold tracking-tight text-base whitespace-nowrap">Admin Portal</span>
        </div>
        <div class="flex items-center justify-center w-full" v-else>
          <Shield class="w-6 h-6 text-blue-500" />
        </div>
        <button
          @click="sidebarCollapsed = !sidebarCollapsed"
          class="hidden md:flex p-1.5 rounded-lg hover:bg-slate-800 hover:text-white transition-colors cursor-pointer"
        >
          <ChevronLeft v-if="!sidebarCollapsed" class="w-4 h-4" />
          <ChevronRight v-else class="w-4 h-4" />
        </button>
      </div>

      <!-- Navigation -->
      <nav class="flex-grow py-4 space-y-1 overflow-y-auto px-3">
        <router-link
          v-for="item in navItems"
          :key="item.path"
          :to="item.path"
          class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors hover:bg-slate-800 hover:text-white group"
          :class="[isActive(item.path) ? 'bg-blue-600 text-white hover:bg-blue-700' : '']"
        >
          <component
            :is="item.icon"
            class="w-5 h-5 flex-shrink-0 transition-colors"
            :class="[isActive(item.path) ? 'text-white' : 'text-slate-400 group-hover:text-white']"
          />
          <span v-if="!sidebarCollapsed" class="transition-opacity duration-200">{{ item.label }}</span>
        </router-link>
      </nav>

      <!-- Footer -->
      <div class="p-4 border-t border-slate-800">
        <router-link
          to="/"
          class="flex items-center gap-2 text-xs font-semibold text-slate-500 hover:text-white transition-colors"
          :class="[sidebarCollapsed ? 'justify-center' : '']"
        >
          <ArrowLeft class="w-4 h-4" />
          <span v-if="!sidebarCollapsed">Về trang chủ</span>
        </router-link>
      </div>
    </aside>

    <!-- Main Content Area -->
    <div class="flex-1 flex flex-col min-w-0">
      <!-- Topbar Header -->
      <header class="h-16 bg-white border-b border-slate-200 flex items-center justify-between px-6 sticky top-0 z-20">
        <div class="flex items-center gap-4">
          <!-- Mobile Toggle (visible on mobile only) -->
          <button
            @click="sidebarCollapsed = !sidebarCollapsed"
            class="md:hidden p-2 rounded-lg hover:bg-slate-100 text-slate-600 cursor-pointer"
          >
            <Menu class="w-5 h-5" />
          </button>
          <h1 class="text-lg font-bold text-slate-800 flex items-center gap-2">
            <component :is="currentPageIcon" class="w-5 h-5 text-blue-600" />
            <span>{{ currentPageTitle }}</span>
          </h1>
        </div>

        <div class="flex items-center gap-3">
          <div class="flex items-center gap-2 bg-blue-50 text-blue-700 px-3 py-1 rounded-full text-xs font-semibold uppercase tracking-wider">
            <ShieldAlert class="w-3.5 h-3.5" />
            <span>Quản trị viên</span>
          </div>
        </div>
      </header>

      <!-- Main Content Page -->
      <main class="flex-1 overflow-y-auto p-6 md:p-8">
        <RouterView />
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import {
  LayoutDashboard,
  Users,
  Building2,
  Briefcase,
  Wrench,
  History,
  Shield,
  ChevronLeft,
  ChevronRight,
  ArrowLeft,
  Menu,
  ShieldAlert
} from 'lucide-vue-next'

const route = useRoute()
const sidebarCollapsed = ref(false)

const navItems = [
  { path: '/admin/dashboard',   icon: LayoutDashboard, label: 'Dashboard' },
  { path: '/admin/users',       icon: Users,           label: 'Người dùng' },
  { path: '/admin/companies',   icon: Building2,       label: 'Công ty' },
  { path: '/admin/jobs',        icon: Briefcase,       label: 'Tin tuyển dụng' },
  { path: '/admin/skills',      icon: Wrench,          label: 'Kỹ năng' },
  { path: '/admin/audit-logs',  icon: History,         label: 'Audit Log' },
]

function isActive(path: string) {
  return route.path === path || route.path.startsWith(path + '/')
}

const activeNavItem = computed(() => {
  return navItems.find(n => isActive(n.path))
})

const currentPageTitle = computed(() => {
  return activeNavItem.value ? activeNavItem.value.label : 'Quản lý'
})

const currentPageIcon = computed(() => {
  return activeNavItem.value ? activeNavItem.value.icon : Shield
})
</script>
