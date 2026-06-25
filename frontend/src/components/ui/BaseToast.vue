<script setup>
import { useToast } from '@/composables/useToast'

const { toasts, removeToast } = useToast()

const typeStyles = {
  success: 'bg-green-50 text-green-800 border-green-200',
  error: 'bg-red-50 text-red-800 border-red-200',
  warning: 'bg-yellow-50 text-yellow-800 border-yellow-200',
  info: 'bg-blue-50 text-blue-800 border-blue-200',
}
</script>

<template>
  <div class="fixed top-4 right-4 z-50 space-y-2">
    <TransitionGroup name="toast">
      <div
        v-for="toast in toasts"
        :key="toast.id"
        :class="[
          'flex items-center justify-between px-4 py-3 rounded-lg border shadow-sm min-w-[300px] max-w-md',
          typeStyles[toast.type] || typeStyles.info,
        ]"
      >
        <span class="text-sm">{{ toast.message }}</span>
        <button
          @click="removeToast(toast.id)"
          class="ml-3 text-current opacity-50 hover:opacity-100"
        >
          &times;
        </button>
      </div>
    </TransitionGroup>
  </div>
</template>

<style scoped>
.toast-enter-active,
.toast-leave-active {
  transition: all 0.3s ease;
}
.toast-enter-from {
  opacity: 0;
  transform: translateX(100px);
}
.toast-leave-to {
  opacity: 0;
  transform: translateX(100px);
}
</style>
