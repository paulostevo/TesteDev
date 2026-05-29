<script setup lang="ts">
import type { Category } from '~/composables/useApi'
import { apiFetch, extractErrorMessage, isValidName } from '~/composables/useApi'
import { messages } from '~/composables/useMessages'

const categories = ref<Category[]>([])
const loading = ref(true)
const errorMessage = ref('')
const toastVisible = ref(false)

const modalVisible = ref(false)
const confirmVisible = ref(false)
const modalMode = ref<'create' | 'edit'>('create')
const editingId = ref<number | null>(null)
const categoryToDelete = ref<Category | null>(null)

const form = reactive({
  name: '',
  description: ''
})

const isNameValid = computed(() => isValidName(form.name))
const modalTitle = computed(() =>
  modalMode.value === 'create' ? messages.categories.createTitle : messages.categories.editTitle
)

async function loadCategories() {
  loading.value = true
  try {
    categories.value = await apiFetch<Category[]>('/api/categorias')
  } catch (error) {
    showError(extractErrorMessage(error))
  } finally {
    loading.value = false
  }
}

function resetForm() {
  form.name = ''
  form.description = ''
  editingId.value = null
}

function openCreateModal() {
  modalMode.value = 'create'
  resetForm()
  modalVisible.value = true
}

function openEditModal(category: Category) {
  modalMode.value = 'edit'
  editingId.value = category.id
  form.name = category.name
  form.description = category.description ?? ''
  modalVisible.value = true
}

function closeModal() {
  modalVisible.value = false
  resetForm()
}

async function saveCategory() {
  if (!isNameValid.value) {
    return
  }

  const payload = {
    name: form.name.trim(),
    description: form.description.trim() || null
  }

  try {
    if (modalMode.value === 'create') {
      const created = await apiFetch<Category>('/api/categorias', {
        method: 'POST',
        body: payload
      })
      categories.value = [...categories.value, created].sort((a, b) => a.name.localeCompare(b.name))
    } else if (editingId.value !== null) {
      const updated = await apiFetch<Category>(`/api/categorias/${editingId.value}`, {
        method: 'PUT',
        body: payload
      })
      categories.value = categories.value
        .map(item => (item.id === updated.id ? updated : item))
        .sort((a, b) => a.name.localeCompare(b.name))
    }

    closeModal()
  } catch (error) {
    showError(extractErrorMessage(error))
  }
}

function askDeleteCategory(category: Category) {
  categoryToDelete.value = category
  confirmVisible.value = true
}

function closeConfirm() {
  confirmVisible.value = false
  categoryToDelete.value = null
}

async function confirmDeleteCategory() {
  if (!categoryToDelete.value) {
    return
  }

  try {
    await apiFetch(`/api/categorias/${categoryToDelete.value.id}`, { method: 'DELETE' })
    categories.value = categories.value.filter(item => item.id !== categoryToDelete.value!.id)
    closeConfirm()
  } catch (error) {
    closeConfirm()
    showError(extractErrorMessage(error))
  }
}

function showError(message: string) {
  errorMessage.value = message
  toastVisible.value = true
}

function closeToast() {
  toastVisible.value = false
}

onMounted(loadCategories)
</script>

<template>
  <div class="page">
    <div class="page-header">
      <div>
        <h1>{{ messages.categories.title }}</h1>
        <p class="page-subtitle">{{ messages.categories.subtitle }}</p>
      </div>
      <button type="button" class="btn btn-primary" @click="openCreateModal">
        {{ messages.categories.new }}
      </button>
    </div>

    <div class="card">
      <div v-if="loading" class="empty-state">{{ messages.common.loading }}</div>
      <div v-else-if="categories.length === 0" class="empty-state">
        {{ messages.categories.empty }}
      </div>
      <div v-else class="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>{{ messages.categories.fields.name }}</th>
              <th>{{ messages.categories.fields.description }}</th>
              <th>{{ messages.common.actions }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="category in categories" :key="category.id">
              <td>{{ category.id }}</td>
              <td><strong>{{ category.name }}</strong></td>
              <td>{{ category.description || '—' }}</td>
              <td>
                <div class="actions">
                  <button type="button" class="btn btn-edit" @click="openEditModal(category)">
                    {{ messages.common.edit }}
                  </button>
                  <button type="button" class="btn btn-danger" @click="askDeleteCategory(category)">
                    {{ messages.common.delete }}
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <AppModal :visible="modalVisible" :title="modalTitle" @close="closeModal">
      <form @submit.prevent="saveCategory">
        <div class="field">
          <label for="category-name">{{ messages.categories.fields.name }}</label>
          <input id="category-name" v-model="form.name" type="text" required />
          <span class="field-hint">Mínimo de 5 caracteres</span>
        </div>
        <div class="field">
          <label for="category-description">{{ messages.categories.fields.description }}</label>
          <textarea id="category-description" v-model="form.description" rows="3" />
        </div>
      </form>

      <template #footer>
        <button type="button" class="btn btn-secondary" @click="closeModal">
          {{ messages.common.cancel }}
        </button>
        <button
          type="button"
          class="btn btn-primary"
          :disabled="!isNameValid"
          @click="saveCategory"
        >
          {{ messages.common.save }}
        </button>
      </template>
    </AppModal>

    <AppConfirmDialog
      :visible="confirmVisible"
      title="Confirmar exclusão"
      :message="categoryToDelete ? messages.categories.deleteConfirm(categoryToDelete.name) : ''"
      :confirm-label="messages.common.delete"
      :cancel-label="messages.common.cancel"
      @confirm="confirmDeleteCategory"
      @cancel="closeConfirm"
    />

    <AppToast :visible="toastVisible" :message="errorMessage" @close="closeToast" />
  </div>
</template>
