<script setup>
import { ref, onMounted } from 'vue'
import { eventTypesApi, themesApi, templatesApi } from '@/services/adminApi'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const stats = ref({ eventTypes: 0, templates: 0, themes: 0 })
const recentTemplates = ref([])
const loading = ref(true)

async function loadDashboard() {
  loading.value = true
  try {
    const [etRes, thRes, tRes] = await Promise.all([
      eventTypesApi.list(),
      themesApi.list(),
      templatesApi.list({ pageSize: 4 })
    ])
    stats.value = {
      eventTypes: (etRes.data.items || etRes.data).length,
      themes: (thRes.data.items || thRes.data).length,
      templates: tRes.data.totalCount || (tRes.data.items || tRes.data).length
    }
    recentTemplates.value = (tRes.data.items || tRes.data).slice(0, 4)
  } catch (e) {
    console.error('Failed to load dashboard', e)
  } finally {
    loading.value = false
  }
}

onMounted(loadDashboard)
</script>

<template>
  <div>
    <h2 class="text-3xl font-bold font-[var(--font-display)] text-text mb-2">Admin Dashboard</h2>
    <p class="text-text-secondary mb-8">Welcome back, {{ auth.user?.fullName || 'Admin' }}.</p>

    <div v-if="loading" class="text-center py-12 text-text-muted">Loading...</div>

    <template v-else>
      <!-- KPI Cards -->
      <div class="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        <div class="bg-white p-6 rounded-2xl border border-border shadow-sm">
          <div class="flex justify-between items-center mb-3">
            <span class="text-sm font-medium text-text-secondary">Total Event Types</span>
            <span class="material-symbols-outlined text-primary">category</span>
          </div>
          <div class="text-3xl font-bold font-[var(--font-display)]">{{ stats.eventTypes }}</div>
        </div>
        <div class="bg-white p-6 rounded-2xl border border-border shadow-sm">
          <div class="flex justify-between items-center mb-3">
            <span class="text-sm font-medium text-text-secondary">Total Themes</span>
            <span class="material-symbols-outlined text-amber-600">palette</span>
          </div>
          <div class="text-3xl font-bold font-[var(--font-display)]">{{ stats.themes }}</div>
        </div>
        <div class="bg-white p-6 rounded-2xl border border-border shadow-sm">
          <div class="flex justify-between items-center mb-3">
            <span class="text-sm font-medium text-text-secondary">Total Templates</span>
            <span class="material-symbols-outlined text-rose-500">auto_awesome_motion</span>
          </div>
          <div class="text-3xl font-bold font-[var(--font-display)]">{{ stats.templates }}</div>
        </div>
      </div>

      <!-- Recent Templates -->
      <div class="bg-white rounded-2xl border border-border shadow-sm p-6">
        <div class="flex justify-between items-center mb-6">
          <div>
            <h3 class="text-xl font-bold font-[var(--font-display)]">Top Templates</h3>
            <p class="text-sm text-text-secondary">Most recently created designs.</p>
          </div>
          <router-link to="/admin/templates" class="text-sm text-primary hover:underline">View all &rarr;</router-link>
        </div>
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          <div v-for="t in recentTemplates" :key="t.id"
            class="rounded-xl border border-border overflow-hidden hover:shadow-md transition-shadow">
            <div class="h-32 bg-gradient-to-br from-primary-light to-surface-container flex items-center justify-center">
              <span class="material-symbols-outlined text-3xl text-primary/30">auto_awesome</span>
            </div>
            <div class="p-3">
              <h4 class="font-semibold text-sm text-text truncate">{{ t.name }}</h4>
              <p class="text-xs text-text-secondary">{{ t.eventTypeName }}</p>
            </div>
          </div>
          <div v-if="recentTemplates.length === 0" class="col-span-full text-center py-8 text-text-muted">
            No templates yet. <router-link to="/admin/templates/new" class="text-primary hover:underline">Create one</router-link>
          </div>
        </div>
      </div>
    </template>
  </div>
</template>
