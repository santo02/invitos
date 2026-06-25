<script setup>
import { ref, computed, watch, onMounted } from 'vue'
import { invitationsApi } from '@/services/invitationApi'

const props = defineProps({
  show: { type: Boolean, default: false },
  invitationId: { type: String, required: true },
  slug: { type: String, default: '' },
  title: { type: String, default: '' },
})
const emit = defineEmits(['close', 'published'])

const slugInput = ref('')
const slugStatus = ref({ available: false, message: '' })
const checkingSlug = ref(false)
const publishing = ref(false)
const qrDataUrl = ref('')
const copied = ref(false)
const siteOrigin = window.location.origin

const publicUrl = computed(() => {
  if (!slugInput.value) return ''
  return `${siteOrigin}/${slugInput.value}`
})

const whatsappUrl = computed(() => {
  if (!publicUrl.value) return ''
  const text = encodeURIComponent(`Anda diundang ke acara "${props.title}"\nLihat undangan selengkapnya di: ${publicUrl.value}`)
  return `https://wa.me/?text=${text}`
})

watch(() => props.show, async (val) => {
  if (val) {
    slugInput.value = props.slug || ''
    qrDataUrl.value = ''
    copied.value = false
    if (slugInput.value) checkSlug()
  }
})

let debounceTimer = null
function onSlugInput() {
  if (debounceTimer) clearTimeout(debounceTimer)
  debounceTimer = setTimeout(checkSlug, 500)
}

async function checkSlug() {
  if (!slugInput.value || slugInput.value.length < 3) {
    slugStatus.value = { available: false, message: 'Minimal 3 karakter' }
    return
  }
  if (!/^[a-z0-9-]+$/.test(slugInput.value)) {
    slugStatus.value = { available: false, message: 'Hanya huruf kecil, angka, dan tanda hubung' }
    return
  }
  if (slugInput.value.length > 50) {
    slugStatus.value = { available: false, message: 'Maksimal 50 karakter' }
    return
  }

  checkingSlug.value = true
  try {
    const res = await invitationsApi.checkSlug(props.invitationId, slugInput.value)
    slugStatus.value = res.data
  } catch {
    slugStatus.value = { available: false, message: 'Gagal memeriksa slug' }
  } finally {
    checkingSlug.value = false
  }
}

async function handlePublish() {
  if (!slugStatus.value.available) return
  publishing.value = true
  try {
    // Update slug first
    await invitationsApi.update(props.invitationId, {
      title: props.title,
      slug: slugInput.value,
    })
    // Then publish
    await invitationsApi.publish(props.invitationId)
    generateQR()
    emit('published', slugInput.value)
  } catch (err) {
    console.error('Publish failed:', err)
    alert('Gagal mempublikasi undangan')
  } finally {
    publishing.value = false
  }
}

function generateQR() {
  import('qrcode').then(mod => {
    mod.default.toDataURL(publicUrl.value, { width: 200, margin: 2 }).then(url => {
      qrDataUrl.value = url
    })
  }).catch(err => {
    console.error('QR generation failed:', err)
  })
}

async function copyLink() {
  try {
    await navigator.clipboard.writeText(publicUrl.value)
    copied.value = true
    setTimeout(() => { copied.value = false }, 2000)
  } catch {
    alert('Gagal menyalin link')
  }
}

const slugError = computed(() => slugInput.value && !slugStatus.value.available)
const slugSuccess = computed(() => slugInput.value && slugStatus.value.available)
</script>

