<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { templatesApi, eventTypesApi, themesApi } from '@/services/adminApi'
import BaseButton from '@/components/ui/BaseButton.vue'
import { useToast } from '@/composables/useToast'

const route = useRoute()
const router = useRouter()
const toast = useToast()

const templateId = route.params.id
const isNew = !templateId
const activeTab = ref('general')

const template = ref({
  name: '', description: '', eventTypeId: '', themeId: '',
  previewImage: '', isActive: true, pricingType: 'free'
})
const sections = ref([])
const eventTypes = ref([])
const themes = ref([])
const loading = ref(false)
const saving = ref(false)

const sectionTypeLabels = {
  Cover: 'Cover Page', Couple: 'Couple Profiles', EventDetails: 'Event Details',
  Location: 'Location', Countdown: 'Countdown', Gallery: 'Gallery Grid',
  Rsvp: 'RSVP Form', GuestbookClosing: 'Guestbook & Closing'
}

async function loadData() {
  loading.value = true
  try {
    const [etRes, thRes] = await Promise.all([eventTypesApi.list(), themesApi.list()])
    eventTypes.value = etRes.data.items || etRes.data
    themes.value = thRes.data.items || thRes.data

    if (templateId) {
      const { data } = await templatesApi.get(templateId)
      template.value = {
        name: data.name, description: data.description || '', eventTypeId: data.eventTypeId,
        themeId: data.themeId, previewImage: data.previewImage || '',
        isActive: data.isActive, pricingType: data.pricingType || 'free'
      }
      const secRes = await templatesApi.getSections(templateId)
      sections.value = (secRes.data || []).map(s => ({
        ...s, editing: false, editContent: s.defaultContentJson
      }))
    }
  } catch (e) {
    toast.error('Failed to load data')
  } finally {
    loading.value = false
  }
}

async function handleSave() {
  saving.value = true
  try {
    if (isNew) {
      const { data } = await templatesApi.create(template.value)
      toast.success('Template created!')
      router.replace(`/admin/templates/${data.id}`)
    } else {
      await templatesApi.update(templateId, template.value)
      toast.success('Template saved!')
    }
  } catch (e) {
    toast.error(e.response?.data?.message || 'Failed to save')
  } finally {
    saving.value = false
  }
}

async function handleSaveSections() {
  saving.value = true
  try {
    const payload = {
      sections: sections.value.map(s => ({
        id: s.id, order: s.order, isEnabled: s.isEnabled,
        defaultContentJson: s.editContent || s.defaultContentJson
      }))
    }
    await templatesApi.updateSections(templateId, payload)
    toast.success('Sections saved!')
  } catch (e) {
    toast.error('Failed to save sections')
  } finally {
    saving.value = false
  }
}

function moveSection(index, direction) {
  const newIndex = index + direction
  if (newIndex < 0 || newIndex >= sections.value.length) return
  const temp = sections.value[index].order
  sections.value[index].order = sections.value[newIndex].order
  sections.value[newIndex].order = temp
  sections.value.sort((a, b) => a.order - b.order)
}

function toggleSection(section) {
  section.isEnabled = !section.isEnabled
}

const selectedTheme = computed(() => themes.value.find(t => t.id === template.value.themeId))

onMounted(loadData)
</script>

