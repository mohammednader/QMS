import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/login', component: () => import('@/pages/LoginPage.vue'), meta: { public: true } },
    { path: '/', redirect: '/queue' },
    { path: '/queue', component: () => import('@/pages/queue/QueuesPage.vue') },
    { path: '/queue/:id', component: () => import('@/pages/queue/QueueDetailPage.vue') },
    { path: '/queue/:id/board', component: () => import('@/pages/queue/QueueBoardPage.vue') },
    { path: '/board', redirect: '/queue' },   // nav shortcut → queue list to pick one
    { path: '/register', component: () => import('@/pages/queue/RegisterPatientPage.vue') },
    { path: '/display/:queueId', component: () => import('@/pages/queue/DisplayPage.vue'), meta: { public: true } },
  ]
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  if (!to.meta.public && !auth.isLoggedIn) return '/login'
})

export default router
