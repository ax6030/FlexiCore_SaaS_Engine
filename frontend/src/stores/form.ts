import { defineStore } from 'pinia'
import { ref } from 'vue'
import { formApi, type FormUpsertPayload } from '../api/forms'
import type { FormDefinition, FormField } from '../types/form'

export const useFormStore = defineStore('form', () => {
  const forms = ref<FormDefinition[]>([])
  const currentForm = ref<FormDefinition | null>(null)
  const loading = ref(false)

  async function fetchAll() {
    loading.value = true
    try {
      const res = await formApi.getAll()
      forms.value = res.data
    } finally {
      loading.value = false
    }
  }

  async function fetchById(formId: string) {
    loading.value = true
    try {
      const res = await formApi.getById(formId)
      currentForm.value = res.data
      return res.data
    } finally {
      loading.value = false
    }
  }

  async function create(payload: FormUpsertPayload) {
    const res = await formApi.create(payload)
    forms.value.unshift(res.data)
    return res.data
  }

  async function update(formId: string, payload: FormUpsertPayload) {
    const res = await formApi.update(formId, payload)
    const idx = forms.value.findIndex((f) => f.id === formId)
    if (idx !== -1) forms.value[idx] = res.data
    currentForm.value = res.data
    return res.data
  }

  async function remove(formId: string) {
    await formApi.delete(formId)
    forms.value = forms.value.filter((f) => f.id !== formId)
  }

  async function togglePublish(formId: string, isPublished: boolean) {
    const res = await formApi.publish(formId, isPublished)
    const idx = forms.value.findIndex((f) => f.id === formId)
    if (idx !== -1) forms.value[idx] = res.data
    if (currentForm.value?.id === formId) currentForm.value = res.data
    return res.data
  }

  return { forms, currentForm, loading, fetchAll, fetchById, create, update, remove, togglePublish }
})
