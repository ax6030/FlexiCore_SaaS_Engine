<script setup lang="ts">
import { ref, onMounted, onUnmounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useResponseStore } from '../../stores/response'
import { useFormStore } from '../../stores/form'
import { useAuthStore } from '../../stores/auth'
import { useSignalR } from '../../composables/useSignalR'

const route = useRoute()
const router = useRouter()
const formId = route.params.formId as string

const responseStore = useResponseStore()
const formStore = useFormStore()
const authStore = useAuthStore()
const { connect, disconnect } = useSignalR()

const form = computed(() => formStore.currentForm)
const tenantId = computed(() => authStore.tenantId ?? '')

const selectedResponse = ref<Record<string, unknown> | null>(null)
const showDetail = ref(false)

const searchField = ref('')
const searchValue = ref('')
const isSearching = ref(false)

onMounted(async () => {
  await Promise.all([
    responseStore.fetchByForm(formId),
    formStore.fetchById(formId),
  ])
  if (tenantId.value) {
    await connect(tenantId.value)
  }
})

onUnmounted(() => {
  if (tenantId.value) disconnect(tenantId.value)
})

async function runSearch() {
  if (!searchField.value || !searchValue.value) return
  isSearching.value = true
  await responseStore.search(formId, searchField.value, searchValue.value)
}

async function clearSearch() {
  searchField.value = ''
  searchValue.value = ''
  isSearching.value = false
  await responseStore.fetchByForm(formId)
}

function viewResponse(data: Record<string, unknown>) {
  selectedResponse.value = data
  showDetail.value = true
}
</script>

<template>
  <div>
    <div style="display: flex; align-items: center; gap: 12px; margin-bottom: 24px">
      <el-button link @click="router.push('/forms')">← Back</el-button>
      <h1 style="margin: 0">
        Responses
        <span v-if="form" style="font-weight: 400; font-size: 16px; color: var(--el-text-color-secondary)">
          — {{ form.name }}
        </span>
      </h1>
      <el-badge :value="responseStore.responses.length" type="primary" />
    </div>

    <!-- Search bar (Wildcard Index query) -->
    <el-card style="margin-bottom: 16px">
      <template #header>
        <span>Search Responses</span>
        <el-tag v-if="isSearching" size="small" type="warning" style="margin-left: 8px">Filtered</el-tag>
      </template>
      <el-row :gutter="12" style="align-items: flex-end">
        <el-col :span="8">
          <div style="font-size: 12px; color: var(--el-text-color-secondary); margin-bottom: 4px">Field</div>
          <el-select v-model="searchField" placeholder="Select field" clearable style="width: 100%">
            <el-option
              v-for="field in form?.fields ?? []"
              :key="field.key"
              :label="field.label"
              :value="field.key"
            />
          </el-select>
        </el-col>
        <el-col :span="10">
          <div style="font-size: 12px; color: var(--el-text-color-secondary); margin-bottom: 4px">Value</div>
          <el-input
            v-model="searchValue"
            placeholder="Search value..."
            @keyup.enter="runSearch"
            clearable
          />
        </el-col>
        <el-col :span="6" style="display: flex; gap: 8px">
          <el-button type="primary" @click="runSearch" :disabled="!searchField || !searchValue">
            <el-icon><Search /></el-icon>
            Search
          </el-button>
          <el-button v-if="isSearching" @click="clearSearch">Clear</el-button>
        </el-col>
      </el-row>
    </el-card>

    <el-table
      :data="responseStore.responses"
      v-loading="responseStore.loading"
      style="width: 100%"
    >
      <el-table-column label="Submitted At" width="180">
        <template #default="{ row }">
          {{ new Date(row.submittedAt).toLocaleString() }}
        </template>
      </el-table-column>
      <el-table-column label="IP" width="140" prop="submitterInfo.ip" />

      <el-table-column
        v-for="field in form?.fields ?? []"
        :key="field.key"
        :label="field.label"
        :prop="`data.${field.key}`"
        min-width="120"
        show-overflow-tooltip
      >
        <template #default="{ row }">
          {{ Array.isArray(row.data[field.key]) ? (row.data[field.key] as unknown[]).join(', ') : String(row.data[field.key] ?? '') }}
        </template>
      </el-table-column>

      <el-table-column label="Actions" width="100" align="center">
        <template #default="{ row }">
          <el-button size="small" @click="viewResponse(row.data)">View</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-empty
      v-if="!responseStore.loading && responseStore.responses.length === 0"
      :description="isSearching ? 'No responses match your search.' : 'No responses yet. Share the form link to start collecting data.'"
    />

    <el-dialog v-model="showDetail" title="Response Detail" width="500px">
      <el-descriptions border :column="1" v-if="selectedResponse">
        <el-descriptions-item
          v-for="(val, key) in selectedResponse"
          :key="key"
          :label="String(key)"
        >
          {{ Array.isArray(val) ? val.join(', ') : String(val ?? '') }}
        </el-descriptions-item>
      </el-descriptions>
    </el-dialog>
  </div>
</template>
