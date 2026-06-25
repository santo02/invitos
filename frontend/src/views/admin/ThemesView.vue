<script setup>
import { ref, onMounted } from 'vue'
import { themesApi } from '@/services/adminApi'
import BaseButton from '@/components/ui/BaseButton.vue'
import { useToast } from '@/composables/useToast'

const toast = useToast()
const themes = ref([])
const loading = ref(false)
const showDrawer = ref(false)
const editingId = ref(null)
const form = ref({
  name: '', headingFont: 'Playfair Display', bodyFont: 'Inter',
  colorPalette: { primary: '#3525cd', secondary: '#fea619', accent: '#6366f1', background: '#f9f9ff', text: '#121c2a' },
  previewImage: ''
})

const fontOptions = ['Playfair Display', 'Inter', 'Roboto', 'Lora', 'Montserrat', 'Poppins', 'Merriweather', 'Open Sans']
const colorFields = [
  { key: 'primary', label: 'Primary' },
  { key: 'secondary', label: 'Secondary' },
  { key: 'accent', label: 'Accent' },
  { key: 'background', label: 'Background' },
  { key: 'text', label: 'Text' },
]

async function fetchThemes() {
  loading.value = true
  try {
    const { data } = await themesApi.list()
    themes.value = data.items || data
  } catch (e) {
    toast.error('Failed to load themes')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  form.value = {
    name: '', headingFont: 'Playfair Display', bodyFont: 'Inter',
    colorPalette: { primary: '#3525cd', secondary: '#fea619', accent: '#6366f1', background: '#f9f9ff', text: '#121c2a' },
    previewImage: ''
  }
  showDrawer.value = true
}

function openEdit(theme) {
  editingId.value = theme.id
  form.value = {
    name: theme.name, headingFont: theme.headingFont, bodyFont: theme.bodyFont,
    colorPalette: { ...theme.colorPalette },
    previewImage: theme.previewImage || ''
  }
  showDrawer.value = true
}

function closeDrawer() { showDrawer.value = false }

async function handleSave() {
  try {
    if (editingId.value) {
      await themesApi.update(editingId.value, form.value)
      toast.success('Theme updated!')
    } else {
      await themesApi.create(form.value)
      toast.success('Theme created!')
    }
    closeDrawer()
    fetchThemes()
  } catch (e) {
    toast.error(e.response?.data?.message || 'Failed to save theme')
  }
}

async function handleDelete(theme) {
  if (!confirm(`Delete "${theme.name}"? This cannot be undone.`)) return
  try {
    await themesApi.delete(theme.id)
    toast.success('Theme deleted')
    fetchThemes()
  } catch (e) {
    toast.error(e.response?.data?.message || 'Cannot delete (may be used by templates)')
  }
}

onMounted(fetchThemes)
</script>

<template>
  <div>
    <!-- Header -->
    <div class="flex justify-between items-end mb-8">
      <div>
        <h2 class="text-3xl font-bold font-[var(--font-display)] text-text">Kelola Themes</h2>
        <p class="text-text-secondary mt-1">Atur tema visual untuk undangan digital.</p>
      </div>
      <BaseButton @click="openCreate" class="flex items-center gap-2">
        <span class="material-symbols-outlined">add_circle</span>
        Tambah Theme
      </BaseButton>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="text-center py-12 text-text-muted">Loading...</div>

    <!-- Themes Grid -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
      <div v-for="theme in themes" :key="theme.id"
        class="bg-white rounded-2xl border border-border shadow-sm overflow-hidden hover:shadow-md transition-shadow">
        <!-- Color Preview -->
        <div class="h-24 flex" :style="{ background: theme.colorPalette?.background || '#f9f9ff' }">
          <div class="flex-1" :style="{ background: theme.colorPalette?.primary || '#3525cd' }" />
          <div class="flex-1" :style="{ background: theme.colorPalette?.secondary || '#fea619' }" />
          <div class="flex-1" :style="{ background: theme.colorPalette?.accent || '#6366f1' }" />
        </div>
        <div class="p-5">
          <h3 class="text-lg font-bold text-text">{{ theme.name }}</h3>
          <p class="text-sm text-text-secondary mt-1">
            <span class="font-medium">Heading:</span> {{ theme.headingFont }} &middot;
            <span class="font-medium">Body:</span> {{ theme.bodyFont }}
          </p>
          <div class="flex gap-2 mt-3">
            <div v-for="cf in colorFields" :key="cf.key" class="flex items-center gap-1">
              <div class="w-4 h-4 rounded-full border border-border"
                :style="{ background: theme.colorPalette?.[cf.key] || '#ccc' }" :title="cf.label" />
            </div>
          </div>
          <div class="flex gap-2 mt-4">
            <button @click="openEdit(theme)" class="flex-1 px-4 py-2 text-sm font-medium text-primary bg-primary-light rounded-lg hover:bg-primary/10 transition-colors">
              Edit
            </button>
            <button @click="handleDelete(theme)" class="px-4 py-2 text-sm font-medium text-danger bg-red-50 rounded-lg hover:bg-red-100 transition-colors">
              Delete
            </button>
          </div>
        </div>
      </div>

      <div v-if="themes.length === 0" class="col-span-3 text-center py-12 text-text-muted">
        No themes yet. Create one to get started.
      </div>
    </div>

    <!-- Drawer Overlay -->
    <Teleport to="body">
      <div v-if="showDrawer" class="fixed inset-0 z-50">
        <div class="absolute inset-0 bg-black/40 backdrop-blur-sm" @click="closeDrawer" />
        <div class="absolute right-0 top-0 h-full w-full max-w-md bg-white shadow-2xl flex flex-col animate-slide-in">
          <div class="px-6 py-4 border-b border-border flex justify-between items-center bg-surface">
            <div>
              <h3 class="text-xl font-bold font-[var(--font-display)]">{{ editingId ? 'Edit Theme' : 'Tambah Theme' }}</h3>
              <p class="text-sm text-text-secondary">Atur warna dan font tema.</p>
            </div>
            <button class="p-2 hover:bg-surface-hover rounded-full" @click="closeDrawer">
              <span class="material-symbols-outlined">close</span>
            </button>
          </div>

          <div class="flex-1 overflow-y-auto p-6 space-y-6">
            <div>
              <label class="block text-sm font-medium text-text mb-1">Nama Theme</label>
              <input v-model="form.name" type="text"
                class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none" />
            </div>
            <div>
              <label class="block text-sm font-medium text-text mb-1">Heading Font</label>
              <select v-model="form.headingFont"
                class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none bg-white">
                <option v-for="f in fontOptions" :key="f" :value="f">{{ f }}</option>
              </select>
            </div>
            <div>
              <label class="block text-sm font-medium text-text mb-1">Body Font</label>
              <select v-model="form.bodyFont"
                class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none bg-white">
                <option v-for="f in fontOptions" :key="f" :value="f">{{ f }}</option>
              </select>
            </div>

            <!-- Color Palette -->
            <div>
              <label class="block text-sm font-medium text-text mb-2">Color Palette</label>
              <div class="space-y-3">
                <div v-for="cf in colorFields" :key="cf.key" class="flex items-center gap-3">
                  <input type="color" v-model="form.colorPalette[cf.key]"
                    class="w-10 h-10 rounded-lg border border-border cursor-pointer" />
                  <div class="flex-1">
                    <span class="text-sm font-medium text-text">{{ cf.label }}</span>
                    <span class="text-xs text-text-muted ml-2">{{ form.colorPalette[cf.key] }}</span>
                  </div>
                </div>
              </div>
            </div>

            <!-- Preview -->
            <div class="p-4 rounded-xl border border-border"
              :style="{ background: form.colorPalette.background, color: form.colorPalette.text }">
              <p class="text-lg font-bold" :style="{ fontFamily: form.headingFont }">Preview Heading</p>
              <p class="text-sm mt-1" :style="{ fontFamily: form.bodyFont }">Preview body text dengan tema yang dipilih.</p>
              <div class="flex gap-2 mt-3">
                <button class="px-3 py-1 rounded text-white text-sm" :style="{ background: form.colorPalette.primary }">Primary</button>
                <button class="px-3 py-1 rounded text-white text-sm" :style="{ background: form.colorPalette.secondary }">Secondary</button>
              </div>
            </div>
          </div>

          <div class="p-6 border-t border-border bg-surface flex gap-3">
            <button @click="closeDrawer" class="flex-1 px-6 py-2.5 border border-border rounded-xl text-text-secondary hover:bg-surface-hover transition-colors font-medium">
              Batal
            </button>
            <BaseButton @click="handleSave" class="flex-1">Simpan</BaseButton>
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
