import type { RouteRecordRaw } from 'vue-router'

const EmployerDashboardPage = () => import('@/modules/auth/pages/EmployerDashboardPage.vue')

export const employerRoutes: RouteRecordRaw[] = [
  {
    path: '/companies',
    name: 'MyCompanies',
    component: () => import('@/modules/company/pages/MyCompaniesPage.vue'),
    meta: { requiresAuth: true, roles: ['Employer'] }
  },
  {
    path: '/companies/create',
    name: 'CompanyCreate',
    component: () => import('@/modules/company/pages/CompanyCreatePage.vue'),
    meta: { requiresAuth: true, roles: ['Employer'] }
  },
  {
    path: '/companies/:id/edit',
    name: 'CompanyEdit',
    component: () => import('@/modules/company/pages/CompanyEditPage.vue'),
    meta: { requiresAuth: true, roles: ['Employer'] }
  },
  {
    path: '/jobs/create',
    name: 'JobCreate',
    component: () => import('@/modules/job/pages/JobCreatePage.vue'),
    meta: { requiresAuth: true, roles: ['Employer'] }
  },
  {
    path: '/jobs/:id/edit',
    name: 'JobEdit',
    component: () => import('@/modules/job/pages/JobEditPage.vue'),
    meta: { requiresAuth: true, roles: ['Employer'] }
  },
  {
    path: '/employer/jobs',
    name: 'EmployerJobList',
    component: () => import('@/modules/job/pages/EmployerJobListPage.vue'),
    meta: { requiresAuth: true, roles: ['Employer'] }
  },
  {
    path: '/jobs/:id/applicants',
    name: 'ApplicantList',
    component: () => import('@/modules/application/pages/ApplicantListPage.vue'),
    meta: { requiresAuth: true, roles: ['Employer'] }
  },
  {
    path: '/dashboard/employer',
    name: 'EmployerDashboard',
    component: EmployerDashboardPage,
    meta: { requiresAuth: true, roles: ['Employer'] }
  }
]
