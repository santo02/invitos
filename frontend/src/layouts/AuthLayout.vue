<script setup>
</script>

<template>
  <div class="min-h-screen flex items-center justify-center bg-gradient-to-br from-primary-light/20 to-secondary/10 px-4">
    <div class="w-full max-w-md">
      <div class="text-center mb-8">
        <h1 class="text-4xl font-bold text-primary" style="font-family: var(--font-logo);">Invitos</h1>
        <p class="text-gray-500 mt-1">Buat undangan digital yang indah</p>
      </div>
      <div class="bg-white rounded-2xl shadow-lg p-8">
        <slot />
      </div>
    </div>
  </div>
</template>
