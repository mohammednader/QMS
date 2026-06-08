import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useAuthStore = defineStore('auth', () => {
  const token    = ref<string>(localStorage.getItem('queue_token') ?? '')
  const username = ref<string>(localStorage.getItem('queue_user') ?? '')
  const roles    = ref<string[]>(JSON.parse(localStorage.getItem('queue_roles') ?? '[]'))
  const orgId    = ref<number>(Number(localStorage.getItem('queue_orgId') ?? '1'))

  const isLoggedIn  = computed(() => !!token.value)
  const isOperator  = computed(() => roles.value.includes('Queue') || roles.value.includes('Developer'))
  const isDeveloper = computed(() => roles.value.includes('Developer'))

  function setToken(t: string, user: string, r: string[] = [], org = 1) {
    token.value = t; username.value = user; roles.value = r; orgId.value = org
    localStorage.setItem('queue_token', t)
    localStorage.setItem('queue_user', user)
    localStorage.setItem('queue_roles', JSON.stringify(r))
    localStorage.setItem('queue_orgId', String(org))
  }

  function logout() {
    token.value = ''; username.value = ''; roles.value = []; orgId.value = 1
    localStorage.removeItem('queue_token')
    localStorage.removeItem('queue_user')
    localStorage.removeItem('queue_roles')
    localStorage.removeItem('queue_orgId')
    window.location.href = '/login'
  }

  return { token, username, roles, orgId, isLoggedIn, isOperator, isDeveloper, setToken, logout }
})
