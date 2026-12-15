# 📦 Aplikasi Perapihan Pesanan Online

Aplikasi web sederhana untuk merapihkan format pesanan online. Paste pesanan mentah dan dapatkan format yang rapi dan siap cetak!

## ✨ Fitur

- ✅ **Paste & Process** - Paste pesanan mentah, otomatis format rapi
- ✅ **Hapus Asterisk** - Otomatis menghapus simbol `*` dari angka
- ✅ **Indentasi Rapi** - Item dan nilai terindentasi dengan baik
- ✅ **Printer Selection** - Pilih ukuran printer (58mm, 78mm, 80mm) 🖨️
- ✅ **Print to Thermal Printer** - Cetak langsung ke thermal printer roll
- ✅ **Responsive** - Bisa diakses dari desktop dan mobile
- ✅ **Dark Mode Ready** - Interface modern dan nyaman dipandang
- ✅ **PWA** - Bisa dipasang dan digunakan offline

## 🚀 Cara Pakai

1. Jalankan `npm start`, lalu buka `http://localhost:8080`
2. Pada Chrome/Edge, pilih tombol **"Pasang Aplikasi"** atau menu browser **Install app**
3. Paste pesanan Anda di area input
4. Klik tombol **"Proses Pesanan"** (atau tekan `Ctrl+Enter`)
5. **Pilih ukuran printer** di dropdown "Ukuran Printer" (58mm / 78mm / 80mm)
6. Lihat hasilnya di sebelah kanan (preview otomatis update)
7. Klik **"🖨️ Cetak"** untuk print ke thermal printer Anda

Panjang halaman mengikuti ukuran kertas yang dipilih pada browser atau driver
printer. Di dialog cetak, pilih printer thermal, skala 100%, tanpa margin dan
tanpa header/footer. Jika kertas masih terlalu panjang, periksa ukuran kertas
atau mode roll di driver printer. Ukuran kertas khusus bergantung pada driver.

### Cetak langsung RP58 di Windows

Cetak langsung mengirim teks ESC/POS ke antrean Windows `RP58 Printer`, tanpa
ukuran halaman tetap. Printer harus mendukung ESC/POS; cara ini perlu diuji pada
printer fisik dan mungkin tetap membutuhkan sedikit kertas untuk mencapai posisi
sobek. Fitur ini tidak menampilkan dialog atau pratinjau cetak browser.

1. Pastikan printer Windows bernama `RP58 Printer` terhubung di komputer yang
   sama dengan browser, lalu buka `MULAI-CETAK-RP58.cmd` dari folder aplikasi.
   Windows harus menyediakan .NET Framework 4 dengan compiler C#.
2. Biarkan jendela pembantu terbuka dan jangan bagikan kode yang ditampilkan.
3. Buka situs GitHub Pages aplikasi ini, proses pesanan, pilih ukuran 58 mm,
   lalu klik **Cetak langsung RP58**.
4. Masukkan kode dari jendela pembantu ketika diminta. Jika browser meminta
   izin akses ke jaringan/perangkat lokal, izinkan untuk aplikasi ini.
5. Tutup jendela pembantu saat selesai. Kode berubah setiap kali dibuka kembali.

Cetak langsung tidak mendukung semua karakter Unicode; jika ada karakter yang
tidak didukung, aplikasi akan menampilkan kesalahan tanpa mengirim pesanan.
Tombol **Cetak** biasa tetap tersedia untuk browser dan printer lainnya.

## 🖨️ Printer Support

- **58mm Thermal Printer** - Ukuran kecil, hemat kertas
- **78mm Thermal Printer** - Ukuran medium (custom)
- **80mm Thermal Printer** - Ukuran standar ESC/POS (recommended)

Untuk setup printer, lihat [PRINTER-GUIDE.md](./PRINTER-GUIDE.md)

## 📋 Format Input

Pesanan harus memiliki struktur seperti ini:

```
HALO TOKO TIGA SEKAWAN SIMPANG 1
Nama: Toko usaha baru
Lokasi: https://maps.google.com/?q=-6.7139134,107.2068793
=================
1. D45R-H&S SHP CLEAN&BALANCED (12)/RCG
* = 1 PCS x 10.000 = *10.000*

2. D12-AQUA BOTOL 1500 ML
* = 12 BTL x 4.708 = *56.496*
=================
TOTAL: *Rp 1.201.190*
=================
terimakasih
```

## 🎯 Apa yang Dilakukan

- Menghapus simbol `*` dari angka
- Memformat indentasi otomatis
- Merapihkan spasi antar baris
- Mempertahankan struktur pesanan

## 💻 File Structure

```
.
├── index.html       # Halaman utama
├── style.css        # Styling
├── script.js        # Logic JavaScript
├── manifest.webmanifest # Konfigurasi PWA
├── service-worker.js    # Cache dan dukungan offline
├── icon-192.png     # Ikon PWA 192px
├── icon-512.png     # Ikon PWA 512px
├── server.js        # Server lokal PWA
├── README.md        # Dokumentasi (file ini)
└── .gitignore       # Git ignore rules
```

## 🛠️ Teknologi

- **HTML5** - Struktur
- **CSS3** - Styling & Print
- **JavaScript (Vanilla)** - Logic tanpa library external

## 📱 Browser Support

- ✅ Chrome/Chromium
- ✅ Firefox
- ✅ Safari
- ✅ Edge
- ✅ Mobile Browser

## 🔄 Push ke GitHub

```bash
git init
git add .
git commit -m "Initial commit: Aplikasi Perapihan Pesanan"
git branch -M main
git remote add origin https://github.com/username/nama-repo.git
git push -u origin main
```

## 📝 Lisensi

Bebas digunakan untuk siapa saja

---

Made with ❤️ untuk Toko Tiga Sekawan
