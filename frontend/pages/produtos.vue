<script setup lang="ts">
import type { Category, Product } from '~/composables/useApi'
import { apiFetch, extractErrorMessage, isValidName } from '~/composables/useApi'
import { messages } from '~/composables/useMessages'

const products = ref<Product[]>([])
const categories = ref<Category[]>([])
const loading = ref(true)
const errorMessage = ref('')
const toastVisible = ref(false)

const modalVisible = ref(false)
const confirmVisible = ref(false)
const modalMode = ref<'create' | 'edit'>('create')
const editingId = ref<number | null>(null)
const productToDelete = ref<Product | null>(null)

const form = reactive({
  name: '',
  description: '',
  price: 0,
  categoryId: 0
})

const isNameValid = computed(() => isValidName(form.name))
const isFormValid = computed(() => isNameValid.value && form.categoryId > 0)
const modalTitle = computed(() =>
  modalMode.value === 'create' ? messages.products.createTitle : messages.products.editTitle
)

async function loadData() {
  loading.value = true
  try {
    const [productsData, categoriesData] = await Promise.all([
      apiFetch<Product[]>('/api/produtos'),
      apiFetch<Category[]>('/api/categorias')
    ])
    products.value = productsData
    categories.value = categoriesData
  } catch (error) {
    showError(extractErrorMessage(error))
  } finally {
    loading.value = false
  }
}

function resetForm() {
  form.name = ''
  form.description = ''
  form.price = 0
  form.categoryId = categories.value[0]?.id ?? 0
  editingId.value = null
}

function openCreateModal() {
  modalMode.value = 'create'
  resetForm()
  modalVisible.value = true
}

function openEditModal(product: Product) {
  modalMode.value = 'edit'
  editingId.value = product.id
  form.name = product.name
  form.description = product.description ?? ''
  form.price = product.price
  form.categoryId = product.categoryId
  modalVisible.value = true
}

function closeModal() {
  modalVisible.value = false
  resetForm()
}

async function saveProduct() {
  if (!isFormValid.value) {
    return
  }

  const payload = {
    name: form.name.trim(),
    description: form.description.trim() || null,
    price: Number(form.price),
    categoryId: form.categoryId
  }

  try {
    if (modalMode.value === 'create') {
      const created = await apiFetch<Product>('/api/produtos', {
        method: 'POST',
        body: payload
      })
      products.value = [...products.value, created].sort((a, b) => a.name.localeCompare(b.name))
    } else if (editingId.value !== null) {
      const updated = await apiFetch<Product>(`/api/produtos/${editingId.value}`, {
        method: 'PUT',
        body: payload
      })
      products.value = products.value
        .map(item => (item.id === updated.id ? updated : item))
        .sort((a, b) => a.name.localeCompare(b.name))
    }

    closeModal()
  } catch (error) {
    showError(extractErrorMessage(error))
  }
}

function askDeleteProduct(product: Product) {
  productToDelete.value = product
  confirmVisible.value = true
}

function closeConfirm() {
  confirmVisible.value = false
  productToDelete.value = null
}

async function confirmDeleteProduct() {
  if (!productToDelete.value) {
    return
  }

  try {
    await apiFetch(`/api/produtos/${productToDelete.value.id}`, { method: 'DELETE' })
    products.value = products.value.filter(item => item.id !== productToDelete.value!.id)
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

function formatPrice(value: number) {
  return value.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' })
}

onMounted(loadData)
</script>

<template>
  <div class="page">
    <div class="page-header">
      <div>
        <h1>{{ messages.products.title }}</h1>
        <p class="page-subtitle">{{ messages.products.subtitle }}</p>
      </div>
      <button
        type="button"
        class="btn btn-primary"
        :disabled="categories.length === 0"
        :title="categories.length === 0 ? messages.products.noCategories : ''"
        @click="openCreateModal"
      >
        {{ messages.products.new }}
      </button>
    </div>

    <div class="card">
      <div v-if="loading" class="empty-state">{{ messages.common.loading }}</div>
      <div v-else-if="products.length === 0" class="empty-state">
        {{ messages.products.empty }}
      </div>
      <div v-else class="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>{{ messages.products.fields.name }}</th>
              <th>{{ messages.products.fields.description }}</th>
              <th>{{ messages.products.fields.price }}</th>
              <th>{{ messages.products.fields.category }}</th>
              <th>{{ messages.common.actions }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="product in products" :key="product.id">
              <td>{{ product.id }}</td>
              <td><strong>{{ product.name }}</strong></td>
              <td>{{ product.description || '—' }}</td>
              <td>{{ formatPrice(product.price) }}</td>
              <td><span class="badge">{{ product.category.name }}</span></td>
              <td>
                <div class="actions">
                  <button type="button" class="btn btn-edit" @click="openEditModal(product)">
                    {{ messages.common.edit }}
                  </button>
                  <button type="button" class="btn btn-danger" @click="askDeleteProduct(product)">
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
      <form @submit.prevent="saveProduct">
        <div class="field">
          <label for="product-name">{{ messages.products.fields.name }}</label>
          <input id="product-name" v-model="form.name" type="text" required />
          <span class="field-hint">Mínimo de 5 caracteres</span>
        </div>
        <div class="field">
          <label for="product-description">{{ messages.products.fields.description }}</label>
          <textarea id="product-description" v-model="form.description" rows="3" />
        </div>
        <div class="field">
          <label for="product-price">{{ messages.products.fields.price }}</label>
          <input id="product-price" v-model.number="form.price" type="number" min="0" step="0.01" />
        </div>
        <div class="field">
          <label for="product-category">{{ messages.products.fields.category }}</label>
          <select id="product-category" v-model.number="form.categoryId">
            <option v-for="category in categories" :key="category.id" :value="category.id">
              {{ category.name }}
            </option>
          </select>
        </div>
      </form>

      <template #footer>
        <button type="button" class="btn btn-secondary" @click="closeModal">
          {{ messages.common.cancel }}
        </button>
        <button
          type="button"
          class="btn btn-primary"
          :disabled="!isFormValid"
          @click="saveProduct"
        >
          {{ messages.common.save }}
        </button>
      </template>
    </AppModal>

    <AppConfirmDialog
      :visible="confirmVisible"
      title="Confirmar exclusão"
      :message="productToDelete ? messages.products.deleteConfirm(productToDelete.name) : ''"
      :confirm-label="messages.common.delete"
      :cancel-label="messages.common.cancel"
      @confirm="confirmDeleteProduct"
      @cancel="closeConfirm"
    />

    <AppToast :visible="toastVisible" :message="errorMessage" @close="closeToast" />
  </div>
</template>
