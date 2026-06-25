<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import { useToast } from '@/composables/useToast'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const toast = useToast()

const password = ref('')
const confirmPassword = ref('')
const loading = ref(false)
const success = ref(false)
const error = ref('')

async function handleSubmit() {
  error.value = ''
  if (password.value !== confirmPassword.value) {
    error.value = 'Password tidak cocok'
    return
  }

  loading.value = true
  try {
    const email = route.query.email || ''
    const token = route.query.token || ''

    if (!email || !token) {
      error.value = 'Link reset tidak valid. Gunakan link dari email.'
      loading.value = false
      return
    }

    await auth.resetPassword(email, token, password.value)
    success.value = true
    toast.success('Password berhasil direset!')
  } catch (e) {
    error.value = e.response?.data?.message || 'Reset password gagal'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div>
    <h2 class="text-2xl font-bold text-gray-800 mb-6">Reset Password</h2>
    <div v-if="success" class="text-center py-4">
      <p class="text-green-600 font-medium">Password berhasil direset!</p>
      <router-link to="/login" class="text-primary hover:underline text-sm mt-2 inline-block">Masuk dengan password baru</router-link>
    </div>
    <form v-else @submit.prevent="handleSubmit" class="space-y-4">
      <BaseInput v-model="password" label="Password Baru" type="password" placeholder="Min. 6 karakter" required />
      <BaseInput v-model="confirmPassword" label="Konfirmasi Password" type="password" placeholder="Ulangi password" required />
      <p v-if="error" class="text-sm text-danger">{{ error }}</p>
      <BaseButton :loading="loading" class="w-full">Reset Password</BaseButton>
    </form>
  </div>
</template>
