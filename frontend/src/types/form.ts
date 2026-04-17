export type FieldType = 'Text' | 'Number' | 'Email' | 'Select' | 'MultiSelect' | 'Checkbox' | 'Date' | 'TextArea'

export interface FieldValidation {
  min?: number
  max?: number
  maxLength?: number
}

export interface FormField {
  key: string
  label: string
  type: FieldType
  required: boolean
  options?: string[]
  validation?: FieldValidation
}

export interface FormDefinition {
  id: string
  tenantId: string
  name: string
  description?: string
  fields: FormField[]
  isPublished: boolean
  createdAt: string
  updatedAt: string
}

export interface FormResponse {
  id: string
  tenantId: string
  formId: string
  submittedAt: string
  submitterInfo: { ip?: string; userAgent?: string }
  data: Record<string, unknown>
}
