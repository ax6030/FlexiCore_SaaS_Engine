import apiClient from './client'
import type { FormResponse } from '../types/form'

export const responseApi = {
  getByForm: (formId: string) => apiClient.get<FormResponse[]>(`/forms/${formId}/responses`),
  getById: (respId: string) => apiClient.get<FormResponse>(`/responses/${respId}`),
}
