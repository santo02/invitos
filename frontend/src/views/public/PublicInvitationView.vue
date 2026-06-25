<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import { publicApi } from '@/services/invitationApi'

const route = useRoute()
const invitation = ref(null)
const loading = ref(true)
const notFound = ref(false)
const errorMessage = ref('')
const mediaList = ref([])
const isPreview = computed(() => route.name === 'preview-invitation')

// Countdown state
const countdown = ref({ days: 0, hours: 0, minutes: 0, seconds: 0 })
let countdownTimer = null

// RSVP state
const rsvpForm = ref({
  name: '',
  phone: '',
  attendance: 'Attending',
  guestCount: 1,
  message: ''
})
const rsvpSubmitted = ref(false)
const rsvpSubmitting = ref(false)
const rsvpError = ref('')

// Guestbook state
const gbForm = ref({ guestName: '', message: '' })
const gbSubmitted = ref(false)
const gbSubmitting = ref(false)
const gbError = ref('')
const guestbookEntries = ref([])

// Active nav section for smooth scroll
const activeSection = ref('')

onMounted(async () => {
  try {
    const identifier = route.params.slug || route.params.token
    const res = isPreview.value
      ? await publicApi.getByPreviewToken(identifier)
      : await publicApi.getBySlug(identifier)
    invitation.value = res.data

    // Load media (cover + gallery)
    try {
      const mediaRes = isPreview.value
        ? await publicApi.getMediaByPreviewToken(identifier)
        : await publicApi.getMediaBySlug(identifier)
      mediaList.value = mediaRes.data || []
    } catch {}

    // Start countdown if there's a Countdown section
    const countdownSection = enabledSections.value.find(s => s.sectionType === 'Countdown')
    if (countdownSection) {
      const content = JSON.parse(countdownSection.contentJson || '{}')
      if (content.targetDate) {
        startCountdown(content.targetDate)
      }
    }

    // Load guestbook entries
    loadGuestbookEntries()
  } catch (err) {
    if (err.response?.status === 404) {
      notFound.value = true
      errorMessage.value = 'Undangan tidak tersedia'
    } else {
      notFound.value = true
      errorMessage.value = 'Terjadi kesalahan'
    }
  } finally {
    loading.value = false
  }
})

onUnmounted(() => {
  if (countdownTimer) clearInterval(countdownTimer)
})

const theme = computed(() => {
  if (!invitation.value?.themeOverrideJson) return null
  try {
    return JSON.parse(invitation.value.themeOverrideJson)
  } catch {
    return null
  }
})

const themeStyle = computed(() => {
  if (!theme.value) return {}
  const colors = theme.value.colorPalette || {}
  return {
    '--primary': colors.primary || '#3525CD',
    '--secondary': colors.secondary || '#FEA619',
    '--accent': colors.accent || '#F0E6FF',
    '--bg': colors.background || '#FFFFFF',
    '--text': colors.text || '#1F2937',
    '--heading-font': theme.value.headingFont || "'Playfair Display', serif",
    '--body-font': theme.value.bodyFont || "'Inter', sans-serif",
  }
})

const enabledSections = computed(() => {
  if (!invitation.value?.sections) return []
  return invitation.value.sections
    .filter(s => s.isEnabled)
    .sort((a, b) => a.order - b.order)
})

const coverImage = computed(() => mediaList.value.find(m => m.fileType === 'cover')?.fileUrl || null)

const galleryImages = computed(() => mediaList.value
  .filter(m => m.fileType === 'gallery')
  .sort((a, b) => a.order - b.order)
)

function parseContent(section) {
  try {
    return JSON.parse(section.contentJson || '{}')
  } catch {
    return {}
  }
}

function scrollToSection(elementId) {
  const el = document.getElementById(elementId)
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'start' })
    activeSection.value = elementId
  }
}

function startCountdown(targetDate) {
  const target = new Date(targetDate).getTime()
  function tick() {
    const now = new Date().getTime()
    const diff = Math.max(0, target - now)
    countdown.value = {
      days: Math.floor(diff / (1000 * 60 * 60 * 24)),
      hours: Math.floor((diff % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60)),
      minutes: Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60)),
      seconds: Math.floor((diff % (1000 * 60)) / 1000),
    }
  }
  tick()
  countdownTimer = setInterval(tick, 1000)
}

