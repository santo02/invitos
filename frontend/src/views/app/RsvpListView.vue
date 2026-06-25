<template>
  <div class="max-w-4xl mx-auto">
    <!-- Header -->
    <div class="flex items-center justify-between mb-6">
      <div>
        <router-link :to="`/app/invitations/${invitationId}/edit`" class="text-sm text-gray-500 hover:text-gray-700 flex items-center gap-1 mb-2">
          <span class="material-symbols-outlined text-base">arrow_back</span>
          Kembali ke Editor
        </router-link>
        <h1 class="text-2xl font-bold text-gray-800">RSVP Responses</h1>
      </div>
      <button @click="exportCsv" :disabled="loading || !rsvps.length"
        class="flex items-center gap-2 px-4 py-2 bg-emerald-600 text-white rounded-lg hover:bg-emerald-700 transition disabled:opacity-50">
        <span class="material-symbols-outlined text-lg">download</span>
        Export CSV
      </button>
    </div>

    <!-- Summary Cards -->
    <div class="grid grid-cols-2 sm:grid-cols-4 gap-4 mb-6">
      <div class="bg-white rounded-xl p-4 shadow-sm border border-gray-100">
        <p class="text-2xl font-bold text-gray-800">{{ summary.total || 0 }}</p>
        <p class="text-sm text-gray-500">Total</p>
      </div>
      <div class="bg-white rounded-xl p-4 shadow-sm border border-emerald-100">
        <p class="text-2xl font-bold text-emerald-600">{{ summary.attending || 0 }}</p>
        <p class="text-sm text-emerald-500">Hadir</p>
      </div>
      <div class="bg-white rounded-xl p-4 shadow-sm border border-amber-100">
        <p class="text-2xl font-bold text-amber-600">{{ summary.maybe || 0 }}</p>
        <p class="text-sm text-amber-500">Ragu</p>
      </div>
      <div class="bg-white rounded-xl p-4 shadow-sm border border-red-100">
        <p class="text-2xl font-bold text-red-600">{{ summary.notAttending || 0 }}</p>
        <p class="text-sm text-red-500">Tidak Hadir</p>
      </div>
      <div class="bg-white rounded-xl p-4 shadow-sm border border-indigo-100 col-span-2">
        <p class="text-2xl font-bold text-indigo-600">{{ summary.totalGuests || 0 }}</p>
        <p class="text-sm text-indigo-500">Total Tamu Hadir</p>
      </div>
    </div>

    <!-- Filter Tabs -->
    <div class="flex gap-2 mb-4 flex-wrap">
      <button @click="filter = ''" :class="['px-4 py-1.5 rounded-full text-sm font-medium transition', !filter ? 'bg-gray-800 text-white' : 'bg-gray-100 text-gray-600 hover:bg-gray-200']">
        Semua
      </button>
      <button @click="filter = 'Attending'" :class="['px-4 py-1.5 rounded-full text-sm font-medium transition', filter === 'Attending' ? 'bg-emerald-600 text-white' : 'bg-gray-100 text-gray-600 hover:bg-gray-200']">
        Hadir
      </button>
      <button @click="filter = 'Maybe'" :class="['px-4 py-1.5 rounded-full text-sm font-medium transition', filter === 'Maybe' ? 'bg-amber-500 text-white' : 'bg-gray-100 text-gray-600 hover:bg-gray-200']">
        Ragu
      </button>
      <button @click="filter = 'NotAttending'" :class="['px-4 py-1.5 rounded-full text-sm font-medium transition', filter === 'NotAttending' ? 'bg-red-500 text-white' : 'bg-gray-100 text-gray-600 hover:bg-gray-200']">
        Tidak Hadir
      </button>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="text-center py-12">
      <div class="animate-spin w-8 h-8 border-2 border-gray-300 border-t-gray-800 rounded-full mx-auto"></div>
      <p class="text-gray-500 mt-3">Memuat data RSVP...</p>
    </div>

    <!-- Empty State -->
    <div v-else-if="!rsvps.length" class="text-center py-12 bg-white rounded-xl border border-gray-100">
      <span class="material-symbols-outlined text-5xl text-gray-300">event_upcoming</span>
      <p class="text-gray-500 mt-3">
        {{ filter ? 'Tidak ada RSVP dengan filter ini' : 'Belum ada RSVP' }}
      </p>
    </div>

    <!-- RSVP Table -->
    <div v-else class="bg-white rounded-xl border border-gray-100 overflow-hidden shadow-sm">
      <div class="overflow-x-auto">
        <table class="w-full">
          <thead>
            <tr class="bg-gray-50 text-left text-sm text-gray-500">
              <th class="px-4 py-3 font-medium">Nama</th>
              <th class="px-4 py-3 font-medium">Telepon</th>
              <th class="px-4 py-3 font-medium">Kehadiran</th>
              <th class="px-4 py-3 font-medium">Tamu</th>
              <th class="px-4 py-3 font-medium">Pesan</th>
              <th class="px-4 py-3 font-medium">Tanggal</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-gray-100">
            <tr v-for="rsvp in rsvps" :key="rsvp.id" class="hover:bg-gray-50 transition">
              <td class="px-4 py-3 text-sm font-medium text-gray-800">{{ rsvp.name }}</td>
              <td class="px-4 py-3 text-sm text-gray-500">{{ rsvp.phone || '-' }}</td>
              <td class="px-4 py-3">
                <span :class="['inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium',
                  rsvp.attendance === 'Attending' ? 'bg-emerald-100 text-emerald-700' :
                  rsvp.attendance === 'Maybe' ? 'bg-amber-100 text-amber-700' :
                  'bg-red-100 text-red-700']">
                  <span class="w-1.5 h-1.5 rounded-full"
                    :class="rsvp.attendance === 'Attending' ? 'bg-emerald-500' :
                           rsvp.attendance === 'Maybe' ? 'bg-amber-500' :
                           'bg-red-500'"></span>
                  {{ rsvp.attendance === 'Attending' ? 'Hadir' : rsvp.attendance === 'Maybe' ? 'Ragu' : 'Tidak Hadir' }}
                </span>
              </td>
              <td class="px-4 py-3 text-sm text-gray-600">{{ rsvp.guestCount || 1 }}</td>
              <td class="px-4 py-3 text-sm text-gray-500 max-w-[200px] truncate">{{ rsvp.message || '-' }}</td>
              <td class="px-4 py-3 text-sm text-gray-400">{{ formatDate(rsvp.createdAt) }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { rsvpApi } from '@/services/invitationApi'

const route = useRoute()
const invitationId = computed(() => route.params.id)

const rsvps = ref([])
const summary = ref({})
const loading = ref(true)
const filter = ref('')

async function loadData() {
  loading.value = true
  try {
    const [rsvpRes, summaryRes] = await Promise.all([
      rsvpApi.list(invitationId.value, filter.value || undefined),
      rsvpApi.summary(invitationId.value)
    ])
    rsvps.value = rsvpRes.data || []
    summary.value = summaryRes.data || {}
  } catch (err) {
    console.error('Failed to load RSVP data:', err)
  } finally {
    loading.value = false
  }
}

function formatDate(dateStr) {
  if (!dateStr) return '-'
  const d = new Date(dateStr)
  return d.toLocaleDateString('id-ID', { day: 'numeric', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' })
}

async function exportCsv() {
  try {
    const blob = await rsvpApi.exportCsv(invitationId.value)
    const url = window.URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `rsvp-${invitationId.value}.csv`
    document.body.appendChild(a)
    a.click()
    document.body.removeChild(a)
    window.URL.revokeObjectURL(url)
  } catch (err) {
    console.error('Failed to export CSV:', err)
  }
}

watch(filter, () => {
  loadData()
})

onMounted(() => {
  loadData()
})
</script>
