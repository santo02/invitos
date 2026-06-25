<script setup>
const props = defineProps({ content: { type: Object, required: true } })
const emit = defineEmits(['update'])

function update(field, value) {
  emit('update', { ...props.content, [field]: value })
}
function updatePerson(person, field, value) {
  const data = { ...props.content }
  data[person] = { ...data[person], [field]: value }
  emit('update', data)
}
</script>

<template>
  <div class="space-y-6">
    <div class="bg-pink-50/50 rounded-xl p-4">
      <h4 class="text-sm font-semibold text-pink-700 mb-3 flex items-center gap-2">
        <span class="material-symbols-outlined text-[18px]">female</span> Mempelai Wanita
      </h4>
      <div class="space-y-3">
        <div>
          <label class="block text-xs font-medium text-gray-600 mb-1">Nama Lengkap</label>
          <input :value="content.bride?.name || ''" @input="updatePerson('bride', 'name', $event.target.value)" type="text" placeholder="Nama mempelai wanita" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm" />
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="block text-xs font-medium text-gray-600 mb-1">Nama Panggilan</label>
            <input :value="content.bride?.nickname || ''" @input="updatePerson('bride', 'nickname', $event.target.value)" type="text" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm" />
          </div>
          <div>
            <label class="block text-xs font-medium text-gray-600 mb-1">Putri dari</label>
            <input :value="content.bride?.fatherName || ''" @input="updatePerson('bride', 'fatherName', $event.target.value)" type="text" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm" />
          </div>
        </div>
        <div>
          <label class="block text-xs font-medium text-gray-600 mb-1">Bio / Deskripsi</label>
          <textarea :value="content.bride?.bio || ''" @input="updatePerson('bride', 'bio', $event.target.value)" rows="2" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm resize-none"></textarea>
        </div>
      </div>
    </div>

    <div class="bg-blue-50/50 rounded-xl p-4">
      <h4 class="text-sm font-semibold text-blue-700 mb-3 flex items-center gap-2">
        <span class="material-symbols-outlined text-[18px]">male</span> Mempelai Pria
      </h4>
      <div class="space-y-3">
        <div>
          <label class="block text-xs font-medium text-gray-600 mb-1">Nama Lengkap</label>
          <input :value="content.groom?.name || ''" @input="updatePerson('groom', 'name', $event.target.value)" type="text" placeholder="Nama mempelai pria" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm" />
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="block text-xs font-medium text-gray-600 mb-1">Nama Panggilan</label>
            <input :value="content.groom?.nickname || ''" @input="updatePerson('groom', 'nickname', $event.target.value)" type="text" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm" />
          </div>
          <div>
            <label class="block text-xs font-medium text-gray-600 mb-1">Putra dari</label>
            <input :value="content.groom?.fatherName || ''" @input="updatePerson('groom', 'fatherName', $event.target.value)" type="text" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm" />
          </div>
        </div>
        <div>
          <label class="block text-xs font-medium text-gray-600 mb-1">Bio / Deskripsi</label>
          <textarea :value="content.groom?.bio || ''" @input="updatePerson('groom', 'bio', $event.target.value)" rows="2" class="w-full px-3 py-2 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition text-sm resize-none"></textarea>
        </div>
      </div>
    </div>
  </div>
</template>
