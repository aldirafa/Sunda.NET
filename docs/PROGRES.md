# Progres

Terakhir diperbarui: 25 Desember 2026

## 1. Data kamus

- [x] Ekstrak Kamus Indonesia-Sunda-Cerbon: 11.442 entri, 14.454 padanan
- [x] Salin Kamus Ukuran Sunda-Indonesia: 1.103 entri
- [ ] Periksa 176 + 14 entri bertanda `review`
- [x] Bersihkan `sundanese.csv`: 477 entri, 993 pasangan
- [x] Bersihkan Kaikki: 2.613 entri
- [x] Tebak é untuk 141 padanan NusaX (132 kata) di `Tools/DataPrep/koreksi_ejaan.csv`
- [x] Konfirmasi tebakan é ke penutur
- [x] *ngéwa* dan turunannya memakai é, dikonfirmasi penutur
- [x] Isi aksara 822 entri Wiktionary memakai konverter; 10 sengaja kosong
- [x] Koreksi penutur untuk e di Wiktionary (`Tools/DataPrep/koreksi_wiktionary.csv`)
- [ ] Pastikan e di *panglelekan*, *wera*, dan *tenggek*

## 2. Konverter aksara

- [x] Port algoritma acuan: `SundaNET.Aksara.SundaConverter`
- [x] Semua ejaan yang sah: `GetSpellings` dan `IsValidSpelling`
- [x] Project tes: `Tests`, jalankan dengan `dotnet test Tests/Tests.vbproj`

## 3. API kamus

- [x] Baca keempat sumber: `SundaNET.Kamus.SundaDictionary`
- [x] Sunda ↔ Indonesia: `SundaIndoDictionary`
- [x] Sunda ↔ Inggris: `SundaEnglishDictionary`

## 4. Cek dukungan aksara

- [x] Windows: DirectWrite dan GDI
- [x] macOS (Core Text) dan Linux (fontconfig) ditulis
- [x] Jalankan `Tools/CekDukungan` di Mac
- [ ] Jalankan tesnya di Mac
- [x] Coba di Linux (Ubuntu, lewat CI)

## 5–7

- [x] Tabel undak-usuk, 92 arti
- [x] Tabel undak-usuk dicek penutur
- [x] Penjelasan undak-usuk (4 topik) dan tata bahasa (12 topik), Indonesia dan Inggris
- [x] Contoh Sunda di penjelasan dicek penutur
- [x] Penjelasan serapan (6 topik), Indonesia dan Inggris
- [x] Contoh serapan dicek penutur
- [x] Latihan aksara
- [x] Kalimat latihan dari templat dicek penutur
- [ ] Aplikasi

## Fondasi

- [x] `RootNamespace` jadi `SundaNET`
- [x] `.gitignore`, termasuk semua PDF
- [x] `git init` dan commit pertama
- [x] File lisensi kode dan data
- [x] Izin Balai Bahasa, dikonfirmasi pemilik project

## Publikasi

- [x] Repo publik di GitHub
- [x] Dokumentasi XML untuk semua yang publik, dijaga tes
- [x] README (Indonesia dan Inggris), wiki, CONTRIBUTING, dan formulir laporan
- [x] Workflow CI, sinkron wiki, dan rilis ditulis
- [x] CI hijau di Windows dan Linux
- [ ] CI hijau di macOS
- [x] Trusted Publishing di nuget.org ([RILIS.md](RILIS.md))
- [x] Rilis 0.1.0

## Catatan

**25 Des 2026, rilis 0.1.0 tanpa CI macOS.** Runner macOS GitHub tidak kunjung mengambil antrean, jadi 0.1.0 dirilis setelah CI Windows dan Linux hijau. Tes di macOS belum pernah jalan; yang sudah dicoba di Mac baru `Tools/CekDukungan`.

**25 Des 2026, Linux.** Di runner Ubuntu dengan `fonts-noto-core` hasilnya `Supported`: fontconfig memakai Noto Sans Sundanese.

