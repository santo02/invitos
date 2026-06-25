<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])
function update(field, value) { emit('update', { ...props.content, [field]: value }) }
</script>
<template>
  <div class="space-y-4">
    <p class="text-sm text-gray-500">Countdown akan otomatis menghitung mundur ke tanggal acara.</p>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Tanggal & Waktu Acara</label>
      <input :value="content.targetDate || ''" @input="update('targetDate', $event.target.value)" type="datetime-local" class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Label (opsional)</label>
      <input :value="content.label || ''" @input="update('label', $event.target.value)" type="text" placeholder="Menuju hari istimewa..." class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition" />
    </div>
  </div>
</template>
