<script setup>
import { ref, reactive, computed, onMounted, watch, shallowRef } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { invitationsApi } from '@/services/invitationApi'
import { useAutosave } from '@/composables/useAutosave'
import InvitationPreview from '@/components/editor/InvitationPreview.vue'
import SectionCoverEditor from '@/components/editor/SectionCoverEditor.vue'
import SectionCoupleEditor from '@/components/editor/SectionCoupleEditor.vue'
import SectionEventDetailsEditor from '@/components/editor/SectionEventDetailsEditor.vue'
import SectionLocationEditor from '@/components/editor/SectionLocationEditor.vue'
import SectionCountdownEditor from '@/components/editor/SectionCountdownEditor.vue'
import SectionGalleryEditor from '@/components/editor/SectionGalleryEditor.vue'
import SectionRsvpEditor from '@/components/editor/SectionRsvpEditor.vue'
import SectionGuestbookClosingEditor from '@/components/editor/SectionGuestbookClosingEditor.vue'
import CoverUploader from '@/components/editor/CoverUploader.vue'
import GalleryManager from '@/components/editor/GalleryManager.vue'
import ShareModal from '@/components/editor/ShareModal.vue'

const route = useRoute()
const router = useRouter()
const loading = ref(true)
const invitation = ref(null)
const sections = ref([])
const activeSectionId = ref(null)
const activeTab = ref('content') // content, theme, sections
const showPreview = ref(true)
const saving = ref(false)
const mediaList = ref([])
const coverImage = ref(null)
const showShareModal = ref(false)

// Theme state
const theme = reactive({ primary: '#3525CD', secondary: '#FEA619', accent: '#F0E6FF', background: '#FFFFFF', text: '#1F2937' })
const headingFont = ref('Playfair Display')
const bodyFont = ref('Inter')

// Parse theme override on load
function parseThemeOverride(json) {
  try {
    const t = typeof json === 'string' ? JSON.parse(json) : json
    if (t.colorPalette) {
      theme.primary = t.colorPalette.primary || theme.primary
      theme.secondary = t.colorPalette.secondary || theme.secondary
      theme.accent = t.colorPalette.accent || theme.accent
      theme.background = t.colorPalette.background || theme.background
      theme.text = t.colorPalette.text || theme.text
    }
    if (t.headingFont) headingFont.value = t.headingFont
    if (t.bodyFont) bodyFont.value = t.bodyFont
  } catch {}
}

// Build theme override JSON
const themeOverrideData = computed(() => ({
  headingFont: headingFont.value,
  bodyFont: bodyFont.value,
  colorPalette: { ...theme }
}))

// Autosave for sections content
const autosaveData = computed(() => ({
  sections: sections.value.map(s => ({ id: s.id, contentJson: s.contentJson, isEnabled: s.isEnabled, order: s.order })),
  themeOverride: themeOverrideData.value,
}))

async function performSave(data) {
  if (!invitation.value) return
  const promises = []

  // Save theme override
  promises.push(invitationsApi.update(invitation.value.id, {
    title: invitation.value.title,
    themeOverrideJson: JSON.stringify(data.themeOverride),
  }))

  // Save each section
  for (const section of data.sections) {
    promises.push(invitationsApi.updateSection(invitation.value.id, section.id, {
      isEnabled: section.isEnabled,
      contentJson: typeof section.contentJson === 'string' ? section.contentJson : JSON.stringify(section.contentJson),
    }))
  }
  await Promise.all(promises)
}

const { saveStatus, statusText, statusColor, saveNow } = useAutosave(autosaveData, performSave, { debounceMs: 1500 })

// Section editor component map
const sectionEditors = {
  Cover: SectionCoverEditor,
  Couple: SectionCoupleEditor,
  EventDetails: SectionEventDetailsEditor,
  Location: SectionLocationEditor,
  Countdown: SectionCountdownEditor,
  Gallery: SectionGalleryEditor,
  Rsvp: SectionRsvpEditor,
  GuestbookClosing: SectionGuestbookClosingEditor,
}

