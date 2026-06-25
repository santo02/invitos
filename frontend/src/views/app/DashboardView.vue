<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { invitationsApi } from '@/services/invitationApi'

const router = useRouter()
const loading = ref(true)
const stats = ref(null)

const statCards = [
  { key: 'totalInvitations', label: 'Total Undangan', icon: 'confirmation_number', color: 'bg-primary/10 text-primary' },
  { key: 'draftCount', label: 'Draft', icon: 'edit_note', color: 'bg-amber-100 text-amber-600' },
  { key: 'publishedCount', label: 'Dipublikasi', icon: 'public', color: 'bg-emerald-100 text-emerald-600' },
  { key: 'totalRsvps', label: 'Total RSVP', icon: 'how_to_reg', color: 'bg-blue-100 text-blue-600' },
]

onMounted(async () => {
  try {
    const res = await invitationsApi.dashboard()
    stats.value = res.data
  } catch (err) {
    console.error('Failed to load dashboard:', err)
  } finally {
    loading.value = false
  }
})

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
</script>

<template>
  <div>
    <!-- Header -->
    <div class="mb-8">
      <h1 class="text-2xl font-display font-bold text-gray-900">Dashboard</h1>
      <p class="text-gray-500 mt-1">Kelola undangan digital Anda</p>
    </div>

    <!-- Loading state -->
    <div v-if="loading" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <div v-for="i in 4" :key="i" class="bg-white rounded-xl p-5 animate-pulse">
        <div class="h-4 bg-gray-200 rounded w-20 mb-3"></div>
        <div class="h-8 bg-gray-200 rounded w-12"></div>
      </div>
    </div>

    <!-- Stats cards -->
    <div v-else class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
      <div
        v-for="card in statCards"
        :key="card.key"
        class="bg-white rounded-xl p-5 border border-gray-100 hover:shadow-md transition"
      >
        <div class="flex items-center justify-between mb-3">
          <span class="text-sm text-gray-500">{{ card.label }}</span>
          <span class="material-symbols-outlined p-2 rounded-lg" :class="card.color">
            {{ card.icon }}
          </span>
        </div>
        <p class="text-3xl font-bold text-gray-900">{{ stats?.[card.key] || 0 }}</p>
      </div>
    </div>

    <!-- Quick actions -->
    <div class="bg-gradient-to-r from-primary to-primary-dark rounded-2xl p-6 mb-8 text-white">
      <div class="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4">
        <div>
          <h2 class="text-xl font-display font-bold mb-1">Buat Undangan Baru</h2>
          <p class="text-white/80 text-sm">Pilih template dan buat undangan impian Anda dalam hitungan menit</p>
        </div>
        <router-link
          to="/app/invitations/new"
          class="inline-flex items-center gap-2 bg-white text-primary px-5 py-2.5 rounded-lg font-medium hover:bg-white/90 transition whitespace-nowrap"
        >
          <span class="material-symbols-outlined text-[18px]">add</span>
          Buat Sekarang
        </router-link>
      </div>
    </div>

    <!-- Recent invitations -->
    <div class="bg-white rounded-xl border border-gray-100">
      <div class="p-5 border-b border-gray-100 flex items-center justify-between">
        <h3 class="font-semibold text-gray-900">Undangan Terbaru</h3>
        <router-link
          v-if="stats?.recentInvitations?.length"
          to="/app/invitations"
          class="text-sm text-primary hover:underline"
        >
          Lihat Semua
        </router-link>
      </div>

      <!-- Empty state -->
      <div v-if="!stats?.recentInvitations?.length" class="p-12 text-center">
        <span class="material-symbols-outlined text-5xl text-gray-300 mb-4">mail_outline</span>
        <p class="text-gray-500 mb-4">Belum ada undangan</p>
        <router-link
          to="/app/invitations/new"
          class="inline-flex items-center gap-2 bg-primary text-white px-5 py-2.5 rounded-lg font-medium hover:bg-primary-dark transition"
        >
          <span class="material-symbols-outlined text-[18px]">add</span>
          Buat Undangan Pertama
        </router-link>
      </div>

      <!-- Recent list -->
      <div v-else class="divide-y divide-gray-50">
        <div
          v-for="inv in stats.recentInvitations"
          :key="inv.id"
          class="p-4 hover:bg-gray-50 transition cursor-pointer"
          @click="router.push(`/app/invitations/${inv.id}/edit`)"
        >
          <div class="flex items-center gap-4">
            <div class="w-12 h-12 rounded-lg bg-primary/10 flex items-center justify-center flex-shrink-0">
              <span class="material-symbols-outlined text-primary">mail</span>
            </div>
            <div class="flex-1 min-w-0">
              <p class="font-medium text-gray-900 truncate">{{ inv.title }}</p>
              <p class="text-sm text-gray-500">{{ inv.eventTypeName }} &middot; {{ inv.templateName }}</p>
            </div>
            <span class="text-xs px-2.5 py-1 rounded-full font-medium" :class="getStatusBadge(inv.status)">
              {{ inv.status }}
            </span>
            <span class="text-xs text-gray-400 hidden sm:block">{{ formatDate(inv.createdAt) }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
