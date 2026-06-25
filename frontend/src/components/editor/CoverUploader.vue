<script setup>
import { ref } from 'vue'
import { invitationsApi } from '@/services/invitationApi'

const props = defineProps({
  invitationId: { type: String, required: true },
  coverImage: { type: String, default: null },
})
const emit = defineEmits(['uploaded', 'deleted'])

const uploading = ref(false)
const progress = ref(0)
const dragOver = ref(false)

async function handleFileSelect(event) {
  const file = event.target.files?.[0]
  if (file) await uploadFile(file)
  event.target.value = ''
}

function handleDrop(event) {
  event.preventDefault()
  dragOver.value = false
  const file = event.dataTransfer?.files?.[0]
  if (file) uploadFile(file)
}

function handleDragOver(event) {
  event.preventDefault()
  dragOver.value = true
}

function handleDragLeave() {
  dragOver.value = false
}

async function uploadFile(file) {
  if (!file.type.startsWith('image/')) {
    alert('Hanya file gambar yang diperbolehkan')
    return
  }
  if (file.size > 5 * 1024 * 1024) {
    alert('Ukuran file maksimal 5MB')
    return
  }

  uploading.value = true
  progress.value = 0
  try {
    const res = await invitationsApi.uploadMedia(props.invitationId, file, 'cover', (p) => { progress.value = p })
    emit('uploaded', res.data)
  } catch (err) {
    console.error('Upload failed:', err)
    alert(err.response?.data?.message || 'Gagal mengupload gambar')
  } finally {
    uploading.value = false
    progress.value = 0
  }
}

async function handleDelete() {
  if (!props.coverImage) return
  try {
    // Find the media item by URL
    const mediaRes = await invitationsApi.listMedia(props.invitationId)
    const coverMedia = mediaRes.data?.find(m => m.fileType === 'cover')
    if (coverMedia) {
      await invitationsApi.deleteMedia(props.invitationId, coverMedia.id)
      emit('deleted')
    }
  } catch (err) {
    console.error('Delete failed:', err)
  }
}
</script>

<template>
  <div>
    <label class="block text-sm font-medium text-gray-700 mb-2">Gambar Cover</label>

    <!-- Current cover image -->
    <div v-if="coverImage" class="relative group rounded-xl overflow-hidden mb-3">
      <img :src="coverImage" alt="Cover" class="w-full h-48 object-cover" />
      <div class="absolute inset-0 bg-black/40 opacity-0 group-hover:opacity-100 transition flex items-center justify-center gap-2">
        <label class="px-3 py-1.5 bg-white text-gray-900 text-sm rounded-lg cursor-pointer hover:bg-gray-100 transition">
          Ganti
          <input type="file" accept="image/*" class="hidden" @change="handleFileSelect" />
        </label>
        <button @click="handleDelete" class="px-3 py-1.5 bg-danger text-white text-sm rounded-lg hover:bg-danger/80 transition">
          Hapus
        </button>
      </div>
    </div>

    <!-- Upload area -->
    <div v-else
      class="border-2 border-dashed rounded-xl p-8 text-center transition cursor-pointer"
      :class="dragOver ? 'border-primary bg-primary/5' : 'border-gray-200 hover:border-primary/40'"
      @drop="handleDrop"
      @dragover="handleDragOver"
      @dragleave="handleDragLeave"
      @click="$refs.fileInput.click()"
    >
      <div v-if="uploading" class="space-y-2">
        <div class="w-10 h-10 border-4 border-primary/20 border-t-primary rounded-full animate-spin mx-auto"></div>
        <p class="text-sm text-gray-500">Mengupload... {{ progress }}%</p>
        <div class="w-full bg-gray-200 rounded-full h-1.5 max-w-xs mx-auto">
          <div class="bg-primary h-1.5 rounded-full transition-all" :style="{ width: progress + '%' }"></div>
        </div>
      </div>
      <div v-else>
        <span class="material-symbols-outlined text-4xl text-gray-300 mb-2">cloud_upload</span>
        <p class="text-sm text-gray-600 font-medium">Drag & drop atau klik untuk upload</p>
        <p class="text-xs text-gray-400 mt-1">JPG, PNG, WebP (maks 5MB)</p>
      </div>
      <input ref="fileInput" type="file" accept="image/jpeg,image/png,image/webp" class="hidden" @change="handleFileSelect" />
    </div>
  </div>
</template>
