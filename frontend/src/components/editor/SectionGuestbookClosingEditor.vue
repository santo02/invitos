<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])
function update(field, value) { emit('update', { ...props.content, [field]: value }) }
</script>
<template>
  <div class="space-y-4">
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Pesan Penutup</label>
      <textarea :value="content.closingMessage || ''" @input="update('closingMessage', $event.target.value)" rows="4" placeholder="Terima kasih atas kehadiran dan doa restunya..." class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition resize-none"></textarea>
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Ucapan Terima Kasih</label>
      <input :value="content.thankYou || ''" @input="update('thankYou', $event.target.value)" type="text" placeholder="Kami yang berbahagia," class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
    <div class="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
      <div>
        <p class="text-sm font-medium text-gray-700">Aktifkan Buku Tamu</p>
        <p class="text-xs text-gray-500">Tamu dapat meninggalkan ucapan</p>
      </div>
      <button @click="update('guestbookEnabled', !content.guestbookEnabled)" class="relative w-11 h-6 rounded-full transition-colors" :class="content.guestbookEnabled !== false ? 'bg-primary' : 'bg-gray-200'">
        <span class="absolute top-0.5 left-0.5 w-5 h-5 bg-white rounded-full shadow transition-transform" :class="content.guestbookEnabled !== false ? 'translate-x-5' : 'translate-x-0'"></span>
      </button>
    </div>
  </div>
</template>
