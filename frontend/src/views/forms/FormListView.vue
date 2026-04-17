<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useFormStore } from '../../stores/form'

const formStore = useFormStore()
const router = useRouter()

onMounted(() => formStore.fetchAll())

async function deleteForm(formId: string, name: string) {
  await ElMessageBox.confirm(`Delete "${name}"?`, 'Confirm', { type: 'warning' })
  await formStore.remove(formId)
  ElMessage.success('Form deleted.')
}

async function togglePublish(formId: string, current: boolean) {
  await formStore.togglePublish(formId, !current)
  ElMessage.success(current ? 'Form unpublished.' : 'Form published.')
}

function copyLink(formId: string) {
  const url = `${window.location.origin}/fill/${formId}`
  navigator.clipboard.writeText(url)
  ElMessage.success('Link copied to clipboard.')
}
</script>

<template>
  <div>
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px">
      <h1 style="margin: 0">My Forms</h1>
      <el-button type="primary" @click="router.push('/forms/new')">
        <el-icon><Plus /></el-icon>
        New Form
      </el-button>
    </div>

    <el-table :data="formStore.forms" v-loading="formStore.loading" style="width: 100%">
      <el-table-column prop="name" label="Form Name" min-width="200" />
      <el-table-column prop="description" label="Description" min-width="200" show-overflow-tooltip />
      <el-table-column label="Fields" width="80" align="center">
        <template #default="{ row }">{{ row.fields.length }}</template>
      </el-table-column>
      <el-table-column label="Status" width="110" align="center">
        <template #default="{ row }">
          <el-tag :type="row.isPublished ? 'success' : 'info'">
            {{ row.isPublished ? 'Published' : 'Draft' }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="Updated" width="130">
        <template #default="{ row }">
          {{ new Date(row.updatedAt).toLocaleDateString() }}
        </template>
      </el-table-column>
      <el-table-column label="Actions" width="280" align="center">
        <template #default="{ row }">
          <el-button size="small" @click="router.push(`/forms/${row.id}/edit`)">Edit</el-button>
          <el-button size="small" @click="router.push(`/forms/${row.id}/responses`)">Responses</el-button>
          <el-button
            size="small"
            :type="row.isPublished ? 'warning' : 'success'"
            @click="togglePublish(row.id, row.isPublished)"
          >
            {{ row.isPublished ? 'Unpublish' : 'Publish' }}
          </el-button>
          <el-button v-if="row.isPublished" size="small" @click="copyLink(row.id)">
            <el-icon><Link /></el-icon>
          </el-button>
          <el-button size="small" type="danger" @click="deleteForm(row.id, row.name)">
            <el-icon><Delete /></el-icon>
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-empty v-if="!formStore.loading && formStore.forms.length === 0" description="No forms yet. Create your first form!" />
  </div>
</template>
