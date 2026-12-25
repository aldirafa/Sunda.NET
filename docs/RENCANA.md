# Rencana Sunda.NET

Library VB.NET serba-Sunda: aksara, kamus, tata bahasa, undak-usuk, serapan, dan cek dukungan komputer. Aplikasinya menyusul di project terpisah.

Status pengerjaan ada di [PROGRES.md](PROGRES.md).

## Urutan kerja

1. **Data kamus.** Ekstrak PDF, lalu bersihkan CSV dan Kaikki ke format yang sama.
2. **Konverter aksara.** Port algoritma acuan, plus tes.
3. **API kamus.** Sunda ↔ Indonesia dan Sunda ↔ Inggris.
4. **Cek dukungan aksara.**
5. **Tata bahasa, undak-usuk, serapan.** Penjelasan ditulis sendiri dengan buku sebagai rujukan.
6. **Latihan aksara.** Butuh konverter dan kamus.
7. **Aplikasi.**

## Susunan

| Bagian | Isi |
|---|---|
| `Library` (namespace `SundaNET`) | `Aksara`, `Kamus`, `Gramatika`, `UndakUsuk`, `Serapan` |
| `Tools/DataPrep` | Skrip pengolah data, tidak ikut dirilis |
| `Tools/IsiAksara` | Pengisi aksara yang kosong di data Wiktionary, tidak ikut dirilis |
| `Tests` | Tes MSTest |
| Aplikasi | Belum dibuat |

## Keputusan

- **Format data:** JSON, dibaca dengan `System.Text.Json`.
- **Penggabungan sumber:** formatnya sama, filenya tetap terpisah per sumber. API yang menggabungkan hasil pencarian, dan tiap hasil menyebut asalnya.
- **Sunda ↔ Inggris:** arah Inggris → Sunda memakai indeks balik dari definisi. Hasilnya pencarian, bukan terjemahan satu-satu.
- **Kalimat latihan:** templat kalimat dan contoh dari Kaikki, tanpa AI.
- **Buku tata bahasa:** jadi rujukan, teksnya tidak disalin otomatis karena banyak salah OCR.
- **PDF:** tidak pernah masuk repo.

### API kamus

```vb
Dim kamus As New SundaIndoDictionary()
For Each hasil In kamus.SearchIndonesian("tidur")
    Console.WriteLine($"{String.Join(", ", hasil.Translations)} ({hasil.Source})")
Next
```

- `SundaDictionary` memuat semua sumber atau sebagian. `SundaIndoDictionary` dan `SundaEnglishDictionary` adalah versi siap pakainya.
- Memuat data butuh sekitar satu detik, jadi satu objek dipakai terus.
- Kata Sunda boleh dicari tanpa é atau dengan aksara Sunda. Yang ejaannya persis muncul lebih dulu.
- `MatchKind` menunjukkan seberapa cocok hasilnya: persis, beda é saja, bentuk lain, rujukan, atau hanya bagian dari teks.
- Tiap entri muncul paling banyak satu kali. Hasil dari sumber berbeda tidak digabung.
- File JSON disalin ke `Data/Kamus` di sebelah aplikasi, tidak ditanam di DLL, karena lisensinya berbeda dari kode.
- Indonesia ↔ Inggris belum ada, karena tidak ada sumber yang langsung.

### Konverter: satu kata bisa punya lebih dari satu ejaan

*Karya* boleh ditulis ᮊᮛᮡ (KA-RYA) atau ᮊᮁᮚ (KAR-YA). Keduanya benar. Akibatnya:

- `ToSunda` mengikuti algoritma acuan persis, yang kebetulan memilih bentuk lebih ringkas.
- `GetSpellings` mengembalikan semua ejaan yang sah.
- Pemeriksa latihan memakai `IsValidSpelling`, yang menerima semua ejaan itu.

Ejaan lebih dari satu muncul di tiga keadaan:

| Keadaan | Contoh | Bawaan | Juga benar | Dasar |
|---|---|---|---|---|
| r, h, atau ng bertemu ya, ra, la | karya | ᮊᮛᮡ | ᮊᮁᮚ | Penjelasan pemilik project |
| Suku kata berulang bertemu ya, ra, la | ragrag | ᮛᮌᮢᮌ᮪ | ᮛᮌ᮪ᮛᮌ᮪ | Panduan Kairaga dan pemilik project |
| Angka dengan pemisah | 150.000 | \|᮱᮵᮰\|.\|᮰᮰᮰\| | \|᮱᮵᮰.᮰᮰᮰\| | Panduan Kairaga |

Selain itu ejaannya satu. Modul RBD 2025 melarang pamaéh menggantikan sisipan, jadi *putra* tidak boleh ditulis ᮕᮥᮒ᮪ᮛ.

### Cek dukungan aksara

Yang dicek: apakah teks Sunda tetap tampil di UI yang memakai **font sistem**, bukan sekadar apakah ada font Sunda yang terpasang. Font sistem biasanya tidak punya glyph Sunda, jadi yang menentukan adalah *font fallback*, yaitu font pengganti yang dipilih OS atau aplikasi.

Hasil yang direncanakan:

| Hasil | Arti |
|---|---|
| Tampil langsung | Font sistem atau fallback-nya punya glyph Sunda |
| Perlu font khusus | Font Sunda terpasang, tapi fallback tidak memilihnya |
| Kotak-kotak | Tidak ada font Sunda sama sekali |

Calon API per OS, belum diuji: DirectWrite dan GDI di Windows, Core Text di macOS, fontconfig di Linux. GDI dan DirectWrite dicek terpisah karena hasilnya bisa beda di PC yang sama.

Batasnya: beberapa aplikasi memilih font pengganti sendiri. Library bisa menjawab untuk OS dan aplikasi pemakainya, tapi tidak bisa menjamin Telegram atau Discord ikut tampil.

## Lisensi

| Bagian | Sumber | Ketentuan |
|---|---|---|
| Kode | Konverter acuan GPL-3.0 | GPL-3.0 |
| `sundanese.csv` | NusaX | CC BY-SA |
| Kaikki JSONL | Wiktionary | CC BY-SA |
| Dua kamus Balai Bahasa | Izin langsung | Lihat di bawah |

Izin Balai Bahasa, menurut pemilik project: karya turunan yang ditulis sendiri boleh komersial, salinan mentah tidak boleh dijual, dan PDF tidak boleh disebarkan.

JSON hasil ekstraksi isinya hampir sama dengan buku, jadi **diperlakukan sebagai salinan mentah: tidak untuk dijual**. Karena itu data ini tidak boleh dicampur ke file CC BY-SA atau dianggap ikut GPL. Sebelum rilis perlu file lisensi data tersendiri, dan sebaiknya izinnya ada secara tertulis.
