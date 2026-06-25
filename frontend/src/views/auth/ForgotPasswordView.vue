<script setup>
import { ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import { useToast } from '@/composables/useToast'

const auth = useAuthStore()
const toast = useToast()

const email = ref('')
const loading = ref(false)
const sent = ref(false)
const error = ref('')

async function handleSubmit() {
  error.value = ''
  loading.value = true
  try {
    await auth.forgotPassword(email.value)
    sent.value = true
    toast.success('Link reset password telah dikirim!')
  } catch (e) {
    error.value = e.response?.data?.message || 'Terjadi kesalahan'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div>
    <h2 class="text-2xl font-bold text-gray-800 mb-2">Lupa Password</h2>
    <p class="text-sm text-gray-500 mb-6">Masukkan email Anda untuk menerima link reset password.</p>
    <div v-if="sent" class="text-center py-4">
      <p class="text-green-600 font-medium">Link reset telah dikirim ke email Anda.</p>
      <p class="text-xs text-gray-400 mt-2">(Untuk MVP, cek log backend untuk token reset)</p>
      <router-link to="/login" class="text-primary hover:underline text-sm mt-2 inline-block">Kembali ke login</router-link>
    </div>
    <form v-else @submit.prevent="handleSubmit" class="space-y-4">
      <BaseInput v-model="email" label="Email" type="email" placeholder="nama@email.com" required />
      <p v-if="error" class="text-sm text-danger">{{ error }}</p>
      <BaseButton :loading="loading" class="w-full">Kirim Link Reset</BaseButton>
    </form>
    <p class="mt-4 text-center text-sm text-gray-500">
      <router-link to="/login" class="text-primary hover:underline">Kembali ke login</router-link>
    </p>
  </div>
</template>
