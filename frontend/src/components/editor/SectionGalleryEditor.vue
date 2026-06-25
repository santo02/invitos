<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])
function update(field, value) { emit('update', { ...props.content, [field]: value }) }
</script>
<template>
  <div class="space-y-4">
    <p class="text-sm text-gray-500">Galeri foto akan ditampilkan dalam grid. Upload foto akan tersedia di Tahap 6.</p>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Judul Galeri</label>
      <input :value="content.title || ''" @input="update('title', $event.target.value)" type="text" placeholder="Galeri Foto" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
    <div class="grid grid-cols-3 gap-2">
      <div v-for="i in 6" :key="i" class="aspect-square rounded-lg border-2 border-dashed border-gray-200 flex items-center justify-center bg-gray-50">
        <span class="material-symbols-outlined text-gray-300 text-2xl">add_photo_alternate</span>
      </div>
    </div>
    <p class="text-xs text-gray-400 text-center">Upload foto akan segera tersedia</p>
  </div>
</template>
