<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { templatesApi } from '@/services/invitationApi'

const router = useRouter()
const loading = ref(true)
const eventTypes = ref([])

onMounted(async () => {
  try {
    // Get templates to extract unique event types
    const res = await templatesApi.list()
    const typeMap = new Map()
    for (const t of res.data) {
      if (!typeMap.has(t.eventTypeId)) {
        typeMap.set(t.eventTypeId, {
          id: t.eventTypeId,
          name: t.eventTypeName,
          slug: t.eventTypeSlug,
          templateCount: 0,
        })
      }
      typeMap.get(t.eventTypeId).templateCount++
    }
    eventTypes.value = Array.from(typeMap.values())
  } catch (err) {
    console.error('Failed to load event types:', err)
  } finally {
    loading.value = false
  }
})

function selectEventType(type) {
  router.push({ name: 'invitations-templates', query: { eventType: type.slug } })
}

const iconMap = {
  wedding: 'favorite',
  birthday: 'cake',
  anniversary: 'celebration',
  graduation: 'school',
  baby_shower: 'child_care',
  default: 'event',
}

function getIcon(slug) {
  return iconMap[slug] || iconMap.default
}
</script>

<template>
  <div>
    <!-- Breadcrumb -->
    <div class="flex items-center gap-2 text-sm text-gray-500 mb-6">
      <router-link to="/app" class="hover:text-primary transition">Dashboard</router-link>
      <span class="material-symbols-outlined text-[16px]">chevron_right</span>
      <span class="text-gray-900 font-medium">Buat Undangan</span>
    </div>

    <!-- Header -->
    <div class="mb-8">
      <h1 class="text-2xl font-display font-bold text-gray-900">Buat Undangan Baru</h1>
      <p class="text-gray-500 mt-1">Pilih jenis acara untuk memulai</p>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
      <div v-for="i in 3" :key="i" class="bg-white rounded-2xl p-8 animate-pulse">
        <div class="w-16 h-16 bg-gray-200 rounded-2xl mb-4"></div>
        <div class="h-5 bg-gray-200 rounded w-1/2 mb-2"></div>
        <div class="h-4 bg-gray-200 rounded w-3/4"></div>
      </div>
    </div>

    <!-- Event type cards -->
    <div v-else class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
      <div
        v-for="type in eventTypes"
        :key="type.id"
        @click="selectEventType(type)"
        class="bg-white rounded-2xl p-8 border border-gray-100 cursor-pointer hover:shadow-xl hover:border-primary/20 transition-all group"
      >
        <div class="w-16 h-16 rounded-2xl bg-primary/10 flex items-center justify-center mb-4 group-hover:bg-primary/20 transition">
          <span class="material-symbols-outlined text-3xl text-primary">
            {{ getIcon(type.slug) }}
          </span>
        </div>
        <h3 class="text-lg font-semibold text-gray-900 mb-1 group-hover:text-primary transition">
          {{ type.name }}
        </h3>
        <p class="text-sm text-gray-500">
          {{ type.templateCount }} template tersedia
        </p>
        <div class="flex items-center gap-1 mt-4 text-primary text-sm font-medium opacity-0 group-hover:opacity-100 transition">
          <span>Pilih</span>
          <span class="material-symbols-outlined text-[16px]">arrow_forward</span>
        </div>
      </div>
    </div>

    <!-- Empty state -->
    <div v-if="!loading && !eventTypes.length" class="bg-white rounded-xl border border-gray-100 p-12 text-center">
      <span class="material-symbols-outlined text-5xl text-gray-300 mb-4">event_busy</span>
      <p class="text-gray-500">Belum ada jenis acara yang tersedia</p>
    </div>
  </div>
</template>
