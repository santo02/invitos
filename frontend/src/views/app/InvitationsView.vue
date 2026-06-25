<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { invitationsApi } from '@/services/invitationApi'

const router = useRouter()
const loading = ref(true)
const invitations = ref([])
const activeFilter = ref('')
const deleting = ref(null)

const filters = [
  { value: '', label: 'Semua' },
  { value: 'Draft', label: 'Draft' },
  { value: 'Published', label: 'Dipublikasi' },
  { value: 'Unpublished', label: 'Tidak Aktif' },
]

async function loadInvitations() {
  loading.value = true
  try {
    const params = {}
    if (activeFilter.value) params.status = activeFilter.value
    const res = await invitationsApi.list(params)
    invitations.value = res.data || []
  } catch (err) {
    console.error('Failed to load invitations:', err)
  } finally {
    loading.value = false
  }
}

onMounted(loadInvitations)

watch(activeFilter, () => loadInvitations())

function getStatusBadge(status) {
  const map = {
    Draft: 'bg-gray-100 text-gray-600',
    Published: 'bg-emerald-100 text-emerald-700',
    Unpublished: 'bg-amber-100 text-amber-700',
  }
  return map[status] || 'bg-gray-100 text-gray-600'
}

function formatDate(date) {
  if (!date) return '-'
  return new Date(date).toLocaleDateString('id-ID', { day: 'numeric', month: 'short', year: 'numeric' })
}

async function handleDelete(id) {
  if (!confirm('Yakin ingin menghapus undangan ini?')) return
  deleting.value = id
  try {
    await invitationsApi.delete(id)
    invitations.value = invitations.value.filter(i => i.id !== id)
  } catch (err) {
    console.error('Failed to delete:', err)
    alert('Gagal menghapus undangan')
  } finally {
    deleting.value = null
  }
}

async function handlePublish(id) {
  try {
    await invitationsApi.publish(id)
    const inv = invitations.value.find(i => i.id === id)
    if (inv) inv.status = 'Published'
  } catch (err) {
    console.error('Failed to publish:', err)
  }
}

async function handleUnpublish(id) {
  try {
    await invitationsApi.unpublish(id)
    const inv = invitations.value.find(i => i.id === id)
    if (inv) inv.status = 'Unpublished'
  } catch (err) {
    console.error('Failed to unpublish:', err)
  }
}

function copyPublicUrl(inv) {
  const url = `${window.location.origin}/${inv.slug}`
  navigator.clipboard.writeText(url)
  alert('Link berhasil disalin!')
}
</script>

