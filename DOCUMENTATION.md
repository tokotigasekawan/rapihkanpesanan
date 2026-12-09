# 📦 Aplikasi Perapihan Pesanan Online - Documentation

Dokumentasi lengkap untuk **Aplikasi Perapihan Pesanan Online**.

## 📖 Daftar Isi

1. [Pengenalan](#pengenalan)
2. [Instalasi & Setup](#instalasi--setup)
3. [Cara Pakai](#cara-pakai)
4. [Fitur](#fitur)
5. [Format Input](#format-input)
6. [Customization](#customization)
7. [Deployment](#deployment)
8. [Troubleshooting](#troubleshooting)

---

## Pengenalan

**Aplikasi Perapihan Pesanan Online** adalah web app sederhana untuk:
- ✅ Paste pesanan mentah → format rapi otomatis
- ✅ Hapus simbol asterisk (*) dari angka
- ✅ Indentasi dan spacing rapi
- ✅ Print langsung dari browser
- ✅ Tidak perlu install atau koneksi database

### Teknologi
- **Frontend**: HTML5 + CSS3 + JavaScript (ES6)
- **Backend**: None (Pure client-side)
- **Database**: None (All in browser)
- **Dependencies**: ZERO (No libraries needed)

---

## Instalasi & Setup

### Requirement
- Browser modern (Chrome, Firefox, Safari, Edge)
- Text editor (VS Code, Notepad++, etc)
- Git (untuk push ke GitHub)

### Step 1: Download/Clone Project

**Option A: Download ZIP**
1. Klik tombol "Code" → "Download ZIP"
2. Extract folder
3. Siap pakai!

**Option B: Git Clone**
```bash
git clone https://github.com/USERNAME/aplikasi-perapihan-pesanan.git
cd aplikasi-perapihan-pesanan
```

### Step 2: Jalankan Aplikasi

Cukup buka file `index.html` di browser:
- Double-click `index.html`
- Atau klik kanan → "Open with Browser"
- Atau buka drag-drop ke browser

### Step 3: (Optional) Setup Live Server

Jika menggunakan VS Code:
1. Install extension "Live Server" (ID: ritwickdey.LiveServer)
2. Klik kanan `index.html` → "Open with Live Server"
3. Aplikasi otomatis reload saat ada perubahan

---

## Cara Pakai

### Langkah-Langkah Dasar

1. **Siapkan pesanan dalam format teks**
   - Contoh format ada di bawah (lihat Format Input)
   
2. **Buka aplikasi**
   - Buka `index.html` di browser
   
3. **Paste pesanan**
   - Klik area textarea di sebelah kiri
   - Paste pesanan Anda dengan Ctrl+V
   
4. **Proses pesanan**
   - Klik tombol "Proses Pesanan"
   - Atau tekan Ctrl+Enter
   
5. **Lihat hasil**
   - Hasil muncul di sebelah kanan
   - Sudah rapi dan siap cetak!
   
6. **Cetak atau edit**
   - Klik "🖨️ Cetak" untuk print
   - Atau "Kembali Edit" untuk ubah

### Keyboard Shortcuts

| Shortcut | Fungsi |
|----------|--------|
| `Ctrl+Enter` | Process order (sama dengan klik tombol) |
| `Tab` | Pindah ke field berikutnya |

---

## Fitur

### 1. Auto-Format Pesanan
- Otomatis menghapus asterisk (*) dari angka
- Memformat spacing dan indentasi
- Mempertahankan struktur asli pesanan

### 2. Print-Friendly
- CSS khusus untuk printing
- Hasil rapi di kertas A4
- Support landscape dan portrait

### 3. Responsive Design
- Berfungsi optimal di desktop
- Mobile-friendly UI
- Touch-friendly buttons

### 4. No Installation
- Murni HTML/CSS/JavaScript
- Tidak perlu install package apapun
- Tidak perlu koneksi internet untuk pakai
- Bisa diakses offline (after first load)

### 5. Fast Processing
- Processing instant (< 100ms)
- No server-side processing
- No database queries

---

## Format Input

### Template Pesanan

Pesanan harus mengikuti format seperti ini:

```
HALO TOKO TIGA SEKAWAN SIMPANG 1
Nama: Toko usaha baru
Lokasi: https://maps.google.com/?q=-6.7139134,107.2068793
=================
1. D45R-H&S SHP CLEAN&BALANCED (12)/RCG
* = 1 PCS x 10.000 = *10.000*

2. D12-AQUA BOTOL 1500 ML
* = 12 BTL x 4.708 = *56.496*

3. D20-JAGO MILK COKLAT COMP 15 GR (12)/BOX
* = 1 BOX x 10.100 = *10.100*
=================
TOTAL: *Rp 1.201.190*
=================
terimakasih
```

### Penjelasan Format

```
HEADER (Judul/Nama Toko)
Nama: [nama customer/toko]
Lokasi: [URL atau alamat]
=================          ← Garis pembatas
[nomor]. [nama produk]
* = [qty] [unit] x [harga] = *[subtotal]*
(baris kosong opsional)
[nomor]. [produk berikutnya]
* = ...
=================          ← Garis pembatas akhir
TOTAL: *[total harga]*
=================
FOOTER (Ucapan terima kasih, dll)
```

### Penting!

✅ **HARUS ADA:**
- Minimal 1 item dengan nomor
- Garis pembatas `=================` (sebelum & sesudah items)
- Format item: `nomor. nama_produk`
- Format nilai: `* = qty unit x harga = *total*`

❌ **JANGAN:**
- Format item yang tidak sesuai
- Asterisk (*) di tempat yang salah
- Spasi konsisten tapi format berantakan

---

## Customization

### Edit Warna

Buka `style.css`, cari section `:root`:

```css
:root {
    --primary-color: #2563eb;    /* Biru - ubah ke warna favorit */
    --secondary-color: #64748b;  /* Abu-abu */
    --success-color: #10b981;    /* Hijau - untuk tombol cetak */
    --danger-color: #ef4444;     /* Merah */
    --bg-color: #f8fafc;         /* Background */
    --card-bg: #ffffff;          /* White card */
    --text-color: #1e293b;       /* Text hitam */
}
```

Ubah hex color sesuai keinginan. Contoh:
```css
--primary-color: #ff6b6b;  /* Merah */
--primary-color: #51cf66;  /* Hijau */
--primary-color: #339af0;  /* Biru cerah */
```

### Edit Font

```css
body {
    font-family: 'Font Name', sans-serif;
}
```

Pilihan font yang bagus:
- `'Segoe UI', sans-serif` (Default)
- `'Arial', sans-serif` (Classic)
- `'Poppins', sans-serif` (Modern)
- `'Inter', sans-serif` (Minimalist)

### Edit Ukuran

```css
header h1 {
    font-size: 2.5em;  /* Ubah ukuran judul */
}

textarea {
    font-size: 13px;   /* Ubah ukuran text input */
}
```

---

## Deployment

### Option 1: GitHub Pages (Recommended ⭐)

**Langkah:**
1. Push project ke GitHub
2. Settings → Pages
3. Source: `main` branch → Save
4. Tunggu build (2-3 menit)
5. Aplikasi live di `https://USERNAME.github.io/REPO_NAME`

**Keuntungan:**
- Gratis selamanya
- Automatic deploy setiap push
- Custom domain support
- HTTPS included

### Option 2: Netlify

**Langkah:**
1. Connect GitHub repo di https://app.netlify.com
2. Auto-deploy setiap push
3. Live URL otomatis dibuat

**Keuntungan:**
- Sangat mudah
- Preview URL untuk setiap PR
- Environment variables support

### Option 3: Vercel

**Langkah:**
1. Import project di https://vercel.com/import
2. Connect GitHub
3. Deploy otomatis

**Keuntungan:**
- Sangat cepat
- Auto-scaling
- Analytics included

### Option 4: Self-Hosted

**Requirement:**
- Server dengan PHP/Node.js (opsional, hanya untuk serve static files)
- FTP/SSH access

**Langkah:**
1. Upload semua file ke server
2. Access via domain Anda
3. Done!

---

## Troubleshooting

### "Tombol Proses tidak berfungsi"

**Solusi:**
1. Cek input tidak kosong
2. Buka Console (F12 → Console tab)
3. Lihat ada error apa
4. Refresh browser (Ctrl+Shift+R)

### "Hasil output tidak rapi"

**Penyebab:**
- Format input tidak sesuai template
- Jarak spasi tidak konsisten
- Asterisk (*) tidak di tempat yang benar

**Solusi:**
- Copy-paste format template
- Pastikan format: `* = qty unit x price = *total*`
- Cek tidak ada typo

### "Tombol Cetak tidak muncul dialog"

**Solusi:**
1. Cek pop-up blocker browser
2. Izinkan pop-up untuk website ini
3. Coba Ctrl+P untuk print secara manual

### "Aplikasi lemot saat proses"

**Solusi:**
1. Kurangi jumlah items (test dengan 10 items)
2. Clear browser cache
3. Coba browser lain
4. Restart browser

### "Format output tidak sesuai harapan"

**Penyebab:**
- Parsing logic tidak match dengan input format
- Ada karakter spesial yang tidak dihandle

**Solusi:**
1. Edit format input sesuai template
2. Hapus karakter spesial (simbol yang aneh)
3. Gunakan plain text (jangan copy dari Word/Excel)

---

## File Structure

```
aplikasi-perapihan-pesanan/
├── index.html              ← Main application HTML
├── style.css               ← Styling & print CSS
├── script.js               ← Logic JavaScript
├── README.md               ← Quick readme
├── GITHUB-SETUP.md         ← GitHub setup guide
├── FEATURES.md             ← Fitur & dokumentasi
├── DOCUMENTATION.md        ← File ini
├── .gitignore              ← Git config
├── setup-git.sh            ← Setup script
└── QUICK-START.sh          ← Quick start guide
```

---

## Tips & Best Practices

### Input
- ✅ Gunakan plain text (jangan copy dari Word/Excel)
- ✅ Pastikan format konsisten
- ✅ Double-check sebelum proses
- ❌ Jangan ganti format item (harus `nomor. nama`)

### Output
- ✅ Preview hasil sebelum print
- ✅ Print test di print preview (Ctrl+P)
- ✅ Gunakan ukuran kertas A4
- ✅ Margin minimal untuk hemat tinta

### Maintenance
- ✅ Backup file penting
- ✅ Update browser secara berkala
- ✅ Clear cache jika ada bug aneh
- ✅ Commit changes ke Git dengan message jelas

---

## Support & Kontribusi

### Report Bug
1. Buka Issues di GitHub
2. Deskripsikan bug dengan jelas
3. Sertakan screenshot

### Request Fitur
1. Buka Issues dengan label `enhancement`
2. Jelaskan fitur yang diinginkan
3. Berikan use case

### Kontribusi Code
1. Fork repository
2. Buat branch baru: `git checkout -b feature/nama-fitur`
3. Commit changes: `git commit -m 'Add feature'`
4. Push ke branch: `git push origin feature/nama-fitur`
5. Buat Pull Request

---

## License

MIT License - Bebas digunakan untuk personal & commercial

---

## Changelog

### Version 1.0 (Initial Release)
- ✅ Core functionality complete
- ✅ Print support
- ✅ Responsive design
- ✅ Format parsing

---

**Last Updated:** December 9, 2024

Butuh bantuan? Hubungi support atau buka issue di GitHub!
