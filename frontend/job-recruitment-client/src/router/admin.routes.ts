import type { RouteRecordRaw } from 'vue-router'

const AdminDashboardPage    = () => import('@/modules/admin/pages/AdminDashboardPage.vue')
const UserManagementPage    = () => import('@/modules/admin/pages/UserManagementPage.vue')
const CompanyManagementPage = () => import('@/modules/admin/pages/CompanyManagementPage.vue')
const JobManagementPage     = () => import('@/modules/admin/pages/JobManagementPage.vue')
const SkillManagementPage   = () => import('@/modules/admin/pages/SkillManagementPage.vue')
const AuditLogPage          = () => import('@/modules/admin/pages/AuditLogPage.vue')
const AdminLayout           = () => import('@/layouts/AdminLayout.vue')

export const adminRoutes: RouteRecordRaw = {
  path: '/admin',
  component: AdminLayout,
  meta: { requiresAuth: true, roles: ['Admin'] },
  children: [
    {
      path: 'dashboard',
      name: 'AdminDashboard',
      component: AdminDashboardPage,
    },
    {
      path: 'users',
      name: 'UserManagement',
      component: UserManagementPage,
    },
    {
      path: 'companies',
      name: 'CompanyManagement',
      component: CompanyManagementPage,
    },
    {
      path: 'jobs',
      name: 'AdminJobManagement',
      component: JobManagementPage,
    },
    {
      path: 'skills',
      name: 'SkillManagement',
      component: SkillManagementPage,
    },
    {
      path: 'audit-logs',
      name: 'AuditLog',
      component: AuditLogPage,
    },
  ]
}
