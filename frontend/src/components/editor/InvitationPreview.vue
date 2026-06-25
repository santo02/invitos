<script setup>
import { computed } from 'vue'

const props = defineProps({
  invitation: { type: Object, required: true },
  sections: { type: Array, required: true },
  theme: { type: Object, default: () => ({}) },
  media: { type: Array, default: () => [] }
})

const coverImage = computed(() => props.media.find(m => m.fileType === 'cover')?.fileUrl)
const galleryImages = computed(() => props.media.filter(m => m.fileType === 'gallery').sort((a, b) => a.order - b.order))

const themeColors = computed(() => {
  const t = props.theme || {}
  return {
    '--primary': t.primary || '#3525CD',
    '--secondary': t.secondary || '#FEA619',
    '--accent': t.accent || '#F0E6FF',
    '--bg': t.background || '#FFFFFF',
    '--text': t.text || '#1F2937',
  }
})

const enabledSections = computed(() => 
  props.sections.filter(s => s.isEnabled).sort((a, b) => a.order - b.order)
)

function parseContent(section) {
  try {
    return typeof section.contentJson === 'string' ? JSON.parse(section.contentJson) : section.contentJson
  } catch { return {} }
}

function sectionIcon(type) {
  const icons = { Cover: 'photo', Couple: 'favorite', EventDetails: 'event', Location: 'location_on', Countdown: 'timer', Gallery: 'photo_library', Rsvp: 'how_to_reg', GuestbookClosing: 'mail' }
  return icons[type] || 'article'
}
</script>

