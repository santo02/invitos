<script setup>
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const route = useRoute()
const auth = useAuthStore()

const navItems = [
  { label: 'Dashboard', icon: 'dashboard', to: '/admin' },
  { label: 'Event Types', icon: 'calendar_today', to: '/admin/event-types' },
  { label: 'Themes', icon: 'palette', to: '/admin/themes' },
  { label: 'Templates', icon: 'auto_awesome_motion', to: '/admin/templates' },
]

function isActive(path) {
  if (path === '/admin') return route.path === '/admin'
  return route.path.startsWith(path)
}

function handleLogout() {
  auth.logout()
  router.push('/login')
}
</script>

<template>
  <div class="admin-layout">
    <!-- Sidebar -->
    <aside class="sidebar">
      <div class="sidebar-brand">
        <h1 class="brand-title">Invitos Admin</h1>
        <p class="brand-subtitle">System Administrator</p>
      </div>
      <nav class="sidebar-nav">
        <router-link
          v-for="item in navItems"
          :key="item.to"
          :to="item.to"
          class="nav-item"
          :class="{ active: isActive(item.to) }"
        >
          <span class="material-symbols-outlined nav-icon">{{ item.icon }}</span>
          <span class="nav-label">{{ item.label }}</span>
        </router-link>
      </nav>
      <div class="sidebar-footer">
        <button class="nav-item" @click="handleLogout">
          <span class="material-symbols-outlined nav-icon">logout</span>
          <span class="nav-label">Logout</span>
        </button>
      </div>
    </aside>

    <!-- Main Content -->
    <main class="main-content">
      <!-- Top Bar -->
      <header class="top-bar">
        <div class="top-bar-left">
          <span class="page-title">Admin Dashboard</span>
        </div>
        <div class="top-bar-right">
          <span class="material-symbols-outlined icon-btn">notifications</span>
          <span class="material-symbols-outlined icon-btn">help_outline</span>
          <div class="user-info">
            <div class="user-avatar">
              <span class="material-symbols-outlined">person</span>
            </div>
            <div class="user-details">
              <span class="user-name">{{ auth.user?.fullName || 'Admin' }}</span>
              <span class="user-role">SUPER ADMIN</span>
            </div>
          </div>
        </div>
      </header>

      <!-- Page Content -->
      <div class="page-content">
        <slot />
      </div>
    </main>
  </div>
</template>

<style scoped>
.admin-layout {
  display: flex;
  min-height: 100vh;
  background: var(--color-surface);
}

/* Sidebar */
.sidebar {
  width: 280px;
  background: white;
  border-right: 1px solid var(--color-border);
  display: flex;
  flex-direction: column;
  padding: 24px 0;
  position: fixed;
  top: 0;
  left: 0;
  height: 100vh;
  z-index: 50;
}

.sidebar-brand {
  padding: 0 24px;
  margin-bottom: 32px;
}

.brand-title {
  font-size: 28px;
  font-weight: 400;
  color: var(--color-primary);
  font-family: var(--font-logo);
}

.brand-subtitle {
  font-size: 14px;
  color: var(--color-text-muted);
}

.sidebar-nav {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 10px 24px;
  color: var(--color-text-secondary);
  text-decoration: none;
  transition: all 0.2s;
  border: none;
  background: none;
  width: 100%;
  cursor: pointer;
  font-size: 14px;
  font-weight: 500;
}

.nav-item:hover {
  background: var(--color-surface-hover);
}

.nav-item.active {
  color: var(--color-primary);
  background: var(--color-primary-light);
  border-left: 4px solid var(--color-primary);
  padding-left: 20px;
}

.nav-icon {
  font-size: 20px;
}

.sidebar-footer {
  padding: 0;
  margin-top: auto;
}

/* Main Content */
.main-content {
  flex: 1;
  margin-left: 280px;
  display: flex;
  flex-direction: column;
}

/* Top Bar */
.top-bar {
  height: 64px;
  background: white;
  border-bottom: 1px solid var(--color-border);
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 24px;
  position: sticky;
  top: 0;
  z-index: 40;
}

.page-title {
  font-size: 20px;
  font-weight: 600;
  color: var(--color-primary);
  font-family: var(--font-display);
}

.top-bar-right {
  display: flex;
  align-items: center;
  gap: 16px;
}

.icon-btn {
  font-size: 24px;
  color: var(--color-text-secondary);
  cursor: pointer;
  transition: color 0.2s;
}

.icon-btn:hover {
  color: var(--color-primary);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 8px;
}

.user-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: var(--color-surface-hover);
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--color-text-secondary);
}

.user-details {
  display: flex;
  flex-direction: column;
}

.user-name {
  font-size: 14px;
  font-weight: 500;
  color: var(--color-text);
}

.user-role {
  font-size: 11px;
  color: var(--color-text-muted);
  text-transform: uppercase;
}

/* Page Content */
.page-content {
  flex: 1;
  padding: 32px;
  max-width: 1440px;
  width: 100%;
}
</style>
