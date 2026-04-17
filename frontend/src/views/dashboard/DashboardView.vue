<script setup lang="ts">
import { onMounted, computed } from 'vue'
import { useFormStore } from '../../stores/form'
import { useAuthStore } from '../../stores/auth'
import { useRouter } from 'vue-router'

const formStore = useFormStore()
const authStore = useAuthStore()
const router = useRouter()

onMounted(() => formStore.fetchAll())

const publishedCount = computed(() => formStore.forms.filter((f) => f.isPublished).length)
const draftCount = computed(() => formStore.forms.filter((f) => !f.isPublished).length)
</script>

<template>
  <div>
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px">
      <h1 style="margin: 0">Dashboard</h1>
      <span style="color: var(--el-text-color-secondary)">Tenant: {{ authStore.tenantId }}</span>
    </div>

    <el-row :gutter="16" style="margin-bottom: 24px">
      <el-col :span="8">
        <el-card>
          <el-statistic title="Total Forms" :value="formStore.forms.length" />
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card>
          <el-statistic title="Published" :value="publishedCount" />
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card>
          <el-statistic title="Drafts" :value="draftCount" />
        </el-card>
      </el-col>
    </el-row>

    <el-card>
      <template #header>
        <div style="display: flex; justify-content: space-between">
          <span>Recent Forms</span>
          <el-button type="primary" size="small" @click="router.push('/forms/new')">New Form</el-button>
        </div>
      </template>

      <el-table :data="formStore.forms.slice(0, 5)" v-loading="formStore.loading">
        <el-table-column prop="name" label="Name" />
        <el-table-column label="Status" width="120">
          <template #default="{ row }">
            <el-tag :type="row.isPublished ? 'success' : 'info'">
              {{ row.isPublished ? 'Published' : 'Draft' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="Fields" width="80">
          <template #default="{ row }">{{ row.fields.length }}</template>
        </el-table-column>
        <el-table-column label="Actions" width="200">
          <template #default="{ row }">
            <el-button size="small" @click="router.push(`/forms/${row.id}/edit`)">Edit</el-button>
            <el-button size="small" @click="router.push(`/forms/${row.id}/responses`)">Responses</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>
