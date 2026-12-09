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

## 🚀 Cara Pakai

1. Buka `index.html` di browser
2. Paste pesanan Anda di area input
3. Klik tombol **"Proses Pesanan"** (atau tekan `Ctrl+Enter`)
4. **Pilih ukuran printer** di dropdown "Ukuran Printer" (58mm / 78mm / 80mm)
5. Lihat hasilnya di sebelah kanan (preview otomatis update)
6. Klik **"🖨️ Cetak"** untuk print ke thermal printer Anda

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
