// Ambil elemen DOM
const inputPesanan = document.getElementById('inputPesanan');
const btnProses = document.getElementById('btnProses');
const btnClear = document.getElementById('btnClear');
const btnCetak = document.getElementById('btnCetak');
const btnCetakLangsung = document.getElementById('btnCetakLangsung');
const btnKembali = document.getElementById('btnKembali');
const printerSize = document.getElementById('printerSize');
const inputSection = document.querySelector('.input-section');
const outputSection = document.getElementById('outputSection');
const hasilPesanan = document.getElementById('hasilPesanan');

// Event listeners
btnProses.addEventListener('click', prosesPesanan);
btnClear.addEventListener('click', bersihkanForm);
btnCetak.addEventListener('click', cetakPesanan);
btnCetakLangsung.addEventListener('click', cetakLangsung);
btnKembali.addEventListener('click', kembaliEdit);
printerSize.addEventListener('change', updatePrinterSize);

// Allow Enter+Ctrl to process
inputPesanan.addEventListener('keydown', (e) => {
    if (e.ctrlKey && e.key === 'Enter') {
        prosesPesanan();
    }
});

function prosesPesanan() {
    const text = inputPesanan.value.trim();
    
    if (!text) {
        tampilkanError('Mohon masukkan pesanan terlebih dahulu!');
        return;
    }

    try {
        const hasil = perbaikiFormatPesanan(text);
        tampilkanHasil(hasil);
    } catch (error) {
        tampilkanError('Gagal memproses pesanan: ' + error.message);
    }
}

function perbaikiFormatPesanan(text) {
    // Split per baris
    const lines = text.split('\n').map(line => line.trimRight());
    
    let output = [];
    let inItems = false;
    
    for (let i = 0; i < lines.length; i++) {
        const line = lines[i];
        
        // Skip empty lines completely (no spacing output)
        if (!line.trim()) {
            continue;
        }

        // Deteksi awal items (garis pembatas)
        if (line.includes('=================') && !inItems) {
            output.push(line);
            inItems = true;
            continue;
        }

        // Jika sudah masuk bagian items
        if (inItems) {
            // Deteksi garis pembatas akhir
            if (line.includes('=================')) {
                output.push(line);
                inItems = false;
                continue;
            }

            // Proses line item jika mulai dengan nomor
            if (/^\d+\./.test(line.trim())) {
                output.push(line.trim());
                continue;
            }

            // Deteksi line dengan "=" untuk nilai (qty x harga = total)
            if (line.includes('=') && /x\s+[\d.]+\s*=/.test(line)) {
                // Bersihkan asterisk (*) dan format spacing
                let cleanLine = line
                    .replace(/\*/g, '')  // Hapus asterisk
                    .replace(/\s+/g, ' ') // Multiple spaces jadi single space
                    .trim();
                
                // Hanya output cleanLine, jangan tambah "=" lagi
                output.push(cleanLine);
                continue;
            }

            // Line lainnya
            if (line.trim()) {
                output.push(line.trim());
            }
            continue;
        }

        // Bagian header (sebelum items)
        if (!inItems) {
            // Jika ada URL, format khusus
            if (line.includes('http')) {
                output.push(line.trim());
            } else if (line.trim()) {
                output.push(line.trim());
            }
        }
    }

    return output.join('\n');
}

function tampilkanHasil(hasil) {
    hasilPesanan.textContent = hasil;
    
    // Hide input, show output
    inputSection.style.display = 'none';
    outputSection.style.display = 'block';
    
    // Scroll to result
    setTimeout(() => {
        outputSection.scrollIntoView({ behavior: 'smooth' });
    }, 100);
}

function tampilkanError(message) {
    alert(message);
}

function bersihkanForm() {
    inputPesanan.value = '';
    inputPesanan.focus();
}

function kembaliEdit() {
    inputSection.style.display = 'block';
    outputSection.style.display = 'none';
    inputPesanan.focus();
}

