<template>
  <div class="min-h-screen bg-gray-50 py-12 px-4">
    <div class="max-w-2xl mx-auto">
      <div class="text-center mb-8">
        <h1 class="text-3xl font-bold text-gray-800">Kebijakan Privasi</h1>
        <p class="text-gray-500 mt-2">Terakhir diperbarui: {{ new Date().toLocaleDateString('id-ID', { day: 'numeric', month: 'long', year: 'numeric' }) }}</p>
      </div>
      <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-8 space-y-6 text-gray-600 leading-relaxed">
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">1. Informasi yang Kami Kumpulkan</h2>
          <p>Kami mengumpulkan informasi yang Anda berikan saat mendaftar, membuat undangan, dan menggunakan layanan kami. Ini termasuk nama, email, dan konten undangan yang Anda buat.</p>
        </section>
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">2. Penggunaan Informasi</h2>
          <p>Informasi Anda digunakan untuk menyediakan dan meningkatkan layanan undangan digital kami, termasuk menyimpan undangan, mengelola RSVP, dan buku tamu.</p>
        </section>
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">3. Penyimpanan Data</h2>
          <p>Data Anda disimpan secara aman di server kami. Gambar yang diunggah disimpan di server dan dapat diakses melalui URL publik.</p>
        </section>
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">4. Hak Anda</h2>
          <p>Anda dapat menghapus akun dan data Anda kapan saja melalui pengaturan akun.</p>
        </section>
        <div class="pt-4 border-t border-gray-200">
          <router-link to="/login" class="text-primary hover:underline text-sm">&larr; Kembali</router-link>
        </div>
      </div>
    </div>
  </div>
</template>
