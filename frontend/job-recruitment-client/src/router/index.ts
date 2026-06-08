import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { candidateRoutes } from './candidate.routes'
import { employerRoutes } from './employer.routes'
import { adminRoutes } from './admin.routes'

// Lazy-loaded pages
const LoginPage = () => import('@/modules/auth/pages/LoginPage.vue')
const RegisterPage = () => import('@/modules/auth/pages/RegisterPage.vue')
const ChangePasswordPage = () => import('@/modules/auth/pages/ChangePasswordPage.vue')
const ForbiddenPage = () => import('@/views/ForbiddenPage.vue')

// Extend RouteMeta types
declare module 'vue-router' {
  interface RouteMeta {
    requiresAuth?: boolean
    roles?: string[]
  }
}

const publicAndGeneralRoutes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'Home',
    component: () => import('@/modules/job/pages/JobListPage.vue'),
  },
  {
    path: '/login',
    name: 'Login',
    component: LoginPage,
    meta: { requiresAuth: false }
  },
  {
    path: '/register',
    name: 'Register',
    component: RegisterPage,
    meta: { requiresAuth: false }
  },
  {
    path: '/change-password',
    name: 'ChangePassword',
    component: ChangePasswordPage,
    meta: { requiresAuth: true }
  },
  {
    path: '/403',
    name: 'Forbidden',
    component: ForbiddenPage,
  },
  {
    path: '/profile',
    name: 'Profile',
    component: () => import('@/modules/profile/pages/ProfilePage.vue'),
    meta: { requiresAuth: true, roles: ['Candidate', 'Employer'] }
  },
  {
    path: '/profile/cv',
    name: 'CvManagement',
    component: () => import('@/modules/profile/pages/CvManagementPage.vue'),
    meta: { requiresAuth: true, roles: ['Candidate'] }
  },
  {
    path: '/cv-viewer/:id',
    name: 'CvViewer',
    component: () => import('@/modules/profile/pages/CvViewerPage.vue'),
    meta: { requiresAuth: true, roles: ['Candidate', 'Employer', 'Admin'] }
  },
  {
    path: '/companies/:id',
    name: 'CompanyDetail',
    component: () => import('@/modules/company/pages/CompanyDetailPage.vue')
  },
  {
    path: '/jobs/:id',
    name: 'JobDetail',
    component: () => import('@/modules/job/pages/JobDetailPage.vue')
  },
  {
    path: '/notifications',
    name: 'Notifications',
    component: () => import('@/modules/notification/pages/NotificationPage.vue'),
    meta: { requiresAuth: true, roles: ['Candidate', 'Employer'] }
  },
  // Catch-all 404
  {
    path: '/:pathMatch(.*)*',
    name: 'NotFound',
    redirect: '/'
  }
]

const routes: RouteRecordRaw[] = [
  ...publicAndGeneralRoutes,
  ...candidateRoutes,
  ...employerRoutes,
  adminRoutes
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes
})

// Navigation guards
router.beforeEach(async (to, _from) => {
  const auth = useAuthStore()

  // Merge meta from all matched routes (handles nested routes like /admin/*)
  const requiresAuth = to.matched.some(r => r.meta.requiresAuth)
  const requiredRoles = to.matched.reduce<string[]>((acc, r) => {
    if (r.meta.roles) acc.push(...(r.meta.roles as string[]))
    return acc
  }, [])

  // Redirect already-authenticated users away from login/register
  if ((to.name === 'Login' || to.name === 'Register') && auth.isAuthenticated) {
    const role = auth.role
    if (role === 'Admin') return '/admin/dashboard'
    if (role === 'Employer') return '/dashboard/employer'
    return '/'
  }

  // If page requires auth and user is not authenticated
  if (requiresAuth && !auth.isAuthenticated) {
    // Try to restore session from refresh token
    const refreshToken = auth.getRefreshToken()
    if (refreshToken) {
      try {
        const { authApi } = await import('@/modules/auth/api/authApi')
        const response = await authApi.refreshToken(refreshToken)
        const tokens = response.data?.data
        if (tokens?.accessToken) {
          auth.login({
            accessToken: tokens.accessToken,
            refreshToken: tokens.refreshToken
          })
          // Now authenticated, continue navigation
          return true
        }
      } catch {
        auth.logout()
      }
    }
    return '/login'
  }

  // If page requires a specific role, check against all matched route roles
  if (requiredRoles.length > 0 && !requiredRoles.includes(auth.role ?? '')) {
    return '/403'
  }

  return true
})

export default router
