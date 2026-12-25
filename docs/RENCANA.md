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
| `Tools/CekDukungan` | Pencetak hasil cek dukungan, tidak ikut dirilis |
| `Tools/CekContoh` | Menjalankan contoh kode di README dan wiki dengan paket NuGet |
| `Tests` | Tes MSTest |
| `docs/wiki` | Isi wiki, disalin ke GitHub oleh `wiki.yml` |
| Aplikasi | Belum dibuat |

## Keputusan

- **Format data:** JSON, dibaca dengan `System.Text.Json`.
- **Penggabungan sumber:** formatnya sama, filenya tetap terpisah per sumber. API yang menggabungkan hasil pencarian, dan tiap hasil menyebut asalnya.
- **Sunda ↔ Inggris:** arah Inggris → Sunda memakai indeks balik dari definisi. Hasilnya pencarian, bukan terjemahan satu-satu.
- **Kalimat latihan:** templat kalimat dan contoh dari Kaikki, tanpa AI.
- **Buku tata bahasa:** jadi rujukan, teksnya tidak disalin otomatis karena banyak salah OCR.
- **PDF:** tidak pernah masuk repo.
- **Target library:** .NET 10, versi LTS. Aplikasi .NET 11 tetap bisa memakainya. Tes dijalankan di keduanya.
- **Paket NuGet:** satu paket, `Sunda.NET`. Kamusnya ikut sebagai file dan disalin ke aplikasi oleh `Library/buildTransitive/Sunda.NET.targets`. Dua kamus Balai Bahasa bisa ditinggal dengan `SundaNetIncludeBalaiBahasa`.
- **Rilis:** lihat [RILIS.md](RILIS.md).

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

### Latihan aksara

```vb
Dim latihan As New AksaraPractice()
Dim soal = latihan.CreateWordQuestion(QuestionKind.WriteAksara)
Console.WriteLine($"{soal.Prompt} ({soal.Meaning})")
Dim hasil = soal.Check(jawaban)   ' hasil.IsCorrect, hasil.CorrectAnswer, hasil.MissedWords
```

- Lima jenis soal: tulis aksara, tulis Latin, pilihan ganda dua arah, dan benar/salah.
- Kata yang é-nya belum pasti tidak dipakai supaya tidak mengajarkan ejaan salah. Kata kasar dan jorok juga tidak.
- Kalimat diambil dari contoh Wiktionary dan templat buatan sendiri (`SentenceTemplates.vb`).

### Undak-usuk

`UndakUsukDictionary` membaca `Library/UndakUsuk/undak-usuk.csv`, tabel yang ditulis sendiri untuk project ini. Tingkatnya empat: kasar, loma, lemes keur sorangan, dan lemes keur batur. Pembedaan lemes itu tidak ada di data kamus. Semua barisnya sudah dicek penutur; baris baru diisi `ya` di kolom `dicek` setelah diperiksa.

### Penjelasan tata bahasa, undak-usuk, dan serapan

```vb
Dim gramatika As New SundaGrammar()
Dim penjelasan = gramatika.Explain(GrammarTopic.Verbs, ExplanationLanguage.Indonesian)
Console.WriteLine(penjelasan.ToPlainText())   ' atau ToMarkdown()

UndakUsukGuide.Explain(UndakUsukTopic.ChoosingWords, ExplanationLanguage.English)

Dim serapan As New SundaLoanwords()
serapan.Explain(LoanwordTopic.Origins, ExplanationLanguage.Indonesian)
```

- Teksnya ditulis sendiri dalam bahasa Indonesia dan Inggris, di folder `Explanations` masing-masing (`Library/Grammar`, `Library/UndakUsuk`, `Library/Loanwords`). Satu file Markdown per topik, dan teks Sunda selalu miring.
- Rujukan utamanya *Tata Bahasa Acuan Bahasa Sunda* dan *Undak-usuk dan Dampaknya dalam Perilaku Berbahasa Sunda*. Untuk serapan: Nurlatifah dkk. (2017) dan Nurwansah. Kalimatnya tidak disalin.
- Topik kelas kata mendapat contoh acak dari kamus setiap kali dipanggil, dengan nama sumbernya. Saringannya sama dengan latihan aksara (`TeachingTexts`).
- Topik asal serapan mendapat contoh acak dari etimologi Wiktionary, sebisa mungkin dari bahasa yang berbeda-beda. Yang asalnya masih "mungkin" tidak dipakai.
- Tes memastikan kedua bahasa punya contoh Sunda yang sama dan ejaan é-nya cocok dengan kamus.

### Cek dukungan aksara

Yang dicek: apakah teks Sunda tetap tampil di UI yang memakai **font sistem**, bukan sekadar apakah ada font Sunda yang terpasang. Font sistem biasanya tidak punya glyph Sunda, jadi yang menentukan adalah *font fallback*, yaitu font pengganti yang dipilih OS atau aplikasi.

`SundaSupportCheck.Check()` mengembalikan salah satu dari:

| Hasil | Arti |
|---|---|
| `Supported` | Tampil langsung |
| `PartlySupported` | Tampil di sebagian mesin teks, kotak-kotak di yang lain |
| `NeedsExplicitFont` | Font Sunda terpasang, tapi aplikasi harus memilihnya sendiri |
| `NotSupported` | Kotak-kotak, tidak ada font Sunda |
| `Unknown` | OS ini belum bisa dicek |

Di Windows ada dua mesin teks yang dicek terpisah:

- **DirectWrite** (aplikasi modern, Edge): ditanya langsung font apa yang akan dipakai.
- **GDI** (WinForms, aplikasi lama): tidak bisa ditanya, jadi hurufnya digambar lalu dibandingkan. Huruf yang tidak ada gambarnya sama semua.

Di macOS yang ditanya Core Text, di Linux fontconfig. Yang macOS sudah dicoba di Mac asli, yang Linux belum. `Tools/CekDukungan` mencetak hasilnya untuk dicoba di komputer lain.

Batasnya: beberapa aplikasi memilih font pengganti sendiri. Di PC pengembang, WPF dan Qt menampilkan kotak walaupun DirectWrite tidak. Aplikasi WPF, WinForms, dan Qt sebaiknya memakai salah satu `InstalledFonts` atau menyertakan font sendiri.

## Lisensi

Kode: GPL-3.0-or-later, mengikuti konverter acuannya ([LICENSE](../LICENSE)). Data punya ketentuan sendiri per sumber ([LICENSE-DATA.md](../LICENSE-DATA.md)).

Izin Balai Bahasa untuk menyebarkan JSON hasil ekstraksinya sudah dikonfirmasi pemilik project.
