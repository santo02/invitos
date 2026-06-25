<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])

function update(field, value) {
  emit('update', { ...props.content, [field]: value })
}
</script>

<template>
  <div class="space-y-4">
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Judul Undangan</label>
      <input
        :value="content.title || ''"
        @input="update('title', $event.target.value)"
        type="text"
        placeholder="Wedding of..."
        class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition"
      />
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Subjudul</label>
      <input
        :value="content.subtitle || ''"
        @input="update('subtitle', $event.target.value)"
        type="text"
        placeholder="The Wedding of..."
        class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition"
      />
    </div>
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Deskripsi Background</label>
      <textarea
        :value="content.backgroundDescription || ''"
        @input="update('backgroundDescription', $event.target.value)"
        rows="3"
        placeholder="Deskripsi singkat untuk halaman cover..."
        class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition resize-none"
      ></textarea>
    </div>
  </div>
</template>
