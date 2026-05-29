<script setup lang="ts">
defineProps<{
  title: string
  message: string
  visible: boolean
  confirmLabel?: string
  cancelLabel?: string
}>()

const emit = defineEmits<{
  confirm: []
  cancel: []
}>()
</script>

<template>
  <AppModal :visible="visible" :title="title" @close="emit('cancel')">
    <p class="confirm-message">{{ message }}</p>

    <template #footer>
      <button type="button" class="btn btn-secondary" @click="emit('cancel')">
        {{ cancelLabel ?? 'Cancelar' }}
      </button>
      <button type="button" class="btn btn-danger-solid" @click="emit('confirm')">
        {{ confirmLabel ?? 'Excluir' }}
      </button>
    </template>
  </AppModal>
</template>

<style scoped>
.confirm-message {
  margin: 0;
  color: #475569;
  line-height: 1.6;
}

.btn-danger-solid {
  border: none;
  border-radius: 10px;
  padding: 0.65rem 1rem;
  font-weight: 600;
  background: var(--danger);
  color: #fff;
}

.btn-danger-solid:hover {
  background: var(--danger-hover);
}
</style>
