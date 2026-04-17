import apiClient from './client'
import type { FormDefinition, FormField } from '../types/form'

export interface FormUpsertPayload {
  name: string
  description?: string
  fields: FormField[]
}

export const formApi = {
  getAll: () => apiClient.get<FormDefinition[]>('/forms'),
  getById: (formId: string) => apiClient.get<FormDefinition>(`/forms/${formId}`),
  create: (data: FormUpsertPayload) => apiClient.post<FormDefinition>('/forms', data),
  update: (formId: string, data: FormUpsertPayload) =>
    apiClient.put<FormDefinition>(`/forms/${formId}`, data),
  delete: (formId: string) => apiClient.delete(`/forms/${formId}`),
  publish: (formId: string, isPublished: boolean) =>
    apiClient.post<FormDefinition>(`/forms/${formId}/publish`, { isPublished }),
  getPublic: (formId: string) => apiClient.get<FormDefinition>(`/public/forms/${formId}`),
  submit: (formId: string, data: Record<string, unknown>) =>
    apiClient.post(`/public/forms/${formId}/submit`, { data }),
}
