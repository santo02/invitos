import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  // Auth routes
  {
    path: '/login',
    name: 'login',
    component: () => import('@/views/auth/LoginView.vue'),
    meta: { layout: 'auth', guest: true },
  },
  {
    path: '/register',
    name: 'register',
    component: () => import('@/views/auth/RegisterView.vue'),
    meta: { layout: 'auth', guest: true },
  },
  {
    path: '/forgot-password',
    name: 'forgot-password',
    component: () => import('@/views/auth/ForgotPasswordView.vue'),
    meta: { layout: 'auth', guest: true },
  },
  {
    path: '/reset-password',
    name: 'reset-password',
    component: () => import('@/views/auth/ResetPasswordView.vue'),
    meta: { layout: 'auth', guest: true },
  },

  // User app routes
  {
    path: '/app',
    name: 'dashboard',
    component: () => import('@/views/app/DashboardView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },
  {
    path: '/app/invitations',
    name: 'invitations',
    component: () => import('@/views/app/InvitationsView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },
  {
    path: '/app/invitations/new',
    name: 'invitations-new',
    component: () => import('@/views/app/NewInvitationView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },
  {
    path: '/app/invitations/new/templates',
    name: 'invitations-templates',
    component: () => import('@/views/app/TemplateGalleryView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },
  {
    path: '/app/invitations/:id/edit',
    name: 'invitation-edit',
    component: () => import('@/views/app/InvitationEditorView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },
  {
    path: '/app/invitations/:id/rsvp',
    name: 'invitation-rsvp',
    component: () => import('@/views/app/RsvpListView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },
  {
    path: '/app/invitations/:id/guestbook',
    name: 'invitation-guestbook',
    component: () => import('@/views/app/GuestbookManagementView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },
  {
    path: '/app/settings',
    name: 'settings',
    component: () => import('@/views/app/SettingsView.vue'),
    meta: { layout: 'app', requiresAuth: true },
  },

  // Admin routes
  {
    path: '/admin',
    name: 'admin-dashboard',
    component: () => import('@/views/admin/AdminDashboardView.vue'),
    meta: { layout: 'admin', requiresAuth: true, requiresAdmin: true },
  },
  {
    path: '/admin/event-types',
    name: 'admin-event-types',
    component: () => import('@/views/admin/EventTypesView.vue'),
    meta: { layout: 'admin', requiresAuth: true, requiresAdmin: true },
  },
  {
    path: '/admin/themes',
    name: 'admin-themes',
    component: () => import('@/views/admin/ThemesView.vue'),
    meta: { layout: 'admin', requiresAuth: true, requiresAdmin: true },
  },
  {
    path: '/admin/templates',
    name: 'admin-templates',
    component: () => import('@/views/admin/TemplatesView.vue'),
    meta: { layout: 'admin', requiresAuth: true, requiresAdmin: true },
  },
  {
    path: '/admin/templates/new',
    name: 'admin-template-new',
    component: () => import('@/views/admin/TemplateEditorView.vue'),
    meta: { layout: 'admin', requiresAuth: true, requiresAdmin: true },
  },
  {
    path: '/admin/templates/:id',
    name: 'admin-template-edit',
    component: () => import('@/views/admin/TemplateEditorView.vue'),
    meta: { layout: 'admin', requiresAuth: true, requiresAdmin: true },
  },

  // Public routes
  {
    path: '/privacy',
    name: 'privacy',
    component: () => import('@/views/public/PrivacyView.vue'),
    meta: { layout: 'none' },
  },
  {
    path: '/terms',
    name: 'terms',
    component: () => import('@/views/public/TermsView.vue'),
    meta: { layout: 'none' },
  },
  {
    path: '/preview/:token',
    name: 'preview-invitation',
    component: () => import('@/views/public/PublicInvitationView.vue'),
    meta: { layout: 'none' },
  },
  {
    path: '/:slug',
    name: 'public-invitation',
    component: () => import('@/views/public/PublicInvitationView.vue'),
    meta: { layout: 'none' },
  },

  // Catch-all
  {
    path: '/:pathMatch(.*)*',
    name: 'not-found',
    component: () => import('@/views/public/NotFoundView.vue'),
    meta: { layout: 'none' },
  },

  // Root redirect
  {
    path: '/',
    name: 'landing',
    component: () => import('@/views/public/LandingView.vue'),
    meta: { layout: 'none' },
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

// Route guards
router.beforeEach((to, from, next) => {
  const token = localStorage.getItem('token')
  const user = JSON.parse(localStorage.getItem('user') || 'null')
  const isAuthenticated = !!token
  const isAdmin = user?.roles?.includes('Admin') ?? false

  // If route requires auth and user is not authenticated
  if (to.meta.requiresAuth && !isAuthenticated) {
    return next({ name: 'login', query: { redirect: to.fullPath } })
  }

  // If route requires admin and user is not admin
  if (to.meta.requiresAdmin && !isAdmin) {
    return next({ name: 'dashboard' })
  }

  // If route is guest-only and user is authenticated
  if (to.meta.guest && isAuthenticated) {
    return next({ name: 'dashboard' })
  }

  next()
})

export default router
