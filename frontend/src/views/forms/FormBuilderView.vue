<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { useFormStore } from '../../stores/form'
import type { FormField, FieldType } from '../../types/form'

const route = useRoute()
const router = useRouter()
const formStore = useFormStore()

const formId = route.params.formId as string | undefined
const isEdit = !!formId

const formName = ref('')
const formDescription = ref('')
const fields = ref<FormField[]>([])
const saving = ref(false)

const showFieldDialog = ref(false)
const editingIndex = ref<number | null>(null)
const fieldDraft = ref<FormField>({
  key: '',
  label: '',
  type: 'Text',
  required: false,
  options: [],
})
const optionInput = ref('')

const fieldTypes: FieldType[] = ['Text', 'Number', 'Email', 'Select', 'MultiSelect', 'Checkbox', 'Date', 'TextArea']
const hasOptions = (type: FieldType) => type === 'Select' || type === 'MultiSelect'

onMounted(async () => {
  if (isEdit) {
    const form = await formStore.fetchById(formId!)
    formName.value = form.name
    formDescription.value = form.description ?? ''
    fields.value = JSON.parse(JSON.stringify(form.fields))
  }
})

function openAddField() {
  editingIndex.value = null
  fieldDraft.value = { key: '', label: '', type: 'Text', required: false, options: [] }
  optionInput.value = ''
  showFieldDialog.value = true
}

function openEditField(index: number) {
  editingIndex.value = index
  fieldDraft.value = JSON.parse(JSON.stringify(fields.value[index]))
  optionInput.value = ''
  showFieldDialog.value = true
}

function addOption() {
  if (!optionInput.value.trim()) return
  fieldDraft.value.options = [...(fieldDraft.value.options ?? []), optionInput.value.trim()]
  optionInput.value = ''
}

function removeOption(i: number) {
  fieldDraft.value.options?.splice(i, 1)
}

function saveField() {
  if (!fieldDraft.value.key || !fieldDraft.value.label) {
    ElMessage.warning('Key and Label are required.')
    return
  }
  if (editingIndex.value !== null) {
    fields.value[editingIndex.value] = { ...fieldDraft.value }
  } else {
    fields.value.push({ ...fieldDraft.value })
  }
  showFieldDialog.value = false
}

function removeField(index: number) {
  fields.value.splice(index, 1)
}

function moveField(index: number, direction: -1 | 1) {
  const target = index + direction
  if (target < 0 || target >= fields.value.length) return
  const tmp = fields.value[index] as FormField
  fields.value[index] = fields.value[target] as FormField
  fields.value[target] = tmp
}

// HTML5 drag-and-drop reordering
const dragIndex = ref<number | null>(null)

function onDragStart(index: number) {
  dragIndex.value = index
}

function onDrop(targetIndex: number) {
  if (dragIndex.value === null || dragIndex.value === targetIndex) return
  const moved = fields.value.splice(dragIndex.value, 1)[0] as FormField
  fields.value.splice(targetIndex, 0, moved)
  dragIndex.value = null
}