function updatePrinterSize() {
    const size = printerSize.value;
    document.documentElement.style.setProperty('--printer-width', size + 'mm');
    
    // Save preference ke localStorage
    localStorage.setItem('printerSize', size);
    
    // Update preview
    const pesananBox = hasilPesanan;
    pesananBox.style.width = size + 'mm';
    
    // Remove all printer classes
    pesananBox.classList.remove('printer-58', 'printer-78', 'printer-80');
    
    // Adjust font size dan line-height berdasarkan ukuran printer
    if (size === '58') {
        pesananBox.style.fontSize = '12px';
        pesananBox.style.lineHeight = '1.2';
        pesananBox.classList.add('printer-58');
    } else if (size === '78') {
        pesananBox.style.fontSize = '12px';
        pesananBox.style.lineHeight = '1.35';
        pesananBox.classList.add('printer-78');
    } else {
        pesananBox.style.fontSize = '12px';
        pesananBox.style.lineHeight = '1.5';
        pesananBox.classList.add('printer-80');
    }
}

function cetakPesanan() {
    const size = printerSize.value;
    if (!['58', '78', '80'].includes(size)) {
        tampilkanError('Pilih ukuran printer yang tersedia.');
        return;
    }

    const pageStyle = document.createElement('style');
    pageStyle.textContent = `@page { margin: 0; }
        @media print { body { width: ${size}mm; } }`;
    document.head.appendChild(pageStyle);
    window.addEventListener('afterprint', () => pageStyle.remove(), { once: true });
    window.print();
}

let kodeCetakLangsung = '';

async function cetakLangsung() {
    if (printerSize.value !== '58') {
        tampilkanError('Cetak langsung RP58 hanya untuk ukuran 58 mm.');
        return;
    }

    if (!kodeCetakLangsung) {
        const kode = prompt('Masukkan kode dari jendela Pembantu Cetak RP58:');
        if (kode === null) {
            return;
        }
        kodeCetakLangsung = kode.trim();
        if (!kodeCetakLangsung) {
            tampilkanError('Kode cetak tidak boleh kosong.');
            return;
        }
    }

    btnCetakLangsung.disabled = true;
    try {
        const response = await fetch('http://127.0.0.1:17458/print', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Print-Token': kodeCetakLangsung
            },
            body: JSON.stringify({ text: hasilPesanan.textContent })
        });
        const result = await response.json();
        if (!response.ok) {
            if (response.status === 401) {
                kodeCetakLangsung = '';
            }
            throw new Error(result.error || 'Pembantu cetak menolak permintaan.');
        }
        alert('Pesanan dikirim ke antrean RP58. Periksa hasil pada printer.');
    } catch (error) {
        tampilkanError('Cetak langsung gagal: ' + error.message +
            '\nPastikan Pembantu Cetak RP58 berjalan di komputer ini.');
    } finally {
        btnCetakLangsung.disabled = false;
    }
}

// Initialize - focus input saat page load dan restore printer size dari localStorage
window.addEventListener('load', () => {
    inputPesanan.focus();
    
    // Restore printer size dari localStorage
    const savedPrinterSize = localStorage.getItem('printerSize');
    if (savedPrinterSize) {
        printerSize.value = savedPrinterSize;
    }
    updatePrinterSize();
});

// PWA install prompt
let deferredPwaPrompt;
const btnInstallPwa = document.getElementById('btnInstallPwa');

window.addEventListener('beforeinstallprompt', (event) => {
    event.preventDefault();
    deferredPwaPrompt = event;
    if (btnInstallPwa) {
        btnInstallPwa.hidden = false;
    }
});

if (btnInstallPwa) {
    btnInstallPwa.addEventListener('click', async () => {
        if (!deferredPwaPrompt) {
            return;
        }

        deferredPwaPrompt.prompt();
        await deferredPwaPrompt.userChoice;
        deferredPwaPrompt = null;
        btnInstallPwa.hidden = true;
    });
}

window.addEventListener('appinstalled', () => {
    deferredPwaPrompt = null;
    if (btnInstallPwa) {
        btnInstallPwa.hidden = true;
    }
});

if ('serviceWorker' in navigator) {
    window.addEventListener('load', () => {
        navigator.serviceWorker.register('./service-worker.js');
    });
}
