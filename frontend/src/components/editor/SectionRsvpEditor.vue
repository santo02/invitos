<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])
function update(field, value) { emit('update', { ...props.content, [field]: value }) }
</script>
<template>
  <div class="space-y-4">
    <p class="text-sm text-gray-500">Pengaturan RSVP untuk tamu undangan.</p>
    <div class="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
      <div>
        <p class="text-sm font-medium text-gray-700">Aktifkan RSVP</p>
        <p class="text-xs text-gray-500">Tamu dapat mengkonfirmasi kehadiran</p>
      </div>
      <button @click="update('enabled', !content.enabled)" class="relative w-11 h-6 rounded-full transition-colors" :class="content.enabled !== false ? 'bg-primary' : 'bg-gray-200'">
        <span class="absolute top-0.5 left-0.5 w-5 h-5 bg-white rounded-full shadow transition-transform" :class="content.enabled !== false ? 'translate-x-5' : 'translate-x-0'"></span>
      </button>
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Pertanyaan Tambahan (opsional)</label>
      <textarea :value="content.customQuestion || ''" @input="update('customQuestion', $event.target.value)" rows="2" placeholder="Contoh: Apakah Anda membawa anak?" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition resize-none"></textarea>
    </div>
  </div>
</template>
