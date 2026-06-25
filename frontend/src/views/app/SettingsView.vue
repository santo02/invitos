<template>
  <div>
    <h1 class="text-2xl font-bold text-gray-800 mb-8">Pengaturan</h1>
    <div class="max-w-lg space-y-6">
      <!-- Profile Section -->
      <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
        <h3 class="text-lg font-semibold text-gray-800 mb-4">Profil</h3>
        <form @submit.prevent="updateProfile" class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Nama Lengkap</label>
            <input v-model="profileForm.fullName" type="text" required
              class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-primary/20 focus:border-primary outline-none transition" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Email</label>
            <input :value="auth.user?.email" type="email" disabled
              class="w-full px-4 py-2.5 border border-gray-200 rounded-lg bg-gray-50 text-gray-500 cursor-not-allowed" />
            <p class="text-xs text-gray-400 mt-1">Email tidak dapat diubah</p>
          </div>
          <button type="submit" :disabled="profileSaving"
            class="px-4 py-2 bg-primary text-white rounded-lg text-sm font-medium hover:bg-primary-dark transition disabled:opacity-50">
            <span v-if="profileSaving">Menyimpan...</span>
            <span v-else>Simpan Perubahan</span>
          </button>
          <p v-if="profileSuccess" class="text-sm text-emerald-600">{{ profileSuccess }}</p>
          <p v-if="profileError" class="text-sm text-red-500">{{ profileError }}</p>
        </form>
      </div>

      <!-- Change Password Section -->
      <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
        <h3 class="text-lg font-semibold text-gray-800 mb-4">Ubah Password</h3>
        <form @submit.prevent="changePassword" class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Password Lama</label>
            <input v-model="passwordForm.currentPassword" type="password" required
              class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-primary/20 focus:border-primary outline-none transition" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Password Baru</label>
            <input v-model="passwordForm.newPassword" type="password" required minlength="6"
              class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-primary/20 focus:border-primary outline-none transition" />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Konfirmasi Password Baru</label>
            <input v-model="passwordForm.confirmPassword" type="password" required minlength="6"
              class="w-full px-4 py-2.5 border border-gray-200 rounded-lg focus:ring-2 focus:ring-primary/20 focus:border-primary outline-none transition" />
          </div>
          <button type="submit" :disabled="passwordSaving"
            class="px-4 py-2 bg-primary text-white rounded-lg text-sm font-medium hover:bg-primary-dark transition disabled:opacity-50">
            <span v-if="passwordSaving">Menyimpan...</span>
            <span v-else>Ubah Password</span>
          </button>
          <p v-if="passwordSuccess" class="text-sm text-emerald-600">{{ passwordSuccess }}</p>
          <p v-if="passwordError" class="text-sm text-red-500">{{ passwordError }}</p>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { authApi } from '@/services/invitationApi'
import { useToast } from '@/composables/useToast'

const auth = useAuthStore()
const { success: toastSuccess, error: toastError } = useToast()

// Profile
const profileForm = ref({ fullName: auth.user?.fullName || '' })
const profileSaving = ref(false)
const profileSuccess = ref('')
const profileError = ref('')

async function updateProfile() {
  profileSaving.value = true
  profileSuccess.value = ''
  profileError.value = ''
  try {
    const res = await authApi.updateProfile({ fullName: profileForm.value.fullName })
    profileSuccess.value = res.message || 'Profil berhasil diperbarui'
    // Update auth store
    if (res.data) {
      const stored = JSON.parse(localStorage.getItem('user') || '{}')
      stored.fullName = res.data.fullName
      localStorage.setItem('user', JSON.stringify(stored))
      auth.user = { ...auth.user, fullName: res.data.fullName }
    }
    toastSuccess('Profil berhasil diperbarui')
  } catch (err) {
    profileError.value = err.response?.data?.message || 'Gagal memperbarui profil'
    toastError(profileError.value)
  } finally {
    profileSaving.value = false
  }
}

// Change Password
const passwordForm = ref({ currentPassword: '', newPassword: '', confirmPassword: '' })
const passwordSaving = ref(false)
const passwordSuccess = ref('')
const passwordError = ref('')

async function changePassword() {
  passwordError.value = ''
  passwordSuccess.value = ''

  if (passwordForm.value.newPassword !== passwordForm.value.confirmPassword) {
    passwordError.value = 'Konfirmasi password tidak cocok'
    return
  }

  passwordSaving.value = true
  try {
    const res = await authApi.changePassword({
      currentPassword: passwordForm.value.currentPassword,
      newPassword: passwordForm.value.newPassword
    })
    passwordSuccess.value = res.message || 'Password berhasil diubah'
    toastSuccess('Password berhasil diubah')
    passwordForm.value = { currentPassword: '', newPassword: '', confirmPassword: '' }
  } catch (err) {
    passwordError.value = err.response?.data?.message || 'Gagal mengubah password'
    toastError(passwordError.value)
  } finally {
    passwordSaving.value = false
  }
}
</script>
