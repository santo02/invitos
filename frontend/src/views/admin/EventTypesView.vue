<script setup>
import { ref, onMounted } from 'vue'
import { eventTypesApi } from '@/services/adminApi'
import BaseButton from '@/components/ui/BaseButton.vue'
import { useToast } from '@/composables/useToast'

const toast = useToast()
const eventTypes = ref([])
const loading = ref(false)
const showDrawer = ref(false)
const editingId = ref(null)
const form = ref({ name: '', slug: '', description: '', iconName: 'favorite', isActive: true })

const iconOptions = ['favorite', 'cake', 'diamond', 'business', 'child_care', 'celebration', 'local_florist', 'church']

async function fetchEventTypes() {
  loading.value = true
  try {
    const { data } = await eventTypesApi.list()
    eventTypes.value = data.items || data
  } catch (e) {
    toast.error('Failed to load event types')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  form.value = { name: '', slug: '', description: '', iconName: 'favorite', isActive: true }
  showDrawer.value = true
}

function openEdit(et) {
  editingId.value = et.id
  form.value = { name: et.name, slug: et.slug, description: et.description || '', iconName: et.iconName || 'favorite', isActive: et.isActive }
  showDrawer.value = true
}

function closeDrawer() {
  showDrawer.value = false
}

function generateSlug(name) {
  return name.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '')
}

async function handleSave() {
  try {
    if (editingId.value) {
      await eventTypesApi.update(editingId.value, form.value)
      toast.success('Event type updated!')
    } else {
      if (!form.value.slug) form.value.slug = generateSlug(form.value.name)
      await eventTypesApi.create(form.value)
      toast.success('Event type created!')
    }
    closeDrawer()
    fetchEventTypes()
  } catch (e) {
    toast.error(e.response?.data?.message || 'Failed to save event type')
  }
}

async function handleDelete(et) {
  if (!confirm(`Delete "${et.name}"? This cannot be undone.`)) return
  try {
    await eventTypesApi.delete(et.id)
    toast.success('Event type deleted')
    fetchEventTypes()
  } catch (e) {
    toast.error(e.response?.data?.message || 'Cannot delete (may have templates)')
  }
}

async function toggleActive(et) {
  try {
    await eventTypesApi.update(et.id, {
      name: et.name, slug: et.slug, description: et.description,
      iconName: et.iconName, isActive: !et.isActive
    })
    fetchEventTypes()
  } catch (e) {
    toast.error('Failed to toggle status')
  }
}

onMounted(fetchEventTypes)
</script>

