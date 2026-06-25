<template>
  <div class="min-h-screen bg-white">
    <!-- Navbar -->
    <nav class="fixed top-0 left-0 right-0 z-50 bg-white/90 backdrop-blur-md border-b border-gray-100">
      <div class="max-w-6xl mx-auto px-6 py-4 flex items-center justify-between">
        <h1 class="text-3xl font-bold text-primary" style="font-family: var(--font-logo);">Invitos</h1>
        <div class="hidden sm:flex items-center gap-6">
          <a href="#features" class="text-sm text-gray-600 hover:text-primary transition">Fitur</a>
          <a href="#how-it-works" class="text-sm text-gray-600 hover:text-primary transition">Cara Kerja</a>
          <router-link to="/login" class="text-sm text-gray-600 hover:text-primary transition">Masuk</router-link>
          <router-link to="/register" class="px-5 py-2 bg-primary text-white text-sm font-medium rounded-lg hover:bg-primary-dark transition">
            Daftar Gratis
          </router-link>
        </div>
        <router-link to="/login" class="sm:hidden text-sm text-primary font-medium">Masuk</router-link>
      </div>
    </nav>

    <!-- Hero -->
    <section class="pt-32 pb-20 px-6 text-center bg-gradient-to-b from-primary/5 to-white">
      <div class="max-w-3xl mx-auto space-y-8">
        <div class="inline-flex items-center gap-2 px-4 py-1.5 bg-primary/10 text-primary text-sm font-medium rounded-full">
          <span class="material-symbols-outlined text-[16px]">auto_awesome</span>
          Platform Undangan Digital
        </div>
        <h2 class="text-4xl md:text-5xl lg:text-6xl font-display font-bold text-gray-900 leading-tight">
          Buat Undangan Online <span class="text-primary">Indah</span> dalam Hitungan Menit
        </h2>
        <p class="text-lg text-gray-500 max-w-xl mx-auto">
          Desain, kustomisasi, dan bagikan undangan digital Anda dengan mudah. Dilengkapi RSVP, buku tamu, dan QR code.
        </p>
        <div class="flex flex-col sm:flex-row items-center justify-center gap-4">
          <router-link to="/register" class="px-8 py-3.5 bg-primary text-white font-medium rounded-xl hover:bg-primary-dark transition shadow-lg shadow-primary/20">
            Mulai Buat Undangan
          </router-link>
          <a href="#how-it-works" class="px-8 py-3.5 border border-gray-200 text-gray-700 font-medium rounded-xl hover:bg-gray-50 transition">
            Lihat Cara Kerja
          </a>
        </div>
      </div>
    </section>

    <!-- Features -->
    <section id="features" class="py-20 px-6 bg-gray-50">
      <div class="max-w-6xl mx-auto">
        <div class="text-center mb-14">
          <h3 class="text-3xl font-display font-bold text-gray-900">Semua yang Anda Butuhkan</h3>
          <p class="text-gray-500 mt-3">Fitur lengkap untuk membuat undangan digital profesional</p>
        </div>
        <div class="grid sm:grid-cols-2 lg:grid-cols-3 gap-8">
          <div v-for="feature in features" :key="feature.title" class="bg-white rounded-2xl p-6 border border-gray-100 shadow-sm hover:shadow-md transition">
            <div class="w-12 h-12 rounded-xl bg-primary/10 flex items-center justify-center mb-4">
              <span class="material-symbols-outlined text-primary text-2xl">{{ feature.icon }}</span>
            </div>
            <h4 class="text-lg font-semibold text-gray-800 mb-2">{{ feature.title }}</h4>
            <p class="text-sm text-gray-500 leading-relaxed">{{ feature.desc }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- How It Works -->
    <section id="how-it-works" class="py-20 px-6">
      <div class="max-w-4xl mx-auto">
        <div class="text-center mb-14">
          <h3 class="text-3xl font-display font-bold text-gray-900">Cara Kerja</h3>
          <p class="text-gray-500 mt-3">Tiga langkah mudah untuk undangan impian Anda</p>
        </div>
        <div class="grid md:grid-cols-3 gap-10">
          <div v-for="(step, i) in steps" :key="step.title" class="text-center">
            <div class="w-16 h-16 rounded-full bg-primary text-white text-2xl font-bold flex items-center justify-center mx-auto mb-5">
              {{ i + 1 }}
            </div>
            <h4 class="text-lg font-semibold text-gray-800 mb-2">{{ step.title }}</h4>
            <p class="text-sm text-gray-500">{{ step.desc }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- CTA -->
    <section class="py-20 px-6 bg-primary text-white text-center">
      <div class="max-w-2xl mx-auto space-y-6">
        <h3 class="text-3xl font-display font-bold">Siap Membuat Undangan Anda?</h3>
        <p class="text-white/80">Daftar gratis dan buat undangan digital pertama Anda sekarang.</p>
        <router-link to="/register" class="inline-block px-8 py-3.5 bg-white text-primary font-medium rounded-xl hover:bg-gray-100 transition shadow-lg">
          Daftar Gratis Sekarang
        </router-link>
      </div>
    </section>

    <!-- Footer -->
    <footer class="py-10 px-6 bg-gray-900 text-gray-400">
      <div class="max-w-6xl mx-auto flex flex-col sm:flex-row items-center justify-between gap-4">
        <h4 class="text-2xl font-bold text-white" style="font-family: var(--font-logo);">Invitos</h4>
        <div class="flex items-center gap-6 text-sm">
          <router-link to="/privacy" class="hover:text-white transition">Kebijakan Privasi</router-link>
          <router-link to="/terms" class="hover:text-white transition">Syarat & Ketentuan</router-link>
        </div>
        <p class="text-xs">&copy; {{ new Date().getFullYear() }} Invitos. All rights reserved.</p>
      </div>
    </footer>
  </div>
</template>

<script setup>
const features = [
  { icon: 'palette', title: 'Editor Visual', desc: 'Atur tampilan undangan dengan editor section-by-section. Ubah warna, font, dan konten sesuai keinginan Anda.' },
  { icon: 'image', title: 'Upload Gambar', desc: 'Unggah foto cover dan galeri untuk mempercantik undangan digital Anda.' },
  { icon: 'qr_code_2', title: 'QR Code & Share', desc: 'Bagikan undangan melalui WhatsApp, email, atau QR code yang otomatis dibuat.' },
  { icon: 'event_upcoming', title: 'RSVP', desc: 'Kelola konfirmasi kehadiran tamu dengan form RSVP terintegrasi. Export data ke CSV.' },
  { icon: 'book', title: 'Buku Tamu', desc: 'Kumpulkan ucapan dan doa dari tamu melalui buku tamu digital.' },
  { icon: 'devices', title: 'Responsif', desc: 'Tampilan undangan menyesuaikan sempurna di semua perangkat, dari desktop hingga mobile.' },
]

const steps = [
  { title: 'Pilih Template', desc: 'Pilih dari berbagai template undangan yang tersedia sesuai jenis acara Anda.' },
  { title: 'Kustomisasi', desc: 'Edit konten, warna tema, dan upload gambar. Atur section sesuai kebutuhan.' },
  { title: 'Publikasi & Bagikan', desc: 'Publikasikan undangan dan bagikan link atau QR code ke tamu undangan Anda.' },
]
</script>