<template>
  <div class="bg-white rounded-2xl shadow-xl overflow-hidden max-w-[375px] mx-auto border border-gray-200">
    <!-- Phone frame header -->
    <div class="bg-gray-900 text-white px-4 py-2 flex items-center justify-center text-xs">
      <span class="opacity-60">Preview Undangan</span>
    </div>
    
    <div class="overflow-y-auto max-h-[700px]" :style="{ backgroundColor: themeColors['--bg'], color: themeColors['--text'] }">
      <div v-for="section in enabledSections" :key="section.id" class="border-b border-gray-100 last:border-0">
        
        <!-- Cover Section -->
        <div v-if="section.sectionType === 'Cover'" class="p-8 text-center relative" :style="{ background: `linear-gradient(135deg, ${themeColors['--primary']}15, ${themeColors['--accent']}30)` }">
          <img v-if="coverImage" :src="coverImage" class="absolute inset-0 w-full h-full object-cover opacity-30" />
          <div class="relative z-10">
            <p class="text-xs tracking-widest uppercase mb-4" :style="{ color: themeColors['--primary'] }">Wedding Invitation</p>
            <h2 class="text-2xl font-display font-bold mb-2" :style="{ color: themeColors['--primary'] }">{{ parseContent(section).title || 'Judul Cover' }}</h2>
            <p class="text-sm opacity-70">{{ parseContent(section).subtitle || 'Subjudul' }}</p>
            <p class="text-xs mt-4 opacity-50">{{ parseContent(section).backgroundDescription || '' }}</p>
          </div>
        </div>

        <!-- Couple Section -->
        <div v-else-if="section.sectionType === 'Couple'" class="p-6 text-center">
          <h3 class="text-lg font-display font-semibold mb-4" :style="{ color: themeColors['--primary'] }">Mempelai</h3>
          <div class="space-y-4">
            <div>
              <p class="font-semibold">{{ parseContent(section).bride?.name || 'Nama Mempelai Wanita' }}</p>
              <p class="text-xs opacity-60">Putri dari {{ parseContent(section).bride?.fatherName || '...' }}</p>
            </div>
            <div class="text-2xl" :style="{ color: themeColors['--secondary'] }">&</div>
            <div>
              <p class="font-semibold">{{ parseContent(section).groom?.name || 'Nama Mempelai Pria' }}</p>
              <p class="text-xs opacity-60">Putra dari {{ parseContent(section).groom?.fatherName || '...' }}</p>
            </div>
          </div>
        </div>

        <!-- Event Details -->
        <div v-else-if="section.sectionType === 'EventDetails'" class="p-6 text-center">
          <h3 class="text-lg font-display font-semibold mb-4" :style="{ color: themeColors['--primary'] }">{{ parseContent(section).eventName || 'Detail Acara' }}</h3>
          <div class="bg-gray-50 rounded-lg p-4 space-y-2">
            <p class="text-sm"><span class="font-medium">Tanggal:</span> {{ parseContent(section).date || '-' }}</p>
            <p class="text-sm"><span class="font-medium">Waktu:</span> {{ parseContent(section).time || '-' }}</p>
            <p class="text-sm opacity-70">{{ parseContent(section).description || '' }}</p>
          </div>
        </div>

        <!-- Location -->
        <div v-else-if="section.sectionType === 'Location'" class="p-6 text-center">
          <h3 class="text-lg font-display font-semibold mb-2" :style="{ color: themeColors['--primary'] }">Lokasi</h3>
          <p class="font-medium">{{ parseContent(section).venueName || 'Nama Tempat' }}</p>
          <p class="text-sm opacity-60 mt-1">{{ parseContent(section).address || 'Alamat' }}</p>
          <a v-if="parseContent(section).mapUrl" class="inline-block mt-3 text-xs px-3 py-1.5 rounded-full text-white" :style="{ backgroundColor: themeColors['--primary'] }">Lihat di Maps</a>
        </div>

        <!-- Countdown -->
        <div v-else-if="section.sectionType === 'Countdown'" class="p-6 text-center">
          <h3 class="text-lg font-display font-semibold mb-2" :style="{ color: themeColors['--primary'] }">{{ parseContent(section).label || 'Countdown' }}</h3>
          <div class="flex justify-center gap-3">
            <div v-for="unit in ['Hari', 'Jam', 'Menit', 'Detik']" :key="unit" class="text-center">
              <div class="w-14 h-14 rounded-lg flex items-center justify-center text-white font-bold" :style="{ backgroundColor: themeColors['--primary'] }">0</div>
              <p class="text-xs mt-1 opacity-60">{{ unit }}</p>
            </div>
          </div>
        </div>

        <!-- Gallery -->
        <div v-else-if="section.sectionType === 'Gallery'" class="p-6">
          <h3 class="text-lg font-display font-semibold mb-3 text-center" :style="{ color: themeColors['--primary'] }">{{ parseContent(section).title || 'Galeri' }}</h3>
          <div v-if="galleryImages.length" class="grid grid-cols-3 gap-1 rounded-lg overflow-hidden">
            <div v-for="img in galleryImages" :key="img.id" class="aspect-square bg-gray-100">
              <img :src="img.fileUrl" :alt="img.fileName" class="w-full h-full object-cover" />
            </div>
          </div>
          <div v-else class="grid grid-cols-3 gap-1 rounded-lg overflow-hidden">
            <div v-for="i in 6" :key="i" class="aspect-square bg-gray-100 flex items-center justify-center">
              <span class="material-symbols-outlined text-gray-300">image</span>
            </div>
          </div>
        </div>

        <!-- RSVP -->
        <div v-else-if="section.sectionType === 'Rsvp'" class="p-6 text-center">
          <h3 class="text-lg font-display font-semibold mb-3" :style="{ color: themeColors['--primary'] }">Konfirmasi Kehadiran</h3>
          <p class="text-sm opacity-60 mb-4">Apakah Anda akan menghadiri acara ini?</p>
          <div class="flex gap-2 justify-center">
            <button class="px-4 py-2 rounded-lg text-sm text-white" :style="{ backgroundColor: themeColors['--primary'] }">Hadir</button>
            <button class="px-4 py-2 rounded-lg text-sm border border-gray-200">Tidak Hadir</button>
          </div>
        </div>

        <!-- Guestbook / Closing -->
        <div v-else-if="section.sectionType === 'GuestbookClosing'" class="p-6 text-center">
          <p class="text-sm italic opacity-70 mb-4">{{ parseContent(section).closingMessage || 'Pesan penutup...' }}</p>
          <p class="font-display font-semibold" :style="{ color: themeColors['--primary'] }">{{ parseContent(section).thankYou || 'Terima kasih' }}</p>
        </div>
      </div>
    </div>
  </div>
</template>
