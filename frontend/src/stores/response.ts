import { defineStore } from 'pinia'
import { ref } from 'vue'
import { responseApi } from '../api/responses'
import type { FormResponse } from '../types/form'

export const useResponseStore = defineStore('response', () => {
  const responses = ref<FormResponse[]>([])
  const loading = ref(false)

  async function fetchByForm(formId: string) {
    loading.value = true
    try {
      const res = await responseApi.getByForm(formId)
      responses.value = res.data
    } finally {
      loading.value = false
    }
  }

  function addResponse(response: FormResponse) {
    responses.value.unshift(response)
  }

  async function search(formId: string, field: string, value: string) {
    loading.value = true
    try {
      const res = await responseApi.search(formId, field, value)
      responses.value = res.data
    } finally {
      loading.value = false
    }
  }

  return { responses, loading, fetchByForm, addResponse, search }
})