async function save() {
  if (!formName.value.trim()) {
    ElMessage.warning('Form name is required.')
    return
  }
  saving.value = true
  try {
    const payload = {
      name: formName.value.trim(),
      description: formDescription.value.trim() || undefined,
      fields: fields.value,
    }
    if (isEdit) {
      await formStore.update(formId!, payload)
      ElMessage.success('Form saved.')
    } else {
      const newForm = await formStore.create(payload)
      ElMessage.success('Form created.')
      router.replace(`/forms/${newForm.id}/edit`)
    }
  } catch {
    ElMessage.error('Failed to save form.')
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <div>
    <div style="display: flex; align-items: center; gap: 12px; margin-bottom: 24px">
      <el-button link @click="router.push('/forms')">← Back</el-button>
      <h1 style="margin: 0">{{ isEdit ? 'Edit Form' : 'New Form' }}</h1>
    </div>

    <el-card style="margin-bottom: 16px">
      <el-form label-position="top">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="Form Name" required>
              <el-input v-model="formName" placeholder="e.g. Customer Order Form" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="Description">
              <el-input v-model="formDescription" placeholder="Optional description" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </el-card>

    <el-card style="margin-bottom: 16px">
      <template #header>
        <div style="display: flex; justify-content: space-between; align-items: center">
          <span>Fields ({{ fields.length }})</span>
          <el-button type="primary" size="small" @click="openAddField">
            <el-icon><Plus /></el-icon>
            Add Field
          </el-button>
        </div>
      </template>

      <el-empty v-if="fields.length === 0" description="No fields yet. Add a field to get started." />

      <div v-for="(field, index) in fields" :key="field.key + index"
        draggable="true"
        @dragstart="onDragStart(index)"
        @dragover.prevent
        @drop="onDrop(index)"
        style="display: flex; align-items: center; gap: 8px; padding: 10px; border: 1px solid var(--el-border-color); border-radius: 6px; margin-bottom: 8px; background: var(--el-bg-color); cursor: grab"
      >
        <el-icon style="cursor: grab; color: var(--el-text-color-secondary)"><Rank /></el-icon>
        <div style="flex: 1">
          <span style="font-weight: 600">{{ field.label }}</span>
          <span style="color: var(--el-text-color-secondary); margin-left: 8px; font-size: 12px">
            key: {{ field.key }} · {{ field.type }}
            <el-tag v-if="field.required" size="small" type="danger" style="margin-left: 4px">required</el-tag>
          </span>
        </div>
        <el-button-group>
          <el-button size="small" @click="moveField(index, -1)" :disabled="index === 0">↑</el-button>
          <el-button size="small" @click="moveField(index, 1)" :disabled="index === fields.length - 1">↓</el-button>
        </el-button-group>
        <el-button size="small" @click="openEditField(index)">Edit</el-button>
        <el-button size="small" type="danger" @click="removeField(index)">
          <el-icon><Delete /></el-icon>
        </el-button>
      </div>
    </el-card>

    <el-button type="primary" :loading="saving" @click="save" size="large">
      {{ isEdit ? 'Save Changes' : 'Create Form' }}
    </el-button>

    <!-- Field Editor Dialog -->
    <el-dialog v-model="showFieldDialog" :title="editingIndex !== null ? 'Edit Field' : 'Add Field'" width="500px">
      <el-form :model="fieldDraft" label-position="top">
        <el-row :gutter="12">
          <el-col :span="12">
            <el-form-item label="Field Key" required>
              <el-input v-model="fieldDraft.key" placeholder="e.g. shoe_size" :disabled="editingIndex !== null" />
              <div style="font-size: 11px; color: var(--el-text-color-secondary)">lowercase_with_underscores</div>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="Label" required>
              <el-input v-model="fieldDraft.label" placeholder="e.g. Shoe Size" />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row :gutter="12">
          <el-col :span="12">
            <el-form-item label="Type">
              <el-select v-model="fieldDraft.type" style="width: 100%">
                <el-option v-for="t in fieldTypes" :key="t" :label="t" :value="t" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="Required">
              <el-switch v-model="fieldDraft.required" />
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item v-if="hasOptions(fieldDraft.type)" label="Options">
          <div style="width: 100%">
            <el-tag
              v-for="(opt, i) in fieldDraft.options"
              :key="i"
              closable
              @close="removeOption(i)"
              style="margin: 0 4px 4px 0"
            >{{ opt }}</el-tag>
            <div style="display: flex; gap: 8px; margin-top: 8px">
              <el-input v-model="optionInput" placeholder="Add option" @keyup.enter="addOption" size="small" />
              <el-button size="small" @click="addOption">Add</el-button>
            </div>
          </div>
        </el-form-item>

        <el-form-item v-if="fieldDraft.type === 'Number'" label="Validation">
          <el-row :gutter="12" style="width: 100%">
            <el-col :span="12">
              <el-input-number v-model="fieldDraft.validation!.min" placeholder="Min" style="width: 100%" />
            </el-col>
            <el-col :span="12">
              <el-input-number v-model="fieldDraft.validation!.max" placeholder="Max" style="width: 100%" />
            </el-col>
          </el-row>
        </el-form-item>

        <el-form-item v-if="fieldDraft.type === 'Text' || fieldDraft.type === 'TextArea'" label="Max Length">
          <el-input-number v-model="fieldDraft.validation!.maxLength" placeholder="Max characters" style="width: 100%" />
        </el-form-item>
      </el-form>

      <template #footer>
        <el-button @click="showFieldDialog = false">Cancel</el-button>
        <el-button type="primary" @click="saveField">
          {{ editingIndex !== null ? 'Update' : 'Add' }}
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>
