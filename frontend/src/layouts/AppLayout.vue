<script setup>
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { ref } from 'vue'

const router = useRouter()
const route = useRoute()
const auth = useAuthStore()

const mobileMenuOpen = ref(false)

const navItems = [
  { path: '/app', label: 'Dashboard', icon: 'dashboard', exact: true },
  { path: '/app/invitations', label: 'Undangan Saya', icon: 'mail', exact: false },
  { path: '/app/settings', label: 'Pengaturan', icon: 'settings', exact: false },
]

function isActive(item) {
  if (item.exact) return route.path === item.path
  return route.path.startsWith(item.path)
}

function handleLogout() {
  auth.logout()
  router.push('/login')
}

function closeMobile() {
  mobileMenuOpen.value = false
}
</script>

<template>
  <div class="min-h-screen bg-gray-50 flex">
    <!-- Sidebar (desktop) -->
    <aside class="w-[280px] bg-white border-r border-gray-200 hidden md:flex flex-col fixed h-screen">
      <!-- Logo -->
      <div class="p-6 border-b border-gray-100">
        <h1 class="text-3xl font-bold text-primary" style="font-family: var(--font-logo);">Invitos</h1>
        <p class="text-xs text-gray-500 mt-1">Create Beautiful Invitations</p>
      </div>

      <!-- Navigation -->
      <nav class="flex-1 px-4 py-6 space-y-1">
        <router-link
          v-for="item in navItems"
          :key="item.path"
          :to="item.path"
          class="flex items-center px-4 py-3 rounded-lg text-gray-600 hover:bg-primary/5 hover:text-primary transition-all group"
          :class="{ 'bg-primary/10 text-primary font-medium border-l-4 border-primary -ml-[1px]': isActive(item) }"
        >
          <span class="material-symbols-outlined mr-3 text-[20px] group-hover:scale-110 transition-transform">
            {{ item.icon }}
          </span>
          <span class="text-sm">{{ item.label }}</span>
        </router-link>
      </nav>

      <!-- User section -->
      <div class="p-4 border-t border-gray-100">
        <div class="flex items-center gap-3 p-3 rounded-lg bg-gray-50">
          <div class="w-10 h-10 rounded-full bg-primary/10 flex items-center justify-center">
            <span class="material-symbols-outlined text-primary">person</span>
          </div>
          <div class="flex-1 min-w-0">
            <p class="text-sm font-medium text-gray-900 truncate">{{ auth.user?.fullName || 'User' }}</p>
            <p class="text-xs text-gray-500 truncate">{{ auth.user?.email }}</p>
          </div>
          <button
            @click="handleLogout"
            class="p-2 text-gray-400 hover:text-danger hover:bg-danger/10 rounded-lg transition"
            title="Logout"
          >
            <span class="material-symbols-outlined text-[18px]">logout</span>
          </button>
        </div>
      </div>
    </aside>

    <!-- Main content -->
    <main class="flex-1 md:ml-[280px] min-h-screen">
      <!-- Top bar (mobile) -->
      <div class="md:hidden bg-white border-b border-gray-200 px-4 py-3 flex items-center justify-between sticky top-0 z-40">
        <h1 class="text-2xl font-bold text-primary" style="font-family: var(--font-logo);">Invitos</h1>
        <div class="flex items-center gap-2">
          <button @click="mobileMenuOpen = !mobileMenuOpen" class="p-2 text-gray-500 hover:text-gray-700 rounded-lg hover:bg-gray-100 transition">
            <span class="material-symbols-outlined">{{ mobileMenuOpen ? 'close' : 'menu' }}</span>
          </button>
        </div>
      </div>

      <!-- Mobile dropdown menu -->
      <Transition name="slide-down">
        <div v-if="mobileMenuOpen" class="md:hidden fixed inset-0 z-30 bg-black/30" @click="closeMobile">
          <div class="bg-white border-b border-gray-200 shadow-lg" @click.stop>
            <nav class="px-4 py-3 space-y-1">
              <router-link
                v-for="item in navItems"
                :key="item.path"
                :to="item.path"
                @click="closeMobile"
                class="flex items-center px-4 py-3 rounded-lg text-gray-600 hover:bg-primary/5 hover:text-primary transition"
                :class="{ 'bg-primary/10 text-primary font-medium': isActive(item) }"
              >
                <span class="material-symbols-outlined mr-3 text-[20px]">{{ item.icon }}</span>
                <span class="text-sm">{{ item.label }}</span>
              </router-link>
            </nav>
            <div class="px-4 py-3 border-t border-gray-100">
              <div class="flex items-center gap-3 px-4 py-2">
                <div class="w-8 h-8 rounded-full bg-primary/10 flex items-center justify-center">
                  <span class="material-symbols-outlined text-primary text-[18px]">person</span>
                </div>
                <div class="flex-1 min-w-0">
                  <p class="text-sm font-medium text-gray-900 truncate">{{ auth.user?.fullName || 'User' }}</p>
                  <p class="text-xs text-gray-500 truncate">{{ auth.user?.email }}</p>
                </div>
              </div>
              <button @click="handleLogout" class="w-full mt-2 flex items-center justify-center gap-2 px-4 py-2.5 text-sm text-red-600 bg-red-50 rounded-lg hover:bg-red-100 transition">
                <span class="material-symbols-outlined text-[18px]">logout</span>
                Keluar
              </button>
            </div>
          </div>
        </div>
      </Transition>

      <div class="p-6 md:p-8 max-w-7xl mx-auto">
        <slot />
      </div>
    </main>
  </div>
</template>

<style scoped>
.slide-down-enter-active,
.slide-down-leave-active {
  transition: opacity 0.2s ease;
}
.slide-down-enter-from,
.slide-down-leave-to {
  opacity: 0;
}
</style>