<template>
  <div>
    <!-- Header -->
    <div class="flex justify-between items-end mb-8">
      <div>
        <h2 class="text-3xl font-bold font-[var(--font-display)] text-text">Konfigurasi Tipe Event</h2>
        <p class="text-text-secondary mt-1">Kelola kategori acara dan fitur dasar untuk setiap undangan.</p>
      </div>
      <BaseButton @click="openCreate" class="flex items-center gap-2">
        <span class="material-symbols-outlined">add_circle</span>
        Tambah Tipe Event
      </BaseButton>
    </div>

    <!-- Stats Cards -->
    <div class="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
      <div class="bg-white p-6 rounded-2xl border border-border shadow-sm">
        <div class="flex justify-between items-center mb-3">
          <span class="text-sm font-medium text-text-secondary">Total Tipe</span>
          <span class="material-symbols-outlined text-primary">category</span>
        </div>
        <div class="text-2xl font-bold font-[var(--font-display)]">{{ eventTypes.length }} Kategori</div>
      </div>
      <div class="bg-white p-6 rounded-2xl border border-border shadow-sm">
        <div class="flex justify-between items-center mb-3">
          <span class="text-sm font-medium text-text-secondary">Template Aktif</span>
          <span class="material-symbols-outlined text-amber-600">auto_awesome_motion</span>
        </div>
        <div class="text-2xl font-bold font-[var(--font-display)]">
          {{ eventTypes.reduce((sum, et) => sum + (et.templateCount || 0), 0) }} Desain
        </div>
      </div>
      <div class="bg-white p-6 rounded-2xl border border-border shadow-sm">
        <div class="flex justify-between items-center mb-3">
          <span class="text-sm font-medium text-text-secondary">Fitur Terpopuler</span>
          <span class="material-symbols-outlined text-rose-500">star</span>
        </div>
        <div class="text-2xl font-bold font-[var(--font-display)]">RSVP Management</div>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="text-center py-12 text-text-muted">Loading...</div>

    <!-- Data Table -->
    <div v-else class="bg-white rounded-2xl border border-border shadow-sm overflow-hidden">
      <table class="w-full text-left">
        <thead class="bg-surface-hover border-b border-border">
          <tr>
            <th class="px-6 py-3 text-xs font-semibold text-text-secondary uppercase tracking-wider">Icon</th>
            <th class="px-6 py-3 text-xs font-semibold text-text-secondary uppercase tracking-wider">Nama Event</th>
            <th class="px-6 py-3 text-xs font-semibold text-text-secondary uppercase tracking-wider">Deskripsi</th>
            <th class="px-6 py-3 text-xs font-semibold text-text-secondary uppercase tracking-wider text-center">Templates</th>
            <th class="px-6 py-3 text-xs font-semibold text-text-secondary uppercase tracking-wider">Status</th>
            <th class="px-6 py-3 text-xs font-semibold text-text-secondary uppercase tracking-wider text-right">Action</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-border">
          <tr v-for="et in eventTypes" :key="et.id" class="hover:bg-surface-hover transition-colors">
            <td class="px-6 py-4">
              <div class="w-10 h-10 rounded-lg bg-primary-light flex items-center justify-center text-primary">
                <span class="material-symbols-outlined">{{ et.iconName || 'event' }}</span>
              </div>
            </td>
            <td class="px-6 py-4 font-semibold text-text">{{ et.name }}</td>
            <td class="px-6 py-4 text-sm text-text-secondary max-w-xs truncate">{{ et.description }}</td>
            <td class="px-6 py-4 text-center">
              <span class="bg-surface-container px-3 py-1 rounded-full text-xs font-semibold">{{ et.templateCount || 0 }}</span>
            </td>
            <td class="px-6 py-4">
              <button
                @click="toggleActive(et)"
                class="relative inline-flex items-center cursor-pointer"
              >
                <div
                  class="w-11 h-6 rounded-full transition-colors duration-200"
                  :class="et.isActive ? 'bg-primary' : 'bg-gray-300'"
                >
                  <div
                    class="absolute top-0.5 left-0.5 w-5 h-5 bg-white rounded-full shadow transition-transform duration-200"
                    :class="et.isActive ? 'translate-x-5' : 'translate-x-0'"
                  />
                </div>
              </button>
            </td>
            <td class="px-6 py-4 text-right">
              <button @click="openEdit(et)" class="p-2 text-text-secondary hover:text-primary transition-colors">
                <span class="material-symbols-outlined">edit</span>
              </button>
              <button @click="handleDelete(et)" class="p-2 text-text-secondary hover:text-danger transition-colors">
                <span class="material-symbols-outlined">delete</span>
              </button>
            </td>
          </tr>
          <tr v-if="eventTypes.length === 0">
            <td colspan="6" class="px-6 py-12 text-center text-text-muted">No event types yet. Create one to get started.</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Drawer Overlay -->
    <Teleport to="body">
      <div v-if="showDrawer" class="fixed inset-0 z-50">
        <div class="absolute inset-0 bg-black/40 backdrop-blur-sm" @click="closeDrawer" />
        <div class="absolute right-0 top-0 h-full w-full max-w-md bg-white shadow-2xl flex flex-col animate-slide-in">
          <!-- Drawer Header -->
          <div class="px-6 py-4 border-b border-border flex justify-between items-center bg-surface">
            <div>
              <h3 class="text-xl font-bold font-[var(--font-display)]">{{ editingId ? 'Edit Tipe Event' : 'Tambah Tipe Event' }}</h3>
              <p class="text-sm text-text-secondary">Sesuaikan parameter kategori.</p>
            </div>
            <button class="p-2 hover:bg-surface-hover rounded-full" @click="closeDrawer">
              <span class="material-symbols-outlined">close</span>
            </button>
          </div>

          <!-- Drawer Body -->
          <div class="flex-1 overflow-y-auto p-6 space-y-6">
            <div>
              <label class="block text-sm font-medium text-text mb-1">Nama Tipe Event</label>
              <input v-model="form.name" type="text"
                class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none"
                placeholder="e.g. Wedding" />
            </div>
            <div>
              <label class="block text-sm font-medium text-text mb-1">Slug</label>
              <input v-model="form.slug" type="text"
                class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none"
                placeholder="e.g. wedding" />
            </div>
            <div>
              <label class="block text-sm font-medium text-text mb-2">Pilih Icon</label>
              <div class="grid grid-cols-5 gap-2">
                <button
                  v-for="icon in iconOptions" :key="icon"
                  @click="form.iconName = icon"
                  class="aspect-square flex items-center justify-center rounded-lg border-2 transition-colors"
                  :class="form.iconName === icon ? 'border-primary bg-primary-light text-primary' : 'border-border hover:border-primary text-text-secondary'"
                >
                  <span class="material-symbols-outlined">{{ icon }}</span>
                </button>
              </div>
            </div>
            <div>
              <label class="block text-sm font-medium text-text mb-1">Deskripsi Singkat</label>
              <textarea v-model="form.description" rows="4"
                class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none resize-none"
                placeholder="Deskripsi singkat tentang tipe event ini..." />
            </div>
          </div>

          <!-- Drawer Footer -->
          <div class="p-6 border-t border-border bg-surface flex gap-3">
            <button @click="closeDrawer" class="flex-1 px-6 py-2.5 border border-border rounded-xl text-text-secondary hover:bg-surface-hover transition-colors font-medium">
              Batal
            </button>
            <BaseButton @click="handleSave" class="flex-1">
              Simpan Perubahan
            </BaseButton>
          </div>
        </div>
      </div>
    </Teleport>
  </div>
</template>

<style scoped>
@keyframes slide-in {
  from { transform: translateX(100%); }
  to { transform: translateX(0); }
}
.animate-slide-in {
  animation: slide-in 0.3s ease-out;
}
</style>
