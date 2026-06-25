<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import { useToast } from '@/composables/useToast'

const router = useRouter()
const auth = useAuthStore()
const toast = useToast()

const email = ref('')
const password = ref('')
const loading = ref(false)
const error = ref('')

async function handleLogin() {
  error.value = ''
  loading.value = true
  try {
    await auth.login(email.value, password.value)
    toast.success('Login berhasil!')
    router.push('/app')
  } catch (e) {
    error.value = e.response?.data?.message || 'Email atau password salah'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div>
    <h2 class="text-2xl font-bold text-gray-800 mb-6">Masuk</h2>
    <form @submit.prevent="handleLogin" class="space-y-4">
      <BaseInput v-model="email" label="Email" type="email" placeholder="nama@email.com" required />
      <BaseInput v-model="password" label="Password" type="password" placeholder="Masukkan password" required />
      <p v-if="error" class="text-sm text-danger">{{ error }}</p>
      <BaseButton :loading="loading" class="w-full">Masuk</BaseButton>
    </form>
    <div class="mt-4 text-center text-sm text-gray-500 space-y-1">
      <router-link to="/forgot-password" class="text-primary hover:underline">Lupa password?</router-link>
      <p>Belum punya akun? <router-link to="/register" class="text-primary hover:underline">Daftar</router-link></p>
    </div>
  </div>
</template>
