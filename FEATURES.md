# Aplikasi Perapihan Pesanan Online

Aplikasi web simple untuk merapihkan format pesanan online. 

## ✨ Fitur Utama

✅ **Paste & Auto-Format** - Paste pesanan mentah → format rapi otomatis  
✅ **Hapus Asterisk** - Otomatis bersihkan simbol `*` dari angka  
✅ **Indentasi Rapi** - Item dan nilai terindentasi dengan sempurna  
✅ **Tombol Cetak** - Print langsung dari browser  
✅ **Responsive Design** - Berjalan di desktop & mobile  
✅ **No Dependencies** - Pure HTML/CSS/JavaScript - super cepat!  

## 🎯 Use Case

Cocok untuk:
- Toko online (order management)
- Reseller/dropshipper
- Warung/restoran
- Pabrik/supplier

## 🚀 Quick Start

1. Buka `index.html` di browser
2. Paste pesanan Anda
3. Klik **Proses Pesanan**
4. Klik **Cetak** untuk print

## 📋 Input Format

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
```

## ⚙️ Tech Stack

- **HTML5** - Semantic markup
- **CSS3** - Grid, Flexbox, Media Queries
- **JavaScript (ES6)** - Zero external dependencies
- **Responsive** - Works on all screen sizes
- **Print-friendly** - Optimized for printing

## 📂 File Structure

```
.
├── index.html           # Main application
├── style.css            # Styling & print styles
├── script.js            # Logic & parsing
├── README.md            # This file
├── GITHUB-SETUP.md      # GitHub setup guide
└── .gitignore           # Git ignore rules
```

## 🎨 Screenshots

**Input Area:**
- Large textarea untuk paste pesanan
- Proses button (atau Ctrl+Enter)
- Clear button

**Output Area:**
- Preview hasil formatting
- Print button (🖨️ Cetak)
- Back to edit button

## 💡 Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Enter` | Process order |
| `Tab` | Move to next field |

## 🔧 Customization

### Ubah Warna

Edit variable di `style.css`:

```css
:root {
    --primary-color: #2563eb;    /* Ubah warna biru */
    --success-color: #10b981;    /* Ubah warna hijau */
    --text-color: #1e293b;       /* Ubah warna teks */
}
```

### Ubah Font

Ganti di `style.css`:

```css
body {
    font-family: 'Font Name', sans-serif;
}
```

## 🐛 Known Limitations

- Tidak ada auto-save (refresh = data hilang - gunakan localStorage jika perlu)
- Parsing terbatas pada format khusus
- No backend/database (semua di browser)

## 🚀 Deployment Options

### Option 1: GitHub Pages (Free! ⭐)
1. Push ke GitHub
2. Settings → Pages → Source: main branch
3. Aplikasi langsung live di `https://username.github.io/repo-name`

### Option 2: Netlify (Free! ⭐)
1. Connect GitHub repository
2. Auto-deploy setiap push

### Option 3: Vercel (Free! ⭐)
1. Import project dari GitHub
2. Auto-deploy

## 📚 Development

Tidak perlu build process, cukup:

```bash
# Buka di browser
start index.html

# Atau gunakan live server
# Install VS Code Extension: Live Server
# Right-click index.html → Open with Live Server
```

## 🤝 Contributing

Pull requests welcome! Silakan fork dan buat improvement.

## 📄 License

MIT License - bebas digunakan untuk personal & commercial

## 👨‍💻 Author

Made with ❤️ untuk Toko Tiga Sekawan

---

**Butuh bantuan?**
- 📖 Baca [GITHUB-SETUP.md](./GITHUB-SETUP.md) untuk setup
- 🐛 Report bug di Issues
- 💬 Diskusi di Discussions

