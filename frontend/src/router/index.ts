import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      redirect: '/dashboard',
    },
    {
      path: '/login',
      name: 'login',
      component: () => import('../views/auth/LoginView.vue'),
      meta: { public: true },
    },
    {
      path: '/dashboard',
      name: 'dashboard',
      component: () => import('../views/dashboard/DashboardView.vue'),
    },
    {
      path: '/forms',
      name: 'forms',
      component: () => import('../views/forms/FormListView.vue'),
    },
    {
      path: '/forms/new',
      name: 'form-new',
      component: () => import('../views/forms/FormBuilderView.vue'),
    },
    {
      path: '/forms/:formId/edit',
      name: 'form-edit',
      component: () => import('../views/forms/FormBuilderView.vue'),
    },
    {
      path: '/forms/:formId/responses',
      name: 'form-responses',
      component: () => import('../views/responses/ResponseListView.vue'),
    },
    {
      path: '/fill/:formId',
      name: 'form-fill',
      component: () => import('../views/public/FormFillView.vue'),
      meta: { public: true },
    },
  ],
})

router.beforeEach((to) => {
  const authStore = useAuthStore()
  if (!to.meta.public && !authStore.isLoggedIn) {
    return '/login'
  }
})

export default router
