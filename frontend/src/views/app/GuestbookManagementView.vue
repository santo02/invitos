<template>
  <div class="max-w-4xl mx-auto">
    <!-- Header -->
    <div class="flex items-center justify-between mb-6">
      <div>
        <router-link :to="`/app/invitations/${invitationId}/edit`" class="text-sm text-gray-500 hover:text-gray-700 flex items-center gap-1 mb-2">
          <span class="material-symbols-outlined text-base">arrow_back</span>
          Kembali ke Editor
        </router-link>
        <h1 class="text-2xl font-bold text-gray-800">Buku Tamu</h1>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="text-center py-12">
      <div class="animate-spin w-8 h-8 border-2 border-gray-300 border-t-gray-800 rounded-full mx-auto"></div>
      <p class="text-gray-500 mt-3">Memuat data buku tamu...</p>
    </div>

    <!-- Empty State -->
    <div v-else-if="!entries.length" class="text-center py-12 bg-white rounded-xl border border-gray-100">
      <span class="material-symbols-outlined text-5xl text-gray-300">book</span>
      <p class="text-gray-500 mt-3">Belum ada pesan buku tamu</p>
    </div>

    <!-- Entries List -->
    <div v-else class="space-y-3">
      <div v-for="entry in entries" :key="entry.id"
        class="bg-white rounded-xl border border-gray-100 p-5 shadow-sm">
        <div class="flex items-start justify-between gap-4">
          <div class="flex-1 min-w-0">
            <div class="flex items-center gap-2 mb-1">
              <span class="font-medium text-gray-800">{{ entry.guestName }}</span>
              <span :class="['inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium',
                entry.status === 'Approved' ? 'bg-emerald-100 text-emerald-700' :
                entry.status === 'Rejected' ? 'bg-red-100 text-red-700' :
                entry.status === 'Hidden' ? 'bg-gray-100 text-gray-500' :
                'bg-amber-100 text-amber-700']">
                {{ entry.status === 'Approved' ? 'Disetujui' : entry.status }}
              </span>
            </div>
            <p class="text-sm text-gray-500">{{ entry.message }}</p>
            <p class="text-xs text-gray-400 mt-2">{{ formatDate(entry.createdAt) }}</p>
          </div>
          <button @click="confirmDelete(entry)" class="flex-shrink-0 p-2 text-gray-400 hover:text-red-500 hover:bg-red-50 rounded-lg transition">
            <span class="material-symbols-outlined text-lg">delete</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Delete Confirmation Modal -->
    <div v-if="deleteTarget" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40" @click.self="deleteTarget = null">
      <div class="bg-white rounded-2xl p-6 mx-4 max-w-sm shadow-xl">
        <h3 class="text-lg font-semibold text-gray-800 mb-2">Hapus Pesan</h3>
        <p class="text-sm text-gray-500 mb-4">
          Yakin ingin menghapus pesan dari <strong>{{ deleteTarget.guestName }}</strong>?
        </p>
        <div class="flex gap-3 justify-end">
          <button @click="deleteTarget = null" class="px-4 py-2 text-sm text-gray-600 hover:bg-gray-100 rounded-lg transition">Batal</button>
          <button @click="doDelete" :disabled="deleting" class="px-4 py-2 text-sm bg-red-500 text-white rounded-lg hover:bg-red-600 transition disabled:opacity-50">
            <span v-if="deleting">Menghapus...</span>
            <span v-else>Hapus</span>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { guestbookApi } from '@/services/invitationApi'

const route = useRoute()
const invitationId = computed(() => route.params.id)

const entries = ref([])
const loading = ref(true)
const deleteTarget = ref(null)
const deleting = ref(false)

async function loadEntries() {
  loading.value = true
  try {
    const res = await guestbookApi.list(invitationId.value)
    entries.value = res.data || []
  } catch (err) {
    console.error('Failed to load guestbook entries:', err)
  } finally {
    loading.value = false
  }
}

function formatDate(dateStr) {
  if (!dateStr) return '-'
  const d = new Date(dateStr)
  return d.toLocaleDateString('id-ID', { day: 'numeric', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' })
}

function confirmDelete(entry) {
  deleteTarget.value = entry
}

async function doDelete() {
  if (!deleteTarget.value) return
  deleting.value = true
  try {
    await guestbookApi.delete(invitationId.value, deleteTarget.value.id)
    entries.value = entries.value.filter(e => e.id !== deleteTarget.value.id)
    deleteTarget.value = null
  } catch (err) {
    console.error('Failed to delete entry:', err)
  } finally {
    deleting.value = false
  }
}

onMounted(() => {
  loadEntries()
})
</script>
