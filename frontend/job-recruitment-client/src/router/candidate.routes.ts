import type { RouteRecordRaw } from 'vue-router'

const CandidateDashboardPage = () => import('@/modules/auth/pages/CandidateDashboardPage.vue')

export const candidateRoutes: RouteRecordRaw[] = [
  {
    path: '/applications',
    name: 'MyApplications',
    component: () => import('@/modules/application/pages/MyApplicationsPage.vue'),
    meta: { requiresAuth: true, roles: ['Candidate'] }
  },
  {
    path: '/favorites',
    name: 'FavoriteJobs',
    component: () => import('@/modules/favorite/pages/FavoriteJobsPage.vue'),
    meta: { requiresAuth: true, roles: ['Candidate'] }
  },
  {
    path: '/dashboard/candidate',
    name: 'CandidateDashboard',
    component: CandidateDashboardPage,
    meta: { requiresAuth: true, roles: ['Candidate'] }
  }
]
