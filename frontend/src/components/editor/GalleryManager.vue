<script setup>
import { ref } from 'vue'
import { invitationsApi } from '@/services/invitationApi'

const props = defineProps({
  invitationId: { type: String, required: true },
  images: { type: Array, default: () => [] },
})
const emit = defineEmits(['updated'])

const uploading = ref(false)
const progress = ref(0)
const dragOver = ref(false)

async function handleFileSelect(event) {
  const files = event.target.files
  if (!files?.length) return
  await uploadFiles(Array.from(files))
  event.target.value = ''
}

function handleDrop(event) {
  event.preventDefault()
  dragOver.value = false
  const files = event.dataTransfer?.files
  if (files?.length) uploadFiles(Array.from(files))
}

function handleDragOver(event) { event.preventDefault(); dragOver.value = true }
function handleDragLeave() { dragOver.value = false }

async function uploadFiles(files) {
  const validFiles = files.filter(f => {
    if (!f.type.startsWith('image/')) return false
    if (f.size > 5 * 1024 * 1024) return false
    return true
  })

  if (!validFiles.length) {
    alert('Hanya file gambar (maks 5MB) yang diperbolehkan')
    return
  }

  uploading.value = true
  try {
    for (const file of validFiles) {
      await invitationsApi.uploadMedia(props.invitationId, file, 'gallery')
    }
    // Reload media list
    const res = await invitationsApi.listMedia(props.invitationId)
    emit('updated', res.data?.filter(m => m.fileType === 'gallery') || [])
  } catch (err) {
    console.error('Upload failed:', err)
    alert('Gagal mengupload beberapa gambar')
  } finally {
    uploading.value = false
    progress.value = 0
  }
}

async function handleDelete(mediaId) {
  try {
    await invitationsApi.deleteMedia(props.invitationId, mediaId)
    emit('updated', props.images.filter(img => img.id !== mediaId))
  } catch (err) {
    console.error('Delete failed:', err)
  }
}

function moveImage(index, direction) {
  const arr = [...props.images]
  const newIndex = index + direction
  if (newIndex < 0 || newIndex >= arr.length) return
  ;[arr[index], arr[newIndex]] = [arr[newIndex], arr[index]]
  const items = arr.map((img, i) => ({ id: img.id, order: i }))
  invitationsApi.reorderMedia(props.invitationId, items).catch(console.error)
  emit('updated', arr)
}
</script>

<template>
  <div>
    <div class="flex items-center justify-between mb-3">
      <label class="text-sm font-medium text-gray-700">Galeri Foto</label>
      <span class="text-xs text-gray-400">{{ images.length }} foto</span>
    </div>

    <!-- Upload area -->
    <div
      class="border-2 border-dashed rounded-xl p-6 text-center transition cursor-pointer mb-4"
      :class="dragOver ? 'border-primary bg-primary/5' : 'border-gray-200 hover:border-primary/40'"
      @drop="handleDrop"
      @dragover="handleDragOver"
      @dragleave="handleDragLeave"
      @click="$refs.galleryInput.click()"
    >
      <div v-if="uploading" class="space-y-2">
        <div class="w-8 h-8 border-4 border-primary/20 border-t-primary rounded-full animate-spin mx-auto"></div>
        <p class="text-sm text-gray-500">Mengupload...</p>
      </div>
      <div v-else>
        <span class="material-symbols-outlined text-3xl text-gray-300 mb-1">add_photo_alternate</span>
        <p class="text-sm text-gray-500">Klik atau drag foto ke sini</p>
        <p class="text-xs text-gray-400">JPG, PNG, WebP (maks 5MB per foto)</p>
      </div>
      <input ref="galleryInput" type="file" accept="image/jpeg,image/png,image/webp" multiple class="hidden" @change="handleFileSelect" />
    </div>

    <!-- Gallery grid -->
    <div v-if="images.length" class="grid grid-cols-3 gap-2">
      <div v-for="(img, index) in images" :key="img.id" class="relative group aspect-square rounded-lg overflow-hidden bg-gray-100">
        <img :src="img.fileUrl" :alt="img.fileName" class="w-full h-full object-cover" />
        <!-- Overlay -->
        <div class="absolute inset-0 bg-black/50 opacity-0 group-hover:opacity-100 transition flex flex-col items-center justify-center gap-1">
          <div class="flex gap-1">
            <button v-if="index > 0" @click.stop="moveImage(index, -1)" class="p-1 bg-white/20 rounded hover:bg-white/40 transition">
              <span class="material-symbols-outlined text-white text-[14px]">arrow_upward</span>
            </button>
            <button v-if="index < images.length - 1" @click.stop="moveImage(index, 1)" class="p-1 bg-white/20 rounded hover:bg-white/40 transition">
              <span class="material-symbols-outlined text-white text-[14px]">arrow_downward</span>
            </button>
          </div>
          <button @click.stop="handleDelete(img.id)" class="p-1 bg-danger/80 rounded hover:bg-danger transition">
            <span class="material-symbols-outlined text-white text-[14px]">delete</span>
          </button>
        </div>
        <!-- Order badge -->
        <span class="absolute top-1 left-1 bg-black/50 text-white text-[10px] px-1.5 py-0.5 rounded">{{ index + 1 }}</span>
      </div>
    </div>
  </div>
</template>
