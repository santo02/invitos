<template>
  <div class="min-h-screen bg-gray-50 py-12 px-4">
    <div class="max-w-2xl mx-auto">
      <div class="text-center mb-8">
        <h1 class="text-3xl font-bold text-gray-800">Syarat & Ketentuan</h1>
        <p class="text-gray-500 mt-2">Terakhir diperbarui: {{ new Date().toLocaleDateString('id-ID', { day: 'numeric', month: 'long', year: 'numeric' }) }}</p>
      </div>
      <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-8 space-y-6 text-gray-600 leading-relaxed">
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">1. Penerimaan Syarat</h2>
          <p>Dengan menggunakan layanan Invitos, Anda menyetujui syarat dan ketentuan yang berlaku.</p>
        </section>
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">2. Penggunaan Layanan</h2>
          <p>Anda bertanggung jawab atas konten undangan yang Anda buat. Dilarang menggunakan layanan untuk tujuan yang melanggar hukum atau tidak pantas.</p>
        </section>
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">3. Akun</h2>
          <p>Anda harus menjaga kerahasiaan akun dan password Anda. Anda bertanggung jawab atas semua aktivitas yang terjadi di akun Anda.</p>
        </section>
        <section>
          <h2 class="text-xl font-semibold text-gray-800 mb-2">4. Pembatasan Tanggung Jawab</h2>
          <p>Invitos disediakan "sebagaimana adanya". Kami tidak menjamin ketersediaan layanan tanpa gangguan.</p>
        </section>
        <div class="pt-4 border-t border-gray-200">
          <router-link to="/login" class="text-primary hover:underline text-sm">&larr; Kembali</router-link>
        </div>
      </div>
    </div>
  </div>
</template>
