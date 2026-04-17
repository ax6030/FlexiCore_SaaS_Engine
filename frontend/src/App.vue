<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from './stores/auth'

const authStore = useAuthStore()
const router = useRouter()

const isLoggedIn = computed(() => authStore.isLoggedIn)

function logout() {
  authStore.logout()
  router.push('/login')
}
</script>

<template>
  <el-container style="min-height: 100vh">
    <el-header v-if="isLoggedIn" style="display: flex; align-items: center; justify-content: space-between">
      <div style="display: flex; align-items: center; gap: 24px">
        <strong style="font-size: 18px">FlexiCore</strong>
        <router-link to="/dashboard">Dashboard</router-link>
        <router-link to="/forms">Forms</router-link>
      </div>
      <el-button type="danger" link @click="logout">Logout</el-button>
    </el-header>

    <el-main>
      <RouterView />
    </el-main>
  </el-container>
</template>

<style>
a {
  color: var(--el-color-primary);
  text-decoration: none;
}
a:hover {
  text-decoration: underline;
}
</style>
