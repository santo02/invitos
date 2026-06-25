<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])
function update(field, value) { emit('update', { ...props.content, [field]: value }) }
</script>
<template>
  <div class="space-y-4">
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Nama Tempat</label>
      <input :value="content.venueName || ''" @input="update('venueName', $event.target.value)" type="text" placeholder="Nama gedung / lokasi" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Alamat</label>
      <textarea :value="content.address || ''" @input="update('address', $event.target.value)" rows="2" placeholder="Alamat lengkap" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition resize-none"></textarea>
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Link Google Maps</label>
      <input :value="content.mapUrl || ''" @input="update('mapUrl', $event.target.value)" type="url" placeholder="https://maps.google.com/..." class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
  </div>
</template>