// RSVP form methods
async function submitRsvp() {
  rsvpError.value = ''
  rsvpSubmitting.value = true
  try {
    const identifier = route.params.slug || route.params.token
    await publicApi.submitRsvp(identifier, rsvpForm.value)
    rsvpSubmitted.value = true
  } catch (err) {
    rsvpError.value = err.response?.data?.message || 'Gagal mengirim RSVP'
  } finally {
    rsvpSubmitting.value = false
  }
}

function resetRsvpForm() {
  rsvpForm.value = { name: '', phone: '', attendance: 'Attending', guestCount: 1, message: '' }
  rsvpSubmitted.value = false
  rsvpError.value = ''
}

// Guestbook form methods
async function submitGuestbook() {
  gbError.value = ''
  gbSubmitting.value = true
  try {
    const identifier = route.params.slug || route.params.token
    await publicApi.submitGuestbook(identifier, gbForm.value)
    gbSubmitted.value = true
    // Re-fetch entries
    await loadGuestbookEntries()
  } catch (err) {
    gbError.value = err.response?.data?.message || 'Gagal mengirim pesan'
  } finally {
    gbSubmitting.value = false
  }
}

function resetGuestbookForm() {
  gbForm.value = { guestName: '', message: '' }
  gbSubmitted.value = false
  gbError.value = ''
}

async function loadGuestbookEntries() {
  try {
    const identifier = route.params.slug || route.params.token
    const res = await publicApi.getGuestbookPublic(identifier)
    guestbookEntries.value = res.data || []
  } catch {}
}

// Helpers
function getImageUrl(path) {
  if (!path) return ''
  if (path.startsWith('http')) return path
  return `${import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'}${path}`
}
</script>

