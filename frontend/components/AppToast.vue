<script setup lang="ts">
defineProps<{
  message: string
  visible: boolean
}>()

const emit = defineEmits<{
  close: []
}>()
</script>

<template>
  <Teleport to="body">
    <Transition name="toast">
      <div v-if="visible" class="toast" role="alert">
        <span class="toast-icon">!</span>
        <span class="toast-message">{{ message }}</span>
        <button type="button" class="toast-close" aria-label="Fechar" @click="emit('close')">
          ×
        </button>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.toast {
  position: fixed;
  top: 1.25rem;
  right: 1.25rem;
  z-index: 1100;
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  max-width: 420px;
  padding: 1rem 1rem 1rem 1.1rem;
  border-radius: 14px;
  background: #7f1d1d;
  color: #fff;
  box-shadow: 0 18px 40px rgba(127, 29, 29, 0.28);
}

.toast-icon {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 1.5rem;
  height: 1.5rem;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.18);
  font-weight: 700;
  flex-shrink: 0;
}

.toast-message {
  line-height: 1.5;
  padding-top: 0.1rem;
}

.toast-close {
  border: none;
  background: transparent;
  color: inherit;
  font-size: 1.25rem;
  line-height: 1;
  margin-left: auto;
}

.toast-enter-active,
.toast-leave-active {
  transition: opacity 0.2s ease, transform 0.2s ease;
}

.toast-enter-from,
.toast-leave-to {
  opacity: 0;
  transform: translateY(-8px);
}
</style>
