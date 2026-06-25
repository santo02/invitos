<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import AuthLayout from '@/layouts/AuthLayout.vue'
import AppLayout from '@/layouts/AppLayout.vue'
import AdminLayout from '@/layouts/AdminLayout.vue'
import BaseToast from '@/components/ui/BaseToast.vue'

const route = useRoute()

const layout = computed(() => {
  switch (route.meta.layout) {
    case 'auth': return AuthLayout
    case 'app': return AppLayout
    case 'admin': return AdminLayout
    default: return null
  }
})
</script>

<template>
  <BaseToast />
  <component v-if="layout" :is="layout">
    <RouterView />
  </component>
  <RouterView v-else />
</template>