const activeSection = computed(() => sections.value.find(s => s.id === activeSectionId.value))

function parseContent(section) {
  try { return typeof section.contentJson === 'string' ? JSON.parse(section.contentJson) : section.contentJson }
  catch { return {} }
}

function updateSectionContent(section, newContent) {
  section.contentJson = JSON.stringify(newContent)
}

function selectSection(section) {
  activeSectionId.value = section.id
  activeTab.value = 'content'
}

// Section management
function toggleSection(section) {
  section.isEnabled = !section.isEnabled
}

function moveSectionUp(index) {
  if (index === 0) return
  const arr = [...sections.value].sort((a, b) => a.order - b.order)
  const temp = arr[index].order
  arr[index].order = arr[index - 1].order
  arr[index - 1].order = temp
  sections.value = arr
}

function moveSectionDown(index) {
  const arr = [...sections.value].sort((a, b) => a.order - b.order)
  if (index >= arr.length - 1) return
  const temp = arr[index].order
  arr[index].order = arr[index + 1].order
  arr[index + 1].order = temp
  sections.value = arr
}

const sortedSections = computed(() => [...sections.value].sort((a, b) => a.order - b.order))

// Load invitation
onMounted(async () => {
  try {
    const res = await invitationsApi.get(route.params.id)
    invitation.value = res.data
    sections.value = res.data.sections.map(s => ({
      ...s,
      contentJson: typeof s.contentJson === 'string' ? s.contentJson : JSON.stringify(s.contentJson),
    }))
    parseThemeOverride(res.data.themeOverrideJson)
    if (sections.value.length) activeSectionId.value = sections.value[0].id
    // Load media
    try {
      const mediaRes = await invitationsApi.listMedia(route.params.id)
      mediaList.value = mediaRes.data || []
      const cover = mediaList.value.find(m => m.fileType === 'cover')
      if (cover) coverImage.value = cover.fileUrl
    } catch {}
  } catch (err) {
    console.error('Failed to load invitation:', err)
    router.push('/app/invitations')
  } finally {
    loading.value = false
  }
})

const fonts = ['Playfair Display', 'Inter', 'Roboto', 'Poppins', 'Montserrat', 'Lora', 'Merriweather', 'Raleway']
</script>

