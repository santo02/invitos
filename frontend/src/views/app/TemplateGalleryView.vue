<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { templatesApi, invitationsApi } from '@/services/invitationApi'

const router = useRouter()
const route = useRoute()
const loading = ref(true)
const creating = ref(false)
const templates = ref([])
const selectedTemplate = ref(null)
const showCreateModal = ref(false)
const newTitle = ref('')

const eventTypeSlug = computed(() => route.query.eventType || '')
const eventTypeName = computed(() => {
  const first = templates.value[0]
  return first?.eventTypeName || eventTypeSlug.value
})

onMounted(async () => {
  try {
    const res = await templatesApi.list(eventTypeSlug.value || null)
    templates.value = res.data || []
  } catch (err) {
    console.error('Failed to load templates:', err)
  } finally {
    loading.value = false
  }
})

function openCreateModal(template) {
  selectedTemplate.value = template
  newTitle.value = ''
  showCreateModal.value = true
}

async function handleCreate() {
  if (!newTitle.value.trim() || !selectedTemplate.value) return
  creating.value = true
  try {
    const res = await invitationsApi.create({
      templateId: selectedTemplate.value.id,
      title: newTitle.value.trim(),
    })
    showCreateModal.value = false
    router.push(`/app/invitations/${res.data.id}/edit`)
  } catch (err) {
    console.error('Failed to create invitation:', err)
    alert(err.response?.data?.message || 'Gagal membuat undangan')
  } finally {
    creating.value = false
  }
}
</script>

<template>
  <div>
    <!-- Breadcrumb -->
    <div class="flex items-center gap-2 text-sm text-gray-500 mb-6">
      <router-link to="/app" class="hover:text-primary transition">Dashboard</router-link>
      <span class="material-symbols-outlined text-[16px]">chevron_right</span>
      <router-link to="/app/invitations/new" class="hover:text-primary transition">Buat Undangan</router-link>
      <span class="material-symbols-outlined text-[16px]">chevron_right</span>
      <span class="text-gray-900 font-medium">Pilih Template</span>
    </div>

    <!-- Header -->
    <div class="mb-8">
      <h1 class="text-2xl font-display font-bold text-gray-900">Pilih Template</h1>
      <p class="text-gray-500 mt-1">
        Template {{ eventTypeName }} &middot; {{ templates.length }} template tersedia
      </p>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
      <div v-for="i in 6" :key="i" class="bg-white rounded-2xl overflow-hidden animate-pulse">
        <div class="h-56 bg-gray-200"></div>
        <div class="p-5">
          <div class="h-5 bg-gray-200 rounded w-3/4 mb-2"></div>
          <div class="h-4 bg-gray-200 rounded w-1/2"></div>
        </div>
      </div>
    </div>

    <!-- Template gallery -->
    <div v-else class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
      <div
        v-for="template in templates"
        :key="template.id"
        class="bg-white rounded-2xl border border-gray-100 overflow-hidden hover:shadow-xl transition-all group cursor-pointer"
        @click="openCreateModal(template)"
      >
        <!-- Preview -->
        <div class="h-56 bg-gradient-to-br from-primary/5 to-primary/10 flex items-center justify-center relative overflow-hidden">
          <img
            v-if="template.previewImage"
            :src="template.previewImage"
            :alt="template.name"
            class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-300"
          />
          <span v-else class="material-symbols-outlined text-5xl text-primary/20">auto_awesome_mosaic</span>

          <!-- Pricing badge -->
          <span
            class="absolute top-3 right-3 text-xs px-2.5 py-1 rounded-full font-medium"
            :class="template.pricingType === 'premium' ? 'bg-amber-100 text-amber-700' : 'bg-emerald-100 text-emerald-700'"
          >
            {{ template.pricingType === 'premium' ? 'PREMIUM' : 'GRATIS' }}
          </span>

          <!-- Hover overlay -->
          <div class="absolute inset-0 bg-primary/80 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center">
            <span class="text-white font-medium flex items-center gap-2">
              <span class="material-symbols-outlined">touch_app</span>
              Gunakan Template
            </span>
          </div>
        </div>

        <!-- Info -->
        <div class="p-5">
          <h3 class="font-semibold text-gray-900 mb-1">{{ template.name }}</h3>
          <p class="text-sm text-gray-500 line-clamp-2">{{ template.description || 'Template undangan yang elegan' }}</p>
          <div class="flex items-center gap-3 mt-3 text-xs text-gray-400">
            <span class="flex items-center gap-1">
              <span class="material-symbols-outlined text-[14px]">palette</span>
              {{ template.themeName }}
            </span>
            <span class="flex items-center gap-1">
              <span class="material-symbols-outlined text-[14px]">view_agenda</span>
              {{ template.sectionCount }} section
            </span>
          </div>
        </div>
      </div>
    </div>

    <!-- Empty state -->
    <div v-if="!loading && !templates.length" class="bg-white rounded-xl border border-gray-100 p-12 text-center">
      <span class="material-symbols-outlined text-5xl text-gray-300 mb-4">auto_awesome_mosaic</span>
      <p class="text-gray-500">Belum ada template untuk jenis acara ini</p>
      <router-link
        to="/app/invitations/new"
        class="inline-flex items-center gap-2 mt-4 text-primary hover:underline"
      >
        <span class="material-symbols-outlined text-[18px]">arrow_back</span>
        Kembali
      </router-link>
    </div>

    <!-- Create modal -->
    <Teleport to="body">
      <div
        v-if="showCreateModal"
        class="fixed inset-0 z-50 flex items-center justify-center p-4"
      >
        <div class="absolute inset-0 bg-black/40 backdrop-blur-sm" @click="showCreateModal = false"></div>
        <div class="relative bg-white rounded-2xl shadow-2xl w-full max-w-md p-6">
          <h3 class="text-lg font-display font-bold text-gray-900 mb-1">Buat Undangan</h3>
          <p class="text-sm text-gray-500 mb-6">
            Template: <span class="font-medium text-gray-700">{{ selectedTemplate?.name }}</span>
          </p>

          <form @submit.prevent="handleCreate">
            <div class="mb-6">
              <label class="block text-sm font-medium text-gray-700 mb-2">
                Judul Undangan <span class="text-danger">*</span>
              </label>
              <input
                v-model="newTitle"
                type="text"
                placeholder="Contoh: Undangan Pernikahan Budi & Ani"
                class="w-full px-4 py-2.5 rounded-lg border border-gray-200 focus:border-primary focus:ring-2 focus:ring-primary/20 outline-none transition"
                required
                maxlength="200"
                autofocus
              />
              <p class="text-xs text-gray-400 mt-1">Judul ini akan ditampilkan di halaman undangan Anda</p>
            </div>

            <div class="flex gap-3">
              <button
                type="button"
                @click="showCreateModal = false"
                class="flex-1 px-4 py-2.5 rounded-lg border border-gray-200 text-gray-600 hover:bg-gray-50 transition"
              >
                Batal
              </button>
              <button
                type="submit"
                :disabled="creating || !newTitle.trim()"
                class="flex-1 px-4 py-2.5 rounded-lg bg-primary text-white font-medium hover:bg-primary-dark transition disabled:opacity-50 disabled:cursor-not-allowed"
              >
                <span v-if="creating" class="flex items-center justify-center gap-2">
                  <span class="w-4 h-4 border-2 border-white/30 border-t-white rounded-full animate-spin"></span>
                  Membuat...
                </span>
                <span v-else>Buat Undangan</span>
              </button>
            </div>
          </form>
        </div>
      </div>
    </Teleport>
  </div>
</template>
