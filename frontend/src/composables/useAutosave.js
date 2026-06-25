import { ref, watch, computed } from 'vue'

export function useAutosave(data, saveFn, options = {}) {
  const {
    debounceMs = 1000,
    maxRetries = 3,
  } = options

  const saveStatus = ref('saved') // 'saved' | 'saving' | 'error' | 'dirty'
  const lastSavedAt = ref(null)
  const errorMessage = ref(null)
  let debounceTimer = null
  let retryCount = 0

  const isDirty = computed(() => saveStatus.value === 'dirty' || saveStatus.value === 'saving')
  const statusText = computed(() => {
    switch (saveStatus.value) {
      case 'saving': return 'Menyimpan...'
      case 'dirty': return 'Perubahan belum tersimpan'
      case 'error': return errorMessage.value || 'Gagal menyimpan'
      case 'saved':
        if (lastSavedAt.value) {
          return `Tersimpan ${formatTime(lastSavedAt.value)}`
        }
        return 'Tersimpan'
      default: return ''
    }
  })

  const statusColor = computed(() => {
    switch (saveStatus.value) {
      case 'saving': return 'text-amber-500'
      case 'dirty': return 'text-gray-400'
      case 'error': return 'text-danger'
      case 'saved': return 'text-emerald-500'
      default: return 'text-gray-400'
    }
  })

  function scheduleSave() {
    saveStatus.value = 'dirty'
    errorMessage.value = null

    if (debounceTimer) clearTimeout(debounceTimer)

    debounceTimer = setTimeout(async () => {
      await performSave()
    }, debounceMs)
  }

  async function performSave() {
    saveStatus.value = 'saving'
    retryCount = 0

    while (retryCount <= maxRetries) {
      try {
        await saveFn(data.value)
        saveStatus.value = 'saved'
        lastSavedAt.value = new Date()
        errorMessage.value = null
        return
      } catch (err) {
        retryCount++
        if (retryCount > maxRetries) {
          saveStatus.value = 'error'
          errorMessage.value = err.message || 'Gagal menyimpan'
          console.error('Autosave failed after retries:', err)
          return
        }
        // Exponential backoff
        const delay = Math.min(1000 * Math.pow(2, retryCount), 10000)
        await new Promise(r => setTimeout(r, delay))
      }
    }
  }

  function saveNow() {
    if (debounceTimer) clearTimeout(debounceTimer)
    return performSave()
  }

  // Watch for deep changes in data
  watch(data, () => {
    scheduleSave()
  }, { deep: true })

  return {
    saveStatus,
    statusText,
    statusColor,
    isDirty,
    lastSavedAt,
    errorMessage,
    saveNow,
    scheduleSave,
  }
}

function formatTime(date) {
  if (!date) return ''
  const d = new Date(date)
  return d.toLocaleTimeString('id-ID', { hour: '2-digit', minute: '2-digit', second: '2-digit' })
}
