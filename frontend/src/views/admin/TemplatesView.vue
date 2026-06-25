<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { templatesApi, eventTypesApi } from '@/services/adminApi'
import BaseButton from '@/components/ui/BaseButton.vue'
import { useToast } from '@/composables/useToast'

const router = useRouter()
const toast = useToast()
const templates = ref([])
const eventTypes = ref([])
const loading = ref(false)
const activeFilter = ref('all')
const totalCount = ref(0)

async function fetchData() {
  loading.value = true
  try {
    const [templatesRes, eventTypesRes] = await Promise.all([
      templatesApi.list({ eventTypeId: activeFilter.value !== 'all' ? activeFilter.value : undefined }),
      eventTypesApi.list()
    ])
    templates.value = templatesRes.data.items || templatesRes.data
    totalCount.value = templatesRes.data.totalCount || templates.value.length
    eventTypes.value = eventTypesRes.data.items || eventTypesRes.data
  } catch (e) {
    toast.error('Failed to load data')
  } finally {
    loading.value = false
  }
}

function setFilter(id) {
  activeFilter.value = id
  fetchData()
}

function goToCreate() {
  router.push('/admin/templates/new')
}

function goToEdit(template) {
  router.push(`/admin/templates/${template.id}`)
}

async function handleDelete(template) {
  if (!confirm(`Delete "${template.name}"? This cannot be undone.`)) return
  try {
    await templatesApi.delete(template.id)
    toast.success('Template deleted')
    fetchData()
  } catch (e) {
    toast.error('Failed to delete template')
  }
}

onMounted(fetchData)
</script>

<template>
  <div>
    <!-- Header -->
    <div class="flex justify-between items-end mb-8">
      <div>
        <h2 class="text-3xl font-bold font-[var(--font-display)] text-text">Kelola Templates</h2>
        <p class="text-text-secondary mt-1">Buat dan kelola template undangan digital.</p>
      </div>
      <BaseButton @click="goToCreate" class="flex items-center gap-2">
        <span class="material-symbols-outlined">add_circle</span>
        Tambah Template
      </BaseButton>
    </div>

    <!-- Filters -->
    <div class="flex gap-2 mb-6 flex-wrap">
      <button
        @click="setFilter('all')"
        class="px-4 py-2 rounded-full text-sm font-medium transition-colors"
        :class="activeFilter === 'all' ? 'bg-primary text-white' : 'bg-white text-text-secondary border border-border hover:bg-surface-hover'"
      >
        All Templates
      </button>
      <button
        v-for="et in eventTypes" :key="et.id"
        @click="setFilter(et.id)"
        class="px-4 py-2 rounded-full text-sm font-medium transition-colors"
        :class="activeFilter === et.id ? 'bg-primary text-white' : 'bg-white text-text-secondary border border-border hover:bg-surface-hover'"
      >
        {{ et.name }}
      </button>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="text-center py-12 text-text-muted">Loading...</div>

    <!-- Template Grid -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
      <div v-for="template in templates" :key="template.id"
        class="bg-white rounded-2xl border border-border shadow-sm overflow-hidden hover:shadow-md transition-shadow group">
        <!-- Preview Image -->
        <div class="h-48 bg-gradient-to-br from-primary-light to-surface-container flex items-center justify-center relative">
          <img v-if="template.previewImage" :src="template.previewImage" :alt="template.name" class="w-full h-full object-cover" />
          <span v-else class="material-symbols-outlined text-5xl text-primary/30">auto_awesome</span>

          <!-- Badges -->
          <div class="absolute top-3 left-3 flex gap-2">
            <span class="px-2 py-0.5 rounded text-xs font-bold"
              :class="template.pricingType === 'premium' ? 'bg-amber-400 text-amber-900' : 'bg-gray-200 text-gray-600'">
              {{ template.pricingType?.toUpperCase() || 'FREE' }}
            </span>
            <span class="px-2 py-0.5 rounded text-xs font-bold"
              :class="template.isActive ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'">
              {{ template.isActive ? 'Active' : 'Draft' }}
            </span>
          </div>
        </div>

        <!-- Info -->
        <div class="p-4">
          <h3 class="font-bold text-text">{{ template.name }}</h3>
          <p class="text-sm text-text-secondary mt-1">{{ template.eventTypeName }} Invitation</p>
          <div class="flex items-center justify-between mt-3">
            <span class="text-xs text-text-muted flex items-center gap-1">
              <span class="material-symbols-outlined text-sm">visibility</span>
              {{ template.viewCount || 0 }} views
            </span>
            <span class="text-xs text-text-muted">{{ template.sectionCount || 0 }} sections</span>
          </div>
          <div class="flex gap-2 mt-4">
            <button @click="goToEdit(template)"
              class="flex-1 px-3 py-2 text-sm font-medium text-primary bg-primary-light rounded-lg hover:bg-primary/10 transition-colors">
              Edit Template
            </button>
            <button @click="handleDelete(template)"
              class="px-3 py-2 text-sm font-medium text-danger bg-red-50 rounded-lg hover:bg-red-100 transition-colors">
              <span class="material-symbols-outlined text-base">delete</span>
            </button>
          </div>
        </div>
      </div>

      <!-- Create New Card -->
      <div @click="goToCreate"
        class="border-2 border-dashed border-border rounded-2xl flex flex-col items-center justify-center py-16 cursor-pointer hover:border-primary hover:bg-primary-light/30 transition-colors">
        <span class="material-symbols-outlined text-5xl text-primary">add</span>
        <p class="mt-3 font-semibold text-text">Create New Template</p>
        <p class="text-sm text-text-muted">Start from scratch</p>
      </div>

      <div v-if="templates.length === 0 && !loading" class="col-span-full text-center py-12 text-text-muted">
        No templates found. Create your first template!
      </div>
    </div>
  </div>
</template>
