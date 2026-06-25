<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])
function update(field, value) { emit('update', { ...props.content, [field]: value }) }
</script>
<template>
  <div class="space-y-4">
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Nama Acara</label>
      <input :value="content.eventName || ''" @input="update('eventName', $event.target.value)" type="text" placeholder="Akad Nikah / Resepsi" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
    <div class="grid grid-cols-2 gap-3">
      <div>
        <label class="block text-sm font-medium text-gray-700 mb-1">Tanggal</label>
        <input :value="content.date || ''" @input="update('date', $event.target.value)" type="date" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
      </div>
      <div>
        <label class="block text-sm font-medium text-gray-700 mb-1">Waktu</label>
        <input :value="content.time || ''" @input="update('time', $event.target.value)" type="time" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
      </div>
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Deskripsi</label>
      <textarea :value="content.description || ''" @input="update('description', $event.target.value)" rows="3" placeholder="Detail acara..." class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition resize-none"></textarea>
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Dress Code</label>
      <input :value="content.dressCode || ''" @input="update('dressCode', $event.target.value)" type="text" placeholder="Batik, Formal, dll" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
  </div>
</template>
