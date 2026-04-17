import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import axios from 'axios'

function decodeJwt(token: string): Record<string, unknown> {
  try {
    const base64 = (token.split('.')[1] ?? '').replace(/-/g, '+').replace(/_/g, '/')
    return JSON.parse(atob(base64))
  } catch {
    return {}
  }
}

export const useAuthStore = defineStore('auth', () => {
  const accessToken = ref<string | null>(localStorage.getItem('accessToken'))
  const refreshToken = ref<string | null>(localStorage.getItem('refreshToken'))
  const tenantId = ref<string | null>(localStorage.getItem('tenantId'))

  const isLoggedIn = computed(() => !!accessToken.value)

  async function register(payload: {
    tenantId: string
    name: string
    email: string
    password: string
  }) {
    await axios.post('/api/auth/register', payload)
  }

  async function login(email: string, password: string) {
    const res = await axios.post('/api/auth/login', { email, password })
    accessToken.value = res.data.accessToken
    refreshToken.value = res.data.refreshToken

    const payload = decodeJwt(res.data.accessToken)
    tenantId.value = (payload['tenantId'] as string) ?? null

    localStorage.setItem('accessToken', res.data.accessToken)
    localStorage.setItem('refreshToken', res.data.refreshToken)
    if (tenantId.value) localStorage.setItem('tenantId', tenantId.value)
  }

  function logout() {
    accessToken.value = null
    refreshToken.value = null
    tenantId.value = null
    localStorage.clear()
  }

  return { accessToken, refreshToken, tenantId, isLoggedIn, register, login, logout }
})