<template>
  <div>
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-6">
      <div>
        <h1 class="text-2xl font-display font-bold text-gray-900">Undangan Saya</h1>
        <p class="text-gray-500 mt-1">Kelola semua undangan digital Anda</p>
      </div>
      <router-link
        to="/app/invitations/new"
        class="inline-flex items-center gap-2 bg-primary text-white px-5 py-2.5 rounded-lg font-medium hover:bg-primary-dark transition"
      >
        <span class="material-symbols-outlined text-[18px]">add</span>
        Buat Undangan
      </router-link>
    </div>

    <!-- Filters -->
    <div class="flex gap-2 mb-6 overflow-x-auto pb-2">
      <button
        v-for="filter in filters"
        :key="filter.value"
        @click="activeFilter = filter.value"
        class="px-4 py-2 rounded-lg text-sm font-medium whitespace-nowrap transition"
        :class="activeFilter === filter.value
          ? 'bg-primary text-white'
          : 'bg-white text-gray-600 hover:bg-gray-100 border border-gray-200'"
      >
        {{ filter.label }}
      </button>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      <div v-for="i in 6" :key="i" class="bg-white rounded-xl p-5 animate-pulse">
        <div class="h-32 bg-gray-200 rounded mb-4"></div>
        <div class="h-4 bg-gray-200 rounded w-3/4 mb-2"></div>
        <div class="h-3 bg-gray-200 rounded w-1/2"></div>
      </div>
    </div>

    <!-- Empty state -->
    <div v-else-if="!invitations.length" class="bg-white rounded-xl border border-gray-100 p-12 text-center">
      <span class="material-symbols-outlined text-5xl text-gray-300 mb-4">mail_outline</span>
      <p class="text-gray-500 mb-4">
        {{ activeFilter ? 'Tidak ada undangan dengan status ini' : 'Belum ada undangan' }}
      </p>
      <router-link
        to="/app/invitations/new"
        class="inline-flex items-center gap-2 bg-primary text-white px-5 py-2.5 rounded-lg font-medium hover:bg-primary-dark transition"
      >
        <span class="material-symbols-outlined text-[18px]">add</span>
        Buat Undangan
      </router-link>
    </div>

    <!-- Invitation cards -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      <div
        v-for="inv in invitations"
        :key="inv.id"
        class="bg-white rounded-xl border border-gray-100 overflow-hidden hover:shadow-lg transition group"
      >
        <!-- Preview image -->
        <div
          class="h-40 bg-gradient-to-br from-primary/10 to-primary/5 flex items-center justify-center cursor-pointer relative"
          @click="router.push(`/app/invitations/${inv.id}/edit`)"
        >
          <img
            v-if="inv.previewImage"
            :src="inv.previewImage"
            :alt="inv.title"
            class="w-full h-full object-cover"
          />
          <span v-else class="material-symbols-outlined text-4xl text-primary/30">image</span>

          <!-- Status badge overlay -->
          <span
            class="absolute top-3 right-3 text-xs px-2.5 py-1 rounded-full font-medium"
            :class="getStatusBadge(inv.status)"
          >
            {{ inv.status }}
          </span>
        </div>

        <!-- Content -->
        <div class="p-4">
          <h3
            class="font-semibold text-gray-900 truncate cursor-pointer hover:text-primary transition"
            @click="router.push(`/app/invitations/${inv.id}/edit`)"
          >
            {{ inv.title }}
          </h3>
          <div class="flex items-center gap-2 mt-1">
            <span class="text-xs text-gray-500">{{ inv.eventTypeName }}</span>
            <span class="text-gray-300">&middot;</span>
            <span class="text-xs text-gray-500">{{ inv.templateName }}</span>
          </div>
          <p class="text-xs text-gray-400 mt-2">{{ formatDate(inv.createdAt) }}</p>

          <!-- Actions -->
          <div class="flex items-center gap-2 mt-4 pt-4 border-t border-gray-100">
            <button
              @click="router.push(`/app/invitations/${inv.id}/edit`)"
              class="flex-1 flex items-center justify-center gap-1.5 px-3 py-2 rounded-lg text-sm text-primary bg-primary/5 hover:bg-primary/10 transition"
            >
              <span class="material-symbols-outlined text-[16px]">edit</span>
              Edit
            </button>
            <button
              v-if="inv.status === 'Draft'"
              @click="handlePublish(inv.id)"
              class="flex-1 flex items-center justify-center gap-1.5 px-3 py-2 rounded-lg text-sm text-emerald-600 bg-emerald-50 hover:bg-emerald-100 transition"
            >
              <span class="material-symbols-outlined text-[16px]">publish</span>
              Publish
            </button>
            <button
              v-if="inv.status === 'Published'"
              @click="copyPublicUrl(inv)"
              class="flex-1 flex items-center justify-center gap-1.5 px-3 py-2 rounded-lg text-sm text-blue-600 bg-blue-50 hover:bg-blue-100 transition"
            >
              <span class="material-symbols-outlined text-[16px]">link</span>
              Salin Link
            </button>
            <button
              v-if="inv.status === 'Published'"
              @click="handleUnpublish(inv.id)"
              class="p-2 rounded-lg text-gray-400 hover:text-amber-600 hover:bg-amber-50 transition"
              title="Unpublish"
            >
              <span class="material-symbols-outlined text-[18px]">visibility_off</span>
            </button>
            <button
              @click="handleDelete(inv.id)"
              :disabled="deleting === inv.id"
              class="p-2 rounded-lg text-gray-400 hover:text-danger hover:bg-danger/10 transition disabled:opacity-50"
              title="Hapus"
            >
              <span class="material-symbols-outlined text-[18px]">delete</span>
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