<template>
  <Teleport to="body">
    <div v-if="show" class="fixed inset-0 z-50 flex items-center justify-center p-4">
      <div class="absolute inset-0 bg-black/40 backdrop-blur-sm" @click="emit('close')"></div>
      
      <div class="relative bg-white rounded-2xl shadow-2xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <!-- Header -->
        <div class="p-6 border-b border-gray-100">
          <div class="flex items-center justify-between">
            <div>
              <h3 class="text-lg font-display font-bold text-gray-900">Publikasi Undangan</h3>
              <p class="text-sm text-gray-500 mt-1">Atur slug URL dan publikasikan undangan Anda</p>
            </div>
            <button @click="emit('close')" class="p-2 hover:bg-gray-100 rounded-lg transition">
              <span class="material-symbols-outlined">close</span>
            </button>
          </div>
        </div>

        <div class="p-6 space-y-6">
          <!-- Published state -->
          <div v-if="qrDataUrl" class="text-center space-y-4">
            <div class="inline-flex items-center gap-2 px-4 py-2 bg-emerald-50 text-emerald-700 rounded-full text-sm font-medium">
              <span class="material-symbols-outlined text-[18px]">check_circle</span>
              Undangan sudah dipublikasi!
            </div>
            
            <!-- QR Code -->
            <div class="bg-white rounded-xl border border-gray-100 p-4 inline-block">
              <img :src="qrDataUrl" alt="QR Code" class="w-40 h-40 mx-auto" />
            </div>

            <p class="text-sm text-gray-500">Scan QR untuk melihat undangan</p>

            <!-- Public URL -->
            <div class="bg-gray-50 rounded-xl p-4">
              <div class="flex items-center gap-2">
                <input :value="publicUrl" readonly class="flex-1 bg-transparent text-sm text-gray-700 font-medium outline-none text-center" />
                <button @click="copyLink" class="flex items-center gap-1 px-3 py-1.5 bg-primary text-white text-sm rounded-lg hover:bg-primary-dark transition whitespace-nowrap">
                  <span class="material-symbols-outlined text-[16px]">{{ copied ? 'check' : 'content_copy' }}</span>
                  {{ copied ? 'Tersalin' : 'Salin' }}
                </button>
              </div>
            </div>

            <!-- Share buttons -->
            <div class="flex gap-2 justify-center">
              <a :href="whatsappUrl" target="_blank" class="flex items-center gap-2 px-4 py-2.5 bg-green-500 text-white rounded-lg hover:bg-green-600 transition text-sm font-medium">
                <span class="material-symbols-outlined text-[18px]">chat</span>
                Bagikan WhatsApp
              </a>
              <a :href="`mailto:?subject=${encodeURIComponent(title)}&body=${encodeURIComponent('Anda diundang! Lihat undangan di: ' + publicUrl)}`" class="flex items-center gap-2 px-4 py-2.5 bg-blue-500 text-white rounded-lg hover:bg-blue-600 transition text-sm font-medium">
                <span class="material-symbols-outlined text-[18px]">email</span>
                Email
              </a>
            </div>
          </div>

          <!-- Publish form -->
          <div v-else>
            <!-- Slug input -->
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-2">URL Undangan</label>
              <div class="flex items-center gap-2 p-3 bg-gray-50 rounded-lg mb-2">
                <span class="text-sm text-gray-500">{{ siteOrigin }}/</span>
                <input
                  v-model="slugInput"
                  @input="onSlugInput"
                  type="text"
                  placeholder="nama-undangan"
                  maxlength="50"
                  class="flex-1 bg-transparent text-sm font-medium text-gray-900 outline-none"
                />
              </div>
              <div v-if="checkingSlug" class="text-xs text-gray-400 flex items-center gap-1">
                <span class="w-3 h-3 border-2 border-gray-300 border-t-gray-600 rounded-full animate-spin"></span>
                Memeriksa...
              </div>
              <p v-else-if="slugError" class="text-xs text-danger">{{ slugStatus.message }}</p>
              <p v-else-if="slugSuccess" class="text-xs text-emerald-600 flex items-center gap-1">
                <span class="material-symbols-outlined text-[14px]">check_circle</span>
                {{ slugStatus.message }}
              </p>
            </div>

            <!-- Publish button -->
            <button
              @click="handlePublish"
              :disabled="!slugSuccess || publishing"
              class="w-full flex items-center justify-center gap-2 px-4 py-3 bg-primary text-white rounded-xl font-medium hover:bg-primary-dark transition disabled:opacity-50 disabled:cursor-not-allowed"
            >
              <span v-if="publishing" class="w-5 h-5 border-2 border-white/30 border-t-white rounded-full animate-spin"></span>
              <span v-else class="material-symbols-outlined text-[20px]">publish</span>
              {{ publishing ? 'Mempublikasi...' : 'Publikasikan Undangan' }}
            </button>
          </div>
        </div>
      </div>
    </div>
  </Teleport>
</template>
