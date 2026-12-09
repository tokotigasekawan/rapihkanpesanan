#!/bin/bash
# Script untuk setup GitHub repository

# Check if git is installed
if ! command -v git &> /dev/null; then
    echo "Git belum terinstall. Silakan install Git terlebih dahulu:"
    echo "https://git-scm.com/download/win"
    exit 1
fi

echo "🚀 Inisialisasi Git Repository..."

# Initialize git
git init

# Add all files
git add .

# Initial commit
git commit -m "Initial commit: Aplikasi Perapihan Pesanan Online

- Web app untuk merapihkan format pesanan
- Fitur paste & auto-format
- Tombol cetak langsung
- Responsive design"

# Display next steps
echo ""
echo "✅ Repository berhasil diinisialisasi!"
echo ""
echo "📋 Langkah selanjutnya:"
echo "1. Buat repository baru di GitHub (https://github.com/new)"
echo "2. Jalankan command berikut:"
echo ""
echo "   git branch -M main"
echo "   git remote add origin https://github.com/USERNAME/REPO_NAME.git"
echo "   git push -u origin main"
echo ""
echo "⚠️  Ganti USERNAME dan REPO_NAME dengan milik Anda!"
