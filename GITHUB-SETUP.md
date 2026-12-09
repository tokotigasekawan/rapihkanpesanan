# 📖 Panduan GitHub Setup

Ikuti langkah-langkah di bawah untuk push aplikasi ini ke GitHub.

## Prasyarat

- ✅ Sudah punya akun GitHub (https://github.com/signup)
- ✅ Git sudah terinstall (https://git-scm.com/download/win)
- ✅ Sudah buka Command Prompt atau PowerShell di folder ini

## Langkah-Langkah

### 1️⃣ Buka Terminal/PowerShell

```powershell
# PowerShell
cd "C:\Users\NARA\OneDrive\Documents\NARA12321001\APLIKASI PERAPIHAN TEXT"
```

### 2️⃣ Konfigurasi Git (Jika Pertama Kali)

```bash
git config --global user.name "Nama Anda"
git config --global user.email "email@github.com"
```

### 3️⃣ Inisialisasi Repository

```bash
git init
```

### 4️⃣ Tambah Semua File

```bash
git add .
```

### 5️⃣ Commit Pertama

```bash
git commit -m "Initial commit: Aplikasi Perapihan Pesanan Online"
```

### 6️⃣ Buat Repository di GitHub

1. Buka https://github.com/new
2. Isi nama repository (contoh: `aplikasi-perapihan-pesanan`)
3. Pilih **Public** agar bisa diakses orang lain
4. Jangan centang "Initialize with README"
5. Klik **Create repository**

### 7️⃣ Setup Remote & Push

Setelah membuat repository, copy command yang muncul di halaman GitHub. Biasanya seperti ini:

```bash
git branch -M main
git remote add origin https://github.com/USERNAME/aplikasi-perapihan-pesanan.git
git push -u origin main
```

**Ganti `USERNAME` dengan username GitHub Anda!**

### 8️⃣ Verifikasi

Buka repository Anda di browser:
```
https://github.com/USERNAME/aplikasi-perapihan-pesanan
```

Semua file harus terlihat di sana!

## 🚀 Push Update Selanjutnya

Setiap kali Anda update file:

```bash
git add .
git commit -m "Deskripsi perubahan"
git push
```

## 📝 Tips & Trik

### Melihat Status Repository
```bash
git status
```

### Melihat Commit History
```bash
git log --oneline
```

### Undo Last Commit (Belum Push)
```bash
git reset HEAD~1
```

### Clone Repository (Di Komputer Lain)
```bash
git clone https://github.com/USERNAME/aplikasi-perapihan-pesanan.git
```

## 🆘 Troubleshooting

### "Git is not recognized"
- Pastikan Git sudah diinstall: https://git-scm.com/download/win
- Restart terminal setelah install

### "Authentication failed"
- Gunakan Personal Access Token bukan password
- Buat token di: https://github.com/settings/tokens
- Paste token saat diminta password

### "Failed to connect to GitHub.com"
- Pastikan koneksi internet aktif
- Cek firewall/antivirus tidak memblokir Git

---

Butuh bantuan? Lihat dokumentasi resmi: https://docs.github.com/en/get-started
