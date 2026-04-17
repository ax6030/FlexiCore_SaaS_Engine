<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../../stores/auth'
import { ElMessage } from 'element-plus'

const authStore = useAuthStore()
const router = useRouter()

const activeTab = ref<'login' | 'register'>('login')

const loginForm = ref({ email: '', password: '' })
const registerForm = ref({ tenantId: '', name: '', email: '', password: '' })
const loading = ref(false)

async function handleLogin() {
  loading.value = true
  try {
    await authStore.login(loginForm.value.email, loginForm.value.password)
    router.push('/dashboard')
  } catch (e: unknown) {
    const msg = (e as { response?: { data?: { error?: string } } })?.response?.data?.error ?? 'Login failed'
    ElMessage.error(msg)
  } finally {
    loading.value = false
  }
}

async function handleRegister() {
  loading.value = true
  try {
    await authStore.register(registerForm.value)
    ElMessage.success('Registered successfully. Please log in.')
    activeTab.value = 'login'
    loginForm.value.email = registerForm.value.email
  } catch (e: unknown) {
    const msg = (e as { response?: { data?: { error?: string } } })?.response?.data?.error ?? 'Registration failed'
    ElMessage.error(msg)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div style="display: flex; justify-content: center; align-items: center; min-height: 80vh">
    <el-card style="width: 420px">
      <template #header>
        <h2 style="margin: 0; text-align: center">FlexiCore</h2>
      </template>

      <el-tabs v-model="activeTab">
        <el-tab-pane label="Login" name="login">
          <el-form :model="loginForm" label-position="top" @submit.prevent="handleLogin">
            <el-form-item label="Email">
              <el-input v-model="loginForm.email" type="email" placeholder="admin@company.com" />
            </el-form-item>
            <el-form-item label="Password">
              <el-input v-model="loginForm.password" type="password" show-password />
            </el-form-item>
            <el-button type="primary" native-type="submit" :loading="loading" style="width: 100%">
              Login
            </el-button>
          </el-form>
        </el-tab-pane>

        <el-tab-pane label="Register" name="register">
          <el-form :model="registerForm" label-position="top" @submit.prevent="handleRegister">
            <el-form-item label="Tenant ID" help="Unique subdomain identifier (e.g. mycompany)">
              <el-input v-model="registerForm.tenantId" placeholder="mycompany" />
            </el-form-item>
            <el-form-item label="Company Name">
              <el-input v-model="registerForm.name" placeholder="My Company" />
            </el-form-item>
            <el-form-item label="Email">
              <el-input v-model="registerForm.email" type="email" placeholder="admin@mycompany.com" />
            </el-form-item>
            <el-form-item label="Password">
              <el-input v-model="registerForm.password" type="password" show-password />
            </el-form-item>
            <el-button type="primary" native-type="submit" :loading="loading" style="width: 100%">
              Register
            </el-button>
          </el-form>
        </el-tab-pane>
      </el-tabs>
    </el-card>
  </div>
</template>