<template>
  <!-- Loading -->
  <div v-if="loading" class="flex items-center justify-center min-h-[80vh]">
    <div class="text-center">
      <div class="w-10 h-10 border-4 border-primary/20 border-t-primary rounded-full animate-spin mx-auto mb-3"></div>
      <p class="text-gray-500">Memuat editor...</p>
    </div>
  </div>

  <div v-else-if="invitation" class="flex flex-col h-[calc(100vh-0px)] -m-6 md:-m-8">
    <!-- Top bar -->
    <div class="bg-white border-b border-gray-200 px-4 py-2.5 flex items-center justify-between flex-shrink-0">
      <div class="flex items-center gap-3">
        <router-link to="/app/invitations" class="p-1.5 hover:bg-gray-100 rounded-lg transition">
          <span class="material-symbols-outlined text-gray-500 text-[20px]">arrow_back</span>
        </router-link>
        <div>
          <h1 class="text-sm font-semibold text-gray-900 truncate max-w-[200px] md:max-w-none">{{ invitation.title }}</h1>
          <div class="flex items-center gap-2">
            <span class="text-xs px-2 py-0.5 rounded-full font-medium"
              :class="{ 'bg-gray-100 text-gray-600': invitation.status === 'Draft', 'bg-emerald-100 text-emerald-700': invitation.status === 'Published', 'bg-amber-100 text-amber-700': invitation.status === 'Unpublished' }">
              {{ invitation.status }}
            </span>
            <span :class="statusColor" class="text-xs flex items-center gap-1">
              <span v-if="saveStatus === 'saving'" class="w-3 h-3 border-2 border-current/30 border-t-current rounded-full animate-spin"></span>
              {{ statusText }}
            </span>
          </div>
        </div>
      </div>
      <div class="flex items-center gap-2">
        <button @click="showPreview = !showPreview" class="p-2 rounded-lg hover:bg-gray-100 transition lg:hidden">
          <span class="material-symbols-outlined text-gray-500 text-[20px]">{{ showPreview ? 'edit' : 'visibility' }}</span>
        </button>
        <router-link :to="`/app/invitations/${invitation.id}/rsvp`" class="hidden sm:inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg border border-gray-200 text-sm hover:bg-gray-50 transition">
          <span class="material-symbols-outlined text-[16px]">event_upcoming</span> RSVP
        </router-link>
        <router-link :to="`/app/invitations/${invitation.id}/guestbook`" class="hidden sm:inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg border border-gray-200 text-sm hover:bg-gray-50 transition">
          <span class="material-symbols-outlined text-[16px]">book</span> Buku Tamu
        </router-link>
        <button @click="saveNow" :disabled="saveStatus === 'saving'" class="hidden sm:inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg border border-gray-200 text-sm hover:bg-gray-50 transition disabled:opacity-50">
          <span class="material-symbols-outlined text-[16px]">save</span> Simpan
        </button>
        <button v-if="invitation.status !== 'Published'" @click="showShareModal = true" class="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-primary text-white text-sm font-medium hover:bg-primary-dark transition">
          <span class="material-symbols-outlined text-[16px]">publish</span> Publikasi
        </button>
        <button v-else @click="showShareModal = true" class="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-emerald-600 text-white text-sm font-medium hover:bg-emerald-700 transition">
          <span class="material-symbols-outlined text-[16px]">share</span> Bagikan
        </button>
      </div>
    </div>

    <!-- Split view -->
    <div class="flex flex-1 overflow-hidden">
      <!-- Left panel: Editor -->
      <div class="flex-1 overflow-y-auto bg-gray-50" :class="showPreview ? 'hidden lg:block' : ''">
        <!-- Tab bar -->
        <div class="sticky top-0 z-10 bg-white border-b border-gray-200 px-4 flex gap-1">
          <button v-for="tab in [{id:'content',label:'Konten',icon:'edit_note'},{id:'media',label:'Media',icon:'photo_library'},{id:'theme',label:'Tema',icon:'palette'},{id:'sections',label:'Sections',icon:'view_agenda'}]" :key="tab.id" @click="activeTab = tab.id" class="px-4 py-2.5 text-sm font-medium border-b-2 transition flex items-center gap-1.5" :class="activeTab === tab.id ? 'border-primary text-primary' : 'border-transparent text-gray-500 hover:text-gray-700'">
            <span class="material-symbols-outlined text-[16px]">{{ tab.icon }}</span>
            {{ tab.label }}
          </button>
        </div>

        <div class="p-4 md:p-6">
          <!-- Content tab -->
          <div v-if="activeTab === 'content'">
            <!-- Section selector -->
            <div class="flex gap-2 mb-4 overflow-x-auto pb-2">
              <button v-for="s in sortedSections" :key="s.id" @click="selectSection(s)" class="px-3 py-1.5 rounded-lg text-xs font-medium whitespace-nowrap transition flex items-center gap-1.5" :class="activeSectionId === s.id ? 'bg-primary text-white' : 'bg-white text-gray-600 border border-gray-200 hover:border-primary/30'" :style="{ opacity: s.isEnabled ? 1 : 0.5 }">
                {{ s.sectionType }}
              </button>
            </div>

            <!-- Active section editor -->
            <div v-if="activeSection" class="bg-white rounded-xl border border-gray-100 p-5">
              <div class="flex items-center justify-between mb-4">
                <h3 class="font-semibold text-gray-900 flex items-center gap-2">
                  <span class="material-symbols-outlined text-primary text-[20px]">{{ activeSection.sectionType === 'Cover' ? 'photo' : activeSection.sectionType === 'Couple' ? 'favorite' : activeSection.sectionType === 'EventDetails' ? 'event' : activeSection.sectionType === 'Location' ? 'location_on' : activeSection.sectionType === 'Countdown' ? 'timer' : activeSection.sectionType === 'Gallery' ? 'photo_library' : activeSection.sectionType === 'Rsvp' ? 'how_to_reg' : 'mail' }}</span>
                  {{ activeSection.sectionType }}
                </h3>
                <button @click="toggleSection(activeSection)" class="relative w-11 h-6 rounded-full transition-colors" :class="activeSection.isEnabled ? 'bg-primary' : 'bg-gray-200'">
                  <span class="absolute top-0.5 left-0.5 w-5 h-5 bg-white rounded-full shadow transition-transform" :class="activeSection.isEnabled ? 'translate-x-5' : 'translate-x-0'"></span>
                </button>
              </div>

              <component
                :is="sectionEditors[activeSection.sectionType]"
                v-if="sectionEditors[activeSection.sectionType]"
                :content="parseContent(activeSection)"
                @update="(c) => updateSectionContent(activeSection, c)"
              />
              <div v-else class="text-center py-8 text-gray-400">
                <span class="material-symbols-outlined text-4xl mb-2">construction</span>
                <p class="text-sm">Editor untuk section ini belum tersedia</p>
              </div>
            </div>
          </div>

          <!-- Media tab -->
          <div v-if="activeTab === 'media'" class="space-y-6">
            <div class="bg-white rounded-xl border border-gray-100 p-5">
              <CoverUploader
                :invitation-id="invitation.id"
                :cover-image="coverImage"
                @uploaded="(data) => { coverImage = data.fileUrl; mediaList = [...mediaList.filter(m => m.fileType !== 'cover'), data] }"
                @deleted="() => { coverImage = null; mediaList = mediaList.filter(m => m.fileType !== 'cover') }"
              />
            </div>
            <div class="bg-white rounded-xl border border-gray-100 p-5">
              <GalleryManager
                :invitation-id="invitation.id"
                :images="mediaList.filter(m => m.fileType === 'gallery')"
                @updated="(imgs) => { mediaList = [...mediaList.filter(m => m.fileType !== 'gallery'), ...imgs] }"
              />
            </div>
          </div>

          <!-- Theme tab -->
          <div v-if="activeTab === 'theme'" class="space-y-6">
            <div class="bg-white rounded-xl border border-gray-100 p-5">
              <h3 class="font-semibold text-gray-900 mb-4">Warna Tema</h3>
              <div class="grid grid-cols-2 sm:grid-cols-3 gap-4">
                <div v-for="(label, key) in { primary: 'Primary', secondary: 'Secondary', accent: 'Accent', background: 'Background', text: 'Text' }" :key="key">
                  <label class="block text-xs font-medium text-gray-600 mb-1.5">{{ label }}</label>
                  <div class="flex items-center gap-2">
                    <input type="color" :value="theme[key]" @input="theme[key] = $event.target.value" class="w-8 h-8 rounded-lg border border-gray-200 cursor-pointer" />
                    <input type="text" :value="theme[key]" @input="theme[key] = $event.target.value" class="flex-1 px-3 py-1.5 rounded-lg border border-gray-200 text-xs font-mono" />
                  </div>
                </div>
              </div>
            </div>
            <div class="bg-white rounded-xl border border-gray-100 p-5">
              <h3 class="font-semibold text-gray-900 mb-4">Font</h3>
              <div class="grid grid-cols-2 gap-4">
                <div>
                  <label class="block text-xs font-medium text-gray-600 mb-1.5">Font Judul</label>
                  <select v-model="headingFont" class="w-full px-3 py-2 rounded-lg border border-gray-200 text-sm">
                    <option v-for="f in fonts" :key="f" :value="f">{{ f }}</option>
                  </select>
                </div>
                <div>
                  <label class="block text-xs font-medium text-gray-600 mb-1.5">Font Body</label>
                  <select v-model="bodyFont" class="w-full px-3 py-2 rounded-lg border border-gray-200 text-sm">
                    <option v-for="f in fonts" :key="f" :value="f">{{ f }}</option>
                  </select>
                </div>
              </div>
            </div>
            <!-- Theme preview -->
            <div class="bg-white rounded-xl border border-gray-100 p-5">
              <h3 class="font-semibold text-gray-900 mb-3">Preview Tema</h3>
              <div class="rounded-lg p-6 text-center" :style="{ background: theme.background, color: theme.text }">
                <h4 class="text-xl font-bold mb-1" :style="{ color: theme.primary, fontFamily: headingFont }">Judul Contoh</h4>
                <p class="text-sm mb-3" :style="{ fontFamily: bodyFont }">Ini adalah contoh teks body undangan Anda</p>
                <div class="flex gap-2 justify-center">
                  <span class="px-3 py-1 rounded-full text-white text-xs" :style="{ background: theme.primary }">Primary</span>
                  <span class="px-3 py-1 rounded-full text-white text-xs" :style="{ background: theme.secondary }">Secondary</span>
                  <span class="px-3 py-1 rounded-full text-xs" :style="{ background: theme.accent, color: theme.text }">Accent</span>
                </div>
              </div>
            </div>
          </div>

          <!-- Sections tab -->
          <div v-if="activeTab === 'sections'">
            <div class="bg-white rounded-xl border border-gray-100">
              <div class="p-4 border-b border-gray-100">
                <h3 class="font-semibold text-gray-900">Struktur Section</h3>
                <p class="text-xs text-gray-500 mt-1">Atur urutan dan aktifkan/nonaktifkan section</p>
              </div>
              <div class="divide-y divide-gray-50">
                <div v-for="(section, index) in sortedSections" :key="section.id" class="flex items-center gap-3 p-3 hover:bg-gray-50 transition">
                  <div class="flex flex-col gap-0.5">
                    <button @click="moveSectionUp(index)" :disabled="index === 0" class="p-0.5 hover:text-primary disabled:opacity-30 transition">
                      <span class="material-symbols-outlined text-[16px]">expand_less</span>
                    </button>
                    <button @click="moveSectionDown(index)" :disabled="index === sortedSections.length - 1" class="p-0.5 hover:text-primary disabled:opacity-30 transition">
                      <span class="material-symbols-outlined text-[16px]">expand_more</span>
                    </button>
                  </div>
                  <div class="flex-1 min-w-0" @click="selectSection(section)" :style="{ opacity: section.isEnabled ? 1 : 0.5 }">
                    <p class="text-sm font-medium text-gray-900 cursor-pointer hover:text-primary transition">{{ section.sectionType }}</p>
                    <p class="text-xs text-gray-400">Order: {{ section.order }}</p>
                  </div>
                  <button @click="toggleSection(section)" class="relative w-10 h-5 rounded-full transition-colors flex-shrink-0" :class="section.isEnabled ? 'bg-primary' : 'bg-gray-200'">
                    <span class="absolute top-0.5 left-0.5 w-4 h-4 bg-white rounded-full shadow transition-transform" :class="section.isEnabled ? 'translate-x-5' : 'translate-x-0'"></span>
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Right panel: Preview -->
      <div v-show="showPreview" class="w-full lg:w-[400px] xl:w-[420px] border-l border-gray-200 bg-gray-100 overflow-y-auto flex-shrink-0">
        <div class="p-4">
          <InvitationPreview :invitation="invitation" :sections="sections" :theme="theme" :media="mediaList" />
        </div>
      </div>
    </div>
  </div>

  <ShareModal
    v-if="invitation"
    :show="showShareModal"
    :invitation-id="invitation.id"
    :slug="invitation.slug"
    :title="invitation.title"
    @close="showShareModal = false"
    @published="(slug) => { invitation.status = 'Published'; invitation.slug = slug; showShareModal = false }"
  />
</template>