<template>
  <div class="flex h-[calc(100vh-64px)]">
    <!-- Left: Config Panel -->
    <div class="flex-1 overflow-y-auto p-6">
      <!-- Header -->
      <div class="flex items-center gap-4 mb-6">
        <button @click="router.push('/admin/templates')" class="p-2 hover:bg-surface-hover rounded-lg transition-colors">
          <span class="material-symbols-outlined">arrow_back</span>
        </button>
        <div class="flex-1">
          <h2 class="text-2xl font-bold font-[var(--font-display)] text-text">
            Editor: {{ template.name || 'New Template' }}
          </h2>
          <span class="text-xs px-2 py-0.5 rounded bg-amber-100 text-amber-700 font-semibold">DRAFTING STAGE</span>
        </div>
        <BaseButton @click="handleSave" :loading="saving" class="flex items-center gap-2">
          <span class="material-symbols-outlined">save</span>
          Save Template
        </BaseButton>
      </div>

      <!-- Tabs -->
      <div class="flex gap-4 border-b border-border mb-6">
        <button v-for="tab in [{id:'general',label:'Informasi Umum'},{id:'theme',label:'Tema & Gaya'},{id:'sections',label:'Struktur Section'}]"
          :key="tab.id" @click="activeTab = tab.id"
          class="pb-3 text-sm font-medium transition-colors border-b-2"
          :class="activeTab === tab.id ? 'border-primary text-primary' : 'border-transparent text-text-secondary hover:text-text'"
        >{{ tab.label }}</button>
      </div>

      <!-- General Tab -->
      <div v-if="activeTab === 'general'" class="space-y-5 max-w-lg">
        <div>
          <label class="block text-sm font-medium text-text mb-1">Nama Template</label>
          <input v-model="template.name" type="text"
            class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none" />
        </div>
        <div>
          <label class="block text-sm font-medium text-text mb-1">Deskripsi</label>
          <textarea v-model="template.description" rows="3"
            class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none resize-none" />
        </div>
        <div>
          <label class="block text-sm font-medium text-text mb-1">Tipe Acara</label>
          <select v-model="template.eventTypeId"
            class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none bg-white">
            <option value="" disabled>Select event type...</option>
            <option v-for="et in eventTypes" :key="et.id" :value="et.id">{{ et.name }}</option>
          </select>
        </div>
        <div>
          <label class="block text-sm font-medium text-text mb-1">Kategori</label>
          <div class="flex gap-2">
            <button v-for="pt in ['free','premium']" :key="pt"
              @click="template.pricingType = pt"
              class="px-5 py-2 rounded-lg text-sm font-medium transition-colors"
              :class="template.pricingType === pt ? 'bg-primary text-white' : 'bg-surface-hover text-text-secondary'">
              {{ pt === 'free' ? 'Free' : 'Premium' }}
            </button>
          </div>
        </div>
        <div class="flex items-center gap-3">
          <label class="text-sm font-medium text-text">Aktifkan Template</label>
          <button @click="template.isActive = !template.isActive"
            class="relative inline-flex items-center cursor-pointer">
            <div class="w-11 h-6 rounded-full transition-colors"
              :class="template.isActive ? 'bg-primary' : 'bg-gray-300'">
              <div class="absolute top-0.5 left-0.5 w-5 h-5 bg-white rounded-full shadow transition-transform"
                :class="template.isActive ? 'translate-x-5' : 'translate-x-0'" />
            </div>
          </button>
        </div>
      </div>

      <!-- Theme Tab -->
      <div v-if="activeTab === 'theme'" class="space-y-5 max-w-lg">
        <div>
          <label class="block text-sm font-medium text-text mb-1">Theme</label>
          <select v-model="template.themeId"
            class="w-full px-4 py-2 border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none bg-white">
            <option value="" disabled>Select theme...</option>
            <option v-for="th in themes" :key="th.id" :value="th.id">{{ th.name }}</option>
          </select>
        </div>
        <div v-if="selectedTheme" class="p-4 rounded-xl border border-border">
          <h4 class="font-semibold mb-3">Color Preview</h4>
          <div class="flex gap-3">
            <div v-for="(val, key) in selectedTheme.colorPalette" :key="key" class="text-center">
              <div class="w-12 h-12 rounded-lg border border-border" :style="{ background: val }" />
              <p class="text-xs mt-1 text-text-secondary capitalize">{{ key }}</p>
            </div>
          </div>
          <p class="text-sm text-text-secondary mt-3">
            Fonts: {{ selectedTheme.headingFont }} / {{ selectedTheme.bodyFont }}
          </p>
        </div>
      </div>

      <!-- Sections Tab -->
      <div v-if="activeTab === 'sections'" class="space-y-4">
        <div v-if="sections.length === 0" class="text-center py-8 text-text-muted">
          Save the template first to generate default sections.
        </div>
        <div v-for="(section, idx) in sections" :key="section.id"
          class="bg-white rounded-xl border border-border p-4">
          <div class="flex items-center justify-between">
            <div class="flex items-center gap-3">
              <span class="material-symbols-outlined text-text-secondary">grid_view</span>
              <span class="font-semibold text-text">{{ sectionTypeLabels[section.sectionType] || section.sectionType }}</span>
              <span v-if="section.isEnabled" class="material-symbols-outlined text-green-500 text-sm">check_circle</span>
              <span v-else class="material-symbols-outlined text-gray-400 text-sm">cancel</span>
            </div>
            <div class="flex items-center gap-1">
              <button @click="moveSection(idx, -1)" class="p-1.5 hover:bg-surface-hover rounded" :disabled="idx === 0">
                <span class="material-symbols-outlined text-sm">arrow_upward</span>
              </button>
              <button @click="moveSection(idx, 1)" class="p-1.5 hover:bg-surface-hover rounded" :disabled="idx === sections.length - 1">
                <span class="material-symbols-outlined text-sm">arrow_downward</span>
              </button>
              <button @click="toggleSection(section)" class="p-1.5 hover:bg-surface-hover rounded">
                <span class="material-symbols-outlined text-sm">{{ section.isEnabled ? 'visibility_off' : 'visibility' }}</span>
              </button>
            </div>
          </div>
          <!-- Content Editor -->
          <div class="mt-3">
            <label class="text-xs text-text-muted uppercase tracking-wider font-semibold">Default Content JSON</label>
            <textarea v-model="section.editContent" rows="3"
              class="mt-1 w-full px-3 py-2 text-sm border border-border rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent outline-none resize-none font-mono" />
          </div>
        </div>
        <BaseButton v-if="sections.length > 0" @click="handleSaveSections" :loading="saving" class="mt-4">
          Save Sections
        </BaseButton>
      </div>
    </div>

    <!-- Right: Live Preview -->
    <div class="w-[380px] border-l border-border bg-surface flex flex-col items-center justify-center p-6">
      <div class="text-xs font-semibold text-green-600 flex items-center gap-1 mb-4">
        <span class="w-2 h-2 rounded-full bg-green-500" />
        LIVE PREVIEW AKTIF
      </div>
      <!-- Phone Frame -->
      <div class="w-[300px] h-[560px] bg-white rounded-3xl border-4 border-gray-800 shadow-2xl overflow-hidden flex flex-col">
        <div class="flex-1 overflow-y-auto p-6 flex flex-col items-center justify-center text-center"
          :style="{
            background: selectedTheme?.colorPalette?.background || '#f9f9ff',
            color: selectedTheme?.colorPalette?.text || '#121c2a',
            fontFamily: selectedTheme?.bodyFont || 'Inter'
          }">
          <p class="text-xs uppercase tracking-widest mb-2"
            :style="{ color: selectedTheme?.colorPalette?.secondary || '#fea619' }">
            The Wedding Of
          </p>
          <h1 class="text-3xl font-bold mb-4"
            :style="{ fontFamily: selectedTheme?.headingFont || 'Playfair Display', color: selectedTheme?.colorPalette?.primary || '#3525cd' }">
            {{ template.name || 'Preview' }}
          </h1>
          <p class="text-sm text-text-secondary">Sabtu, 24 Agustus 2024</p>
          <button class="mt-6 px-6 py-2 rounded-full text-white text-sm"
            :style="{ background: selectedTheme?.colorPalette?.primary || '#3525cd' }">
            Buka Undangan
          </button>
          <p class="mt-8 text-lg font-bold"
            :style="{ fontFamily: selectedTheme?.headingFont || 'Playfair Display', color: selectedTheme?.colorPalette?.primary || '#3525cd' }">
            Kami yang Berbahagia
          </p>
        </div>
      </div>
    </div>
  </div>
</template>
