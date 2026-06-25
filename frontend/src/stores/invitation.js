import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '@/services/api'

export const useInvitationStore = defineStore('invitation', () => {
  const invitations = ref([])
  const currentInvitation = ref(null)
  const loading = ref(false)

  async function fetchInvitations() {
    loading.value = true
    try {
      const { data } = await api.get('/invitations')
      invitations.value = data
    } finally {
      loading.value = false
    }
  }

  async function fetchInvitation(id) {
    loading.value = true
    try {
      const { data } = await api.get(`/invitations/${id}`)
      currentInvitation.value = data
    } finally {
      loading.value = false
    }
  }

  return {
    invitations,
    currentInvitation,
    loading,
    fetchInvitations,
    fetchInvitation,
  }
})
