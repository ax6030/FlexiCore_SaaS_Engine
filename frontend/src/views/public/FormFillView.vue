<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { formApi } from '../../api/forms'
import type { FormDefinition, FormField } from '../../types/form'

const route = useRoute()
const formId = route.params.formId as string

const form = ref<FormDefinition | null>(null)
const formData = ref<Record<string, unknown>>({})
const loading = ref(true)
const submitting = ref(false)
const submitted = ref(false)
const error = ref('')

onMounted(async () => {
  try {
    const res = await formApi.getPublic(formId)
    form.value = res.data
    // initialize form data
    for (const field of res.data.fields) {
      formData.value[field.key] = field.type === 'Checkbox' ? false : ''
    }
  } catch {
    error.value = 'Form not found or not available.'
  } finally {
    loading.value = false
  }
})

async function submit() {
  if (!form.value) return

  // required validation
  for (const field of form.value.fields) {
    const val = formData.value[field.key]
    if (field.required && (val === '' || val === null || val === undefined)) {
      ElMessage.warning(`"${field.label}" is required.`)
      return
    }
  }

  submitting.value = true
  try {
    await formApi.submit(formId, formData.value)
    submitted.value = true
  } catch {
    ElMessage.error('Submission failed. Please try again.')
  } finally {
    submitting.value = false
  }
}

function getComponent(field: FormField) {
  switch (field.type) {
    case 'TextArea': return 'el-input'
    case 'Number': return 'el-input-number'
    case 'Select': return 'el-select'
    case 'MultiSelect': return 'el-select'
    case 'Checkbox': return 'el-checkbox'
    case 'Date': return 'el-date-picker'
    default: return 'el-input'
  }
}
</script>

<template>
  <div style="max-width: 680px; margin: 40px auto; padding: 0 16px">
    <div v-if="loading" style="text-align: center; padding: 60px">
      <el-icon class="is-loading" :size="40"><Loading /></el-icon>
    </div>

    <el-result v-else-if="error" icon="error" :title="error" />

    <el-result
      v-else-if="submitted"
      icon="success"
      title="Thank you!"
      sub-title="Your response has been submitted."
    />

    <el-card v-else-if="form">
      <template #header>
        <h2 style="margin: 0">{{ form.name }}</h2>
        <p v-if="form.description" style="margin: 8px 0 0; color: var(--el-text-color-secondary)">
          {{ form.description }}
        </p>
      </template>

      <el-form label-position="top" @submit.prevent="submit">
        <el-form-item
          v-for="field in form.fields"
          :key="field.key"
          :label="field.label + (field.required ? ' *' : '')"
        >
          <!-- Text / Email / TextArea -->
          <el-input
            v-if="field.type === 'Text' || field.type === 'Email' || field.type === 'TextArea'"
            v-model="formData[field.key] as string"
            :type="field.type === 'TextArea' ? 'textarea' : field.type === 'Email' ? 'email' : 'text'"
            :rows="field.type === 'TextArea' ? 4 : undefined"
            :maxlength="field.validation?.maxLength"
            style="width: 100%"
          />

          <!-- Number -->
          <el-input-number
            v-else-if="field.type === 'Number'"
            v-model="formData[field.key] as number"
            :min="field.validation?.min"
            :max="field.validation?.max"
            style="width: 100%"
          />

          <!-- Select -->
          <el-select
            v-else-if="field.type === 'Select'"
            v-model="formData[field.key] as string"
            style="width: 100%"
          >
            <el-option v-for="opt in field.options" :key="opt" :label="opt" :value="opt" />
          </el-select>

          <!-- MultiSelect -->
          <el-select
            v-else-if="field.type === 'MultiSelect'"
            v-model="formData[field.key] as string[]"
            multiple
            style="width: 100%"
          >
            <el-option v-for="opt in field.options" :key="opt" :label="opt" :value="opt" />
          </el-select>

          <!-- Checkbox -->
          <el-checkbox
            v-else-if="field.type === 'Checkbox'"
            v-model="formData[field.key] as boolean"
          >
            {{ field.label }}
          </el-checkbox>

          <!-- Date -->
          <el-date-picker
            v-else-if="field.type === 'Date'"
            v-model="formData[field.key] as string"
            type="date"
            value-format="YYYY-MM-DD"
            style="width: 100%"
          />
        </el-form-item>

        <el-button type="primary" native-type="submit" :loading="submitting" size="large" style="width: 100%">
          Submit
        </el-button>
      </el-form>
    </el-card>
  </div>
</template>