**25 Des 2026, macOS.** Di Mac pemilik project (macOS 27.3, Arm64) hasilnya `Supported`: Core Text memakai Noto Sans Sundanese untuk font sistem.

**25 Des 2026, aplikasi lain.** Dites di PC pengembang dengan font utama Segoe UI:

- Qt 6.11 menampilkan kotak-kotak di ketiga pilihan mesin fontnya (bawaan, GDI, DirectWrite), walaupun DirectWrite sendiri bisa. Telegram memakai Qt, tapi aplikasinya sendiri belum dites.
- Edge menampilkan aksaranya. Discord memakai Electron, yang mesinnya sama (Chromium), tapi aplikasinya sendiri belum dites.
- Semuanya tampil kalau font Sunda dipilih langsung.

**25 Des 2026, cek dukungan.** Di PC pengembang (Windows 11, Segoe UI) hasilnya `PartlySupported`: DirectWrite memakai Sans Serif Collection, GDI kotak-kotak. Tampilan asli di Edge dan WinForms sudah dibandingkan dan cocok.

**25 Des 2026, API kamus.** Setiap lema dan padanan di 15.635 entri dites bisa ditemukan lewat teksnya sendiri.

**25 Des 2026, konverter.** Hasilnya dibandingkan dengan menjalankan kode TypeScript aslinya.

- 58.743 teks (isi kamus, contoh kalimat, dan teks acak, dua arah) hasilnya sama persis. 3.013 di antaranya tersimpan di `Tests/Data/acuan.jsonl` dan dites setiap kali.
- Dari 1.782 ejaan aksara di data Wiktionary, 1.721 diterima konverter. 61 sisanya berbeda, kebanyakan karena *eu* dipecah jadi e+u atau pamaéh dipakai untuk h, r, ng.

**25 Des 2026, aturan e.** Sunda.NET memakai tiga e: e, é, dan eu.

- Menurut pemilik project, Balai Bahasa sempat menyatukan e supaya serapan Indonesia lebih gampang, kira-kira 2010–2018 (seingatnya), lalu kembali ke tiga e. Buku yang baru aman dipakai.
- Bukunya tetap membedakan é: dari 242 kata yang juga ada di kamus lain, 235 ejaannya sama. 7 yang beda bisa salah di sisi mana pun.
- Kalau penutur dan buku berbeda, ejaan penutur yang dipakai. Teks asli buku tetap disimpan.

**25 Des 2026, data sisa.** CSV dan Kaikki selesai dirapikan dengan `Tools/DataPrep/bersihkan_sumber.py`.

- Semua pasangan CSV dan semua teks arti Kaikki masih utuh setelah dirapikan. Yang dibuang hanya 2 pasangan dobel dan 1 makna kosong di *lawé*, beserta contoh kalimatnya.
- é di NusaX dipulihkan dari kamus lain: 178 padanan dapat ejaan, 141 sisanya ditebak Claude. Tebakan itu sudah dicek penutur semua. Diuji pada kata ber-é di Wiktionary, tebakannya cocok 117 dari 123.
- Dari ejaan aksara Wiktionary, 842 dibuang karena tidak terbaca balik jadi lemanya. Gantinya dibuat `Tools/IsiAksara`.

**25 Des 2026.** Dua kamus PDF selesai diekstrak.

- Kamus Indonesia-Sunda: jumlah tiap huruf di kolom Sunda sama persis antara PDF dan JSON (116.676 huruf). Lima halaman dicocokkan dengan gambar bukunya. Isi terjemahannya belum diperiksa penutur.
- Kamus Ukuran: hurufnya berupa gambar, jadi disalin Claude dengan membaca halamannya, lalu dibandingkan dengan OCR Windows. Dari 5.911 kata, 182 berbeda, dan setelah dilihat satu-satu tampak sebagai salah baca OCR.
