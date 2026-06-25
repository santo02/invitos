<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseInput from '@/components/ui/BaseInput.vue'

const router = useRouter()
const auth = useAuthStore()
const fullName = ref('')
const email = ref('')
const password = ref('')
const loading = ref(false)
const error = ref('')

async function handleRegister() {
  error.value = ''
  loading.value = true
  try {
    await auth.register(fullName.value, email.value, password.value)
    router.push('/app')
  } catch (e) {
    error.value = e.response?.data?.message || 'Registrasi gagal'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div>
    <h2 class="text-2xl font-bold text-gray-800 mb-6">Daftar Akun</h2>
    <form @submit.prevent="handleRegister" class="space-y-4">
      <BaseInput v-model="fullName" label="Nama Lengkap" placeholder="Nama lengkap" required />
      <BaseInput v-model="email" label="Email" type="email" placeholder="nama@email.com" required />
      <BaseInput v-model="password" label="Password" type="password" placeholder="Min. 6 karakter" required />
      <p v-if="error" class="text-sm text-danger">{{ error }}</p>
      <BaseButton :loading="loading" class="w-full">Daftar</BaseButton>
    </form>
    <p class="mt-4 text-center text-sm text-gray-500">
      Sudah punya akun? <router-link to="/login" class="text-primary hover:underline">Masuk</router-link>
    </p>
  </div>
</template>