<template>
  <div v-if="loading" class="min-h-screen flex items-center justify-center bg-gray-50">
    <div class="flex flex-col items-center gap-3">
      <div class="w-10 h-10 border-4 border-primary/20 border-t-primary rounded-full animate-spin"></div>
      <p class="text-gray-500 text-sm">Memuat undangan...</p>
    </div>
  </div>

  <div v-else-if="notFound" class="min-h-screen flex items-center justify-center bg-gray-50 p-6">
    <div class="text-center max-w-md">
      <div class="w-20 h-20 mx-auto mb-6 rounded-full bg-gray-100 flex items-center justify-center">
        <span class="material-symbols-outlined text-4xl text-gray-400">sentiment_dissatisfied</span>
      </div>
      <h1 class="text-2xl font-display font-bold text-gray-900 mb-2">Undangan Tidak Tersedia</h1>
      <p class="text-gray-500 mb-6">{{ errorMessage || 'Undangan yang Anda cari tidak ditemukan atau sudah tidak aktif.' }}</p>
      <a href="/" class="inline-flex items-center gap-2 px-6 py-3 bg-primary text-white rounded-xl text-sm font-medium hover:opacity-90 transition">
        <span class="material-symbols-outlined text-[18px]">home</span>
        Kembali ke Beranda
      </a>
    </div>
  </div>

  <div v-else-if="invitation" :style="themeStyle" class="min-h-screen" :class="[theme?.colorPalette?.background ? '' : 'bg-white']" style="background-color: var(--bg); color: var(--text); font-family: var(--body-font);">
    
    <!-- Preview Banner -->
    <div v-if="isPreview" class="fixed top-0 left-0 right-0 z-50 bg-amber-500 text-white text-center py-2 px-4 text-sm font-medium">
      <span class="material-symbols-outlined text-[16px] align-text-bottom">visibility</span>
      Preview Mode &mdash; Undangan ini belum dipublikasi. 
      <router-link to="/login" class="underline font-semibold hover:text-amber-100">Login</router-link>
    </div>
    
    <!-- Floating Navigation -->
    <nav v-if="enabledSections.length > 1" class="fixed top-0 left-0 right-0 z-40 bg-white/90 backdrop-blur-md border-b border-gray-100" :class="isPreview ? 'mt-10' : ''">
      <div class="max-w-lg mx-auto px-4 py-2 flex gap-2 overflow-x-auto scrollbar-hide">
        <button
          v-for="section in enabledSections"
          :key="section.id"
          @click="scrollToSection('section-' + section.id)"
          class="px-3 py-1.5 text-xs font-medium rounded-full whitespace-nowrap transition shrink-0"
          :class="activeSection === 'section-' + section.id ? 'text-white' : 'text-gray-600 hover:bg-gray-100'"
          :style="activeSection === 'section-' + section.id ? { backgroundColor: 'var(--primary)' } : {}"
        >
          {{ { Cover: 'Pembuka', Couple: 'Mempelai', EventDetails: 'Acara', Location: 'Lokasi', Countdown: 'Hitung Mundur', Gallery: 'Galeri', Rsvp: 'RSVP', GuestbookClosing: 'Tamu' }[section.sectionType] || section.sectionType }}
        </button>
      </div>
    </nav>

    <!-- Spacer for fixed nav -->
    <div v-if="enabledSections.length > 1" :class="isPreview ? 'h-[4.5rem]' : 'h-12'"></div>

    <!-- Sections -->
    <div class="max-w-lg mx-auto">
      <!-- Cover Section -->
      <div v-for="section in enabledSections" :key="section.id" :id="'section-' + section.id" class="relative">
        
        <!-- COVER -->
        <section v-if="section.sectionType === 'Cover'" class="relative min-h-screen flex items-center justify-center px-6 text-center overflow-hidden">
          <div v-if="coverImage" class="absolute inset-0">
            <img :src="getImageUrl(coverImage)" class="w-full h-full object-cover" alt="" />
            <div class="absolute inset-0 bg-gradient-to-b from-black/50 via-black/30 to-black/70"></div>
          </div>
          <div v-else class="absolute inset-0" :style="{ background: `linear-gradient(135deg, var(--primary), var(--secondary))` }"></div>
          <div class="relative z-10 space-y-6">
            <p class="text-white/80 text-sm tracking-widest uppercase" v-if="invitation.eventTypeName">{{ invitation.eventTypeName === 'Wedding' ? 'The Wedding of' : 'Birthday' }}</p>
            <h1 class="text-4xl md:text-5xl font-display font-bold text-white leading-tight" style="font-family: var(--heading-font);">
              {{ parseContent(section).title || invitation.title }}
            </h1>
            <p v-if="parseContent(section).subtitle" class="text-white/80 text-lg">{{ parseContent(section).subtitle }}</p>
            <div class="pt-4">
              <span class="inline-block w-12 h-0.5 bg-white/60 rounded-full"></span>
            </div>
            <p class="text-white/60 text-xs" v-if="parseContent(section).scrollHint">{{ parseContent(section).scrollHint }}</p>
            <button @click="scrollToSection('section-' + (enabledSections[1]?.id || section.id))" class="animate-bounce text-white/60">
              <span class="material-symbols-outlined text-3xl">keyboard_arrow_down</span>
            </button>
          </div>
        </section>

        <!-- COUPLE (Wedding) -->
        <section v-else-if="section.sectionType === 'Couple'" class="py-16 px-6 text-center">
          <div class="space-y-6">
            <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">Mempelai</h2>
            <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-8 mt-8">
              <!-- Bride -->
              <div class="space-y-3">
                <div class="w-32 h-32 mx-auto rounded-full overflow-hidden border-4" :style="{ borderColor: 'var(--accent)' }">
                  <img v-if="parseContent(section).bride?.photo" :src="getImageUrl(parseContent(section).bride.photo)" class="w-full h-full object-cover" alt="" />
                  <div v-else class="w-full h-full flex items-center justify-center" :style="{ backgroundColor: 'var(--accent)' }">
                    <span class="material-symbols-outlined text-3xl" :style="{ color: 'var(--primary)' }">face</span>
                  </div>
                </div>
                <h3 class="text-xl font-display font-bold" style="font-family: var(--heading-font);">{{ parseContent(section).bride?.name || 'Nama Pengantin Wanita' }}</h3>
                <p class="text-sm text-gray-500">{{ parseContent(section).bride?.nickname ? `(${parseContent(section).bride.nickname})` : '' }}</p>
                <p class="text-sm text-gray-600">{{ parseContent(section).bride?.bio || '' }}</p>
              </div>

              <!-- Groom -->
              <div class="space-y-3">
                <div class="w-32 h-32 mx-auto rounded-full overflow-hidden border-4" :style="{ borderColor: 'var(--accent)' }">
                  <img v-if="parseContent(section).groom?.photo" :src="getImageUrl(parseContent(section).groom.photo)" class="w-full h-full object-cover" alt="" />
                  <div v-else class="w-full h-full flex items-center justify-center" :style="{ backgroundColor: 'var(--accent)' }">
                    <span class="material-symbols-outlined text-3xl" :style="{ color: 'var(--primary)' }">face</span>
                  </div>
                </div>
                <h3 class="text-xl font-display font-bold" style="font-family: var(--heading-font);">{{ parseContent(section).groom?.name || 'Nama Pengantin Pria' }}</h3>
                <p class="text-sm text-gray-500">{{ parseContent(section).groom?.nickname ? `(${parseContent(section).groom.nickname})` : '' }}</p>
                <p class="text-sm text-gray-600">{{ parseContent(section).groom?.bio || '' }}</p>
              </div>
            </div>
          </div>
        </section>

        <!-- EVENT DETAILS -->
        <section v-else-if="section.sectionType === 'EventDetails'" class="py-16 px-6 text-center" :style="{ backgroundColor: 'var(--accent)' }">
          <div class="space-y-6">
            <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">Acara</h2>
            <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>
            
            <div class="space-y-4 mt-8">
              <div v-if="parseContent(section).eventName" class="text-lg font-semibold">{{ parseContent(section).eventName }}</div>
              <div class="flex items-center justify-center gap-2 text-gray-600">
                <span class="material-symbols-outlined" :style="{ color: 'var(--primary)' }">calendar_today</span>
                <span>{{ parseContent(section).date || '' }}</span>
              </div>
              <div v-if="parseContent(section).time" class="flex items-center justify-center gap-2 text-gray-600">
                <span class="material-symbols-outlined" :style="{ color: 'var(--primary)' }">schedule</span>
                <span>{{ parseContent(section).time }}</span>
              </div>
              <p v-if="parseContent(section).description" class="text-gray-600 max-w-md mx-auto">{{ parseContent(section).description }}</p>
              <p v-if="parseContent(section).dressCode" class="text-sm text-gray-500 italic">Dress code: {{ parseContent(section).dressCode }}</p>
            </div>
          </div>
        </section>

        <!-- LOCATION -->
        <section v-else-if="section.sectionType === 'Location'" class="py-16 px-6 text-center">
          <div class="space-y-6">
            <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">Lokasi</h2>
            <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>
            
            <div class="space-y-4 mt-8">
              <h3 v-if="parseContent(section).venueName" class="text-lg font-semibold">{{ parseContent(section).venueName }}</h3>
              <div class="flex items-start justify-center gap-2 text-gray-600">
                <span class="material-symbols-outlined mt-0.5" :style="{ color: 'var(--primary)' }">location_on</span>
                <p class="max-w-sm">{{ parseContent(section).address || '' }}</p>
              </div>
              <a v-if="parseContent(section).mapUrl" :href="parseContent(section).mapUrl" target="_blank" class="inline-flex items-center gap-2 px-6 py-3 rounded-xl text-sm font-medium text-white transition" :style="{ backgroundColor: 'var(--primary)' }">
                <span class="material-symbols-outlined text-[18px]">map</span>
                Buka Google Maps
              </a>
            </div>
          </div>
        </section>

        <!-- COUNTDOWN -->
        <section v-else-if="section.sectionType === 'Countdown'" class="py-16 px-6 text-center" :style="{ backgroundColor: 'var(--accent)' }">
          <div class="space-y-6">
            <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">{{ parseContent(section).label || 'Hitung Mundur' }}</h2>
            <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>
            
            <div class="grid grid-cols-4 gap-3 mt-8 max-w-sm mx-auto">
              <div class="bg-white rounded-xl p-3 shadow-sm">
                <div class="text-3xl font-bold" :style="{ color: 'var(--primary)' }">{{ countdown.days }}</div>
                <div class="text-xs text-gray-500 mt-1">Hari</div>
              </div>
              <div class="bg-white rounded-xl p-3 shadow-sm">
                <div class="text-3xl font-bold" :style="{ color: 'var(--primary)' }">{{ countdown.hours }}</div>
                <div class="text-xs text-gray-500 mt-1">Jam</div>
              </div>
              <div class="bg-white rounded-xl p-3 shadow-sm">
                <div class="text-3xl font-bold" :style="{ color: 'var(--primary)' }">{{ countdown.minutes }}</div>
                <div class="text-xs text-gray-500 mt-1">Menit</div>
              </div>
              <div class="bg-white rounded-xl p-3 shadow-sm">
                <div class="text-3xl font-bold" :style="{ color: 'var(--primary)' }">{{ countdown.seconds }}</div>
                <div class="text-xs text-gray-500 mt-1">Detik</div>
              </div>
            </div>
          </div>
        </section>

        <!-- GALLERY -->
        <section v-else-if="section.sectionType === 'Gallery'" class="py-16 px-6 text-center">
          <div class="space-y-6">
            <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">{{ parseContent(section).title || 'Galeri' }}</h2>
            <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>
            
            <div class="mt-8">
              <div v-if="galleryImages.length" class="grid grid-cols-2 gap-3">
                <div v-for="img in galleryImages" :key="img.id" class="aspect-square rounded-xl overflow-hidden bg-gray-100">
                  <img :src="getImageUrl(img.fileUrl)" :alt="img.fileName" class="w-full h-full object-cover" />
                </div>
              </div>
              <div v-else class="grid grid-cols-2 gap-3">
                <div v-for="i in 4" :key="i" class="aspect-square rounded-xl overflow-hidden bg-gray-100">
                  <div class="w-full h-full flex items-center justify-center text-gray-300">
                    <span class="material-symbols-outlined text-4xl">image</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </section>

        <!-- RSVP FORM -->
        <section v-else-if="section.sectionType === 'Rsvp'" class="py-16 px-6 text-center">
          <div class="space-y-6">
            <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">RSVP</h2>
            <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>
            <p class="text-gray-500 max-w-md mx-auto">{{ parseContent(section).description || 'Silakan konfirmasi kehadiran Anda' }}</p>

            <form v-if="!rsvpSubmitted" @submit.prevent="submitRsvp" class="max-w-sm mx-auto space-y-4 text-left">
              <!-- Name -->
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Nama <span class="text-red-500">*</span></label>
                <input v-model="rsvpForm.name" type="text" required
                  class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-emerald-500/20 focus:border-emerald-500 outline-none transition"
                  :style="{ '--tw-ring-color': 'var(--primary)' }" />
              </div>

              <!-- Phone -->
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">No. Telepon</label>
                <input v-model="rsvpForm.phone" type="tel"
                  class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-emerald-500/20 focus:border-emerald-500 outline-none transition" />
              </div>

              <!-- Attendance -->
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-2">Kehadiran <span class="text-red-500">*</span></label>
                <div class="grid grid-cols-3 gap-2">
                  <button type="button" @click="rsvpForm.attendance = 'Attending'"
                    :class="['px-3 py-2 text-sm font-medium rounded-lg border transition', rsvpForm.attendance === 'Attending' ? 'bg-emerald-500 text-white border-emerald-500' : 'bg-white text-gray-600 border-gray-200 hover:border-emerald-300']">
                    Hadir
                  </button>
                  <button type="button" @click="rsvpForm.attendance = 'Maybe'"
                    :class="['px-3 py-2 text-sm font-medium rounded-lg border transition', rsvpForm.attendance === 'Maybe' ? 'bg-amber-500 text-white border-amber-500' : 'bg-white text-gray-600 border-gray-200 hover:border-amber-300']">
                    Ragu
                  </button>
                  <button type="button" @click="rsvpForm.attendance = 'NotAttending'"
                    :class="['px-3 py-2 text-sm font-medium rounded-lg border transition', rsvpForm.attendance === 'NotAttending' ? 'bg-red-500 text-white border-red-500' : 'bg-white text-gray-600 border-gray-200 hover:border-red-300']">
                    Tidak
                  </button>
                </div>
              </div>

              <!-- Guest Count (only if attending) -->
              <div v-if="rsvpForm.attendance === 'Attending'">
                <label class="block text-sm font-medium text-gray-700 mb-1">Jumlah Tamu</label>
                <select v-model.number="rsvpForm.guestCount"
                  class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-emerald-500/20 focus:border-emerald-500 outline-none transition">
                  <option :value="1">1 orang</option>
                  <option :value="2">2 orang</option>
                  <option :value="3">3 orang</option>
                  <option :value="4">4 orang</option>
                  <option :value="5">5 orang</option>
                </select>
              </div>

              <!-- Message -->
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-1">Pesan (opsional)</label>
                <textarea v-model="rsvpForm.message" rows="3"
                  class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-emerald-500/20 focus:border-emerald-500 outline-none transition resize-none"></textarea>
              </div>

              <!-- Submit -->
              <button type="submit" :disabled="rsvpSubmitting"
                class="w-full py-3 px-6 rounded-lg font-medium text-white transition disabled:opacity-50"
                :style="{ backgroundColor: 'var(--primary)' }">
                <span v-if="rsvpSubmitting">Mengirim...</span>
                <span v-else>Kirim</span>
              </button>

              <!-- Error -->
              <p v-if="rsvpError" class="text-red-500 text-sm text-center">{{ rsvpError }}</p>
            </form>

            <!-- Success message -->
            <div v-else class="py-8 space-y-4">
              <div class="w-16 h-16 mx-auto rounded-full bg-emerald-100 flex items-center justify-center">
                <span class="material-symbols-outlined text-emerald-500 text-3xl">check</span>
              </div>
              <h3 class="text-xl font-semibold">Terima Kasih!</h3>
              <p class="text-gray-500">Konfirmasi kehadiran Anda telah diterima.</p>
              <button @click="resetRsvpForm"
                class="text-sm underline text-gray-400 hover:text-gray-600 transition">Kirim ulang</button>
            </div>
          </div>
        </section>

        <!-- GUESTBOOK + CLOSING -->
        <section v-else-if="section.sectionType === 'GuestbookClosing'" class="py-16 px-6 text-center" :style="{ backgroundColor: 'var(--accent)' }">
          <div class="space-y-8">
            <!-- Guestbook Form -->
            <div class="space-y-4">
              <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">Buku Tamu</h2>
              <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>
              <p class="text-gray-500 text-sm">Tinggalkan pesan untuk kami</p>

              <form v-if="!gbSubmitted" @submit.prevent="submitGuestbook" class="max-w-sm mx-auto space-y-3 text-left">
                <input v-model="gbForm.guestName" type="text" placeholder="Nama Anda" required
                  class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 outline-none transition text-sm" />
                <textarea v-model="gbForm.message" rows="3" placeholder="Tulis pesan..." required
                  class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 outline-none transition text-sm resize-none"></textarea>
                <button type="submit" :disabled="gbSubmitting"
                  class="w-full py-2.5 rounded-lg font-medium text-white text-sm transition disabled:opacity-50"
                  :style="{ backgroundColor: 'var(--primary)' }">
                  <span v-if="gbSubmitting">Mengirim...</span>
                  <span v-else>Kirim Pesan</span>
                </button>
                <p v-if="gbError" class="text-red-500 text-sm text-center">{{ gbError }}</p>
              </form>
              <div v-else class="py-4 space-y-2">
                <div class="w-12 h-12 mx-auto rounded-full bg-emerald-100 flex items-center justify-center">
                  <span class="material-symbols-outlined text-emerald-500 text-2xl">check</span>
                </div>
                <p class="text-sm text-gray-500">Terima kasih, pesan Anda telah kami terima!</p>
                <button @click="resetGuestbookForm" class="text-xs underline text-gray-400 hover:text-gray-600 transition">Tulis lagi</button>
              </div>
            </div>

            <!-- Recent Guestbook Entries -->
            <div v-if="guestbookEntries.length > 0" class="space-y-3 max-w-sm mx-auto">
              <div class="border-t border-gray-200/50 pt-6"></div>
              <div v-for="entry in guestbookEntries" :key="entry.id"
                class="bg-white/80 rounded-lg p-4 text-left shadow-sm">
                <p class="font-medium text-sm text-gray-800">{{ entry.guestName }}</p>
                <p class="text-sm text-gray-500 mt-1">{{ entry.message }}</p>
                <p class="text-xs text-gray-400 mt-2">{{ formatDate(entry.createdAt) }}</p>
              </div>
            </div>

            <!-- Closing Message -->
            <div class="border-t border-gray-200/50 pt-8 space-y-4">
              <h2 class="text-2xl md:text-3xl font-display font-bold" style="font-family: var(--heading-font); color: var(--primary);">{{ parseContent(section).closingMessage || 'Terima Kasih' }}</h2>
              <div class="w-16 h-0.5 mx-auto rounded-full" :style="{ backgroundColor: 'var(--secondary)' }"></div>
              <p class="text-gray-600 max-w-md mx-auto">{{ parseContent(section).thankYou || '' }}</p>
              <div class="flex items-center justify-center gap-2 text-gray-400 text-xs pt-2">
                <span class="material-symbols-outlined text-[16px]">favorite</span>
                <span>Terima kasih atas doa dan kehadirannya</span>
              </div>
            </div>
          </div>
        </section>
      </div>

      <!-- Footer -->
      <div class="py-8 px-6 text-center">
        <p class="text-xs text-gray-400">Dibuat dengan ❤ menggunakan Invitos</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.scrollbar-hide::-webkit-scrollbar {
  display: none;
}
.scrollbar-hide {
  -ms-overflow-style: none;
  scrollbar-width: none;
}
</style>
