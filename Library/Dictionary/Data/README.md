# Data kamus

| File | Sumber | Arah | Entri |
|---|---|---|---|
| `kamus-indonesia-sunda.json` | *Kamus Indonesia-Sunda-Cerbon*, Balai Bahasa Provinsi Jawa Barat, 2022 ([sumber](https://repositori.kemendikdasmen.go.id/34665/)) | Indonesia → Sunda | 11.442 |
| `kamus-ukuran-sunda-indonesia.json` | *Kamus Ukuran Sunda-Indonesia*, Balai Bahasa Provinsi Jawa Barat, 2022 ([sumber](https://repositori.kemendikdasmen.go.id/34569/)) | Sunda → Indonesia | 1.103 |
| `nusax-indonesia-sunda.json` | [NusaX](https://github.com/IndoNLP/nusax/blob/main/datasets/lexicon/sundanese.csv) | Indonesia → Sunda | 477 |
| `wiktionary-sunda-inggris.json` | Wiktionary lewat [Kaikki](https://kaikki.org/dictionary/Sundanese/index.html) | Sunda → Inggris | 2.613 |

Dua kamus Balai Bahasa tidak untuk dijual; NusaX dan Wiktionary berlisensi CC BY-SA. Ketentuannya ada di [LICENSE-DATA.md](../../../LICENSE-DATA.md). Kolom Cerbon sengaja tidak diambil.

## Bentuk entri

| Field | Isi |
|---|---|
| `id` | Nomor tetap per file |
| `headword`, `forms` | Lema, dan bentuk lain yang tercetak bersamanya |
| `type` | Hanya di kamus Balai Bahasa: `lemma`, `derived` (kata turunan), `compound` (gabungan kata) |
| `parent` | Lema induk |
| `homonym` | Nomor homonim |
| `pos` | `n`, `v`, `a`, `adv`, `num`, `p`, `pron`, `peribahasa`, atau `null` |
| `labels` | Label lain di buku, misalnya `cak`, `Isl`, `kl` |
| `senses[].terms[]` | Padanan per makna: `text`, `note`, `register`, `figurative` |
| `page` | Halaman tercetak di buku |
| `review` | Alasan entri perlu dicek |

`register` berisi `lemes`, `loma`, atau `kasar`. Di kamus Balai Bahasa letaknya di tiap padanan, di Wiktionary di tiap makna. Di buku tidak selalu jelas apakah label itu berlaku juga untuk kata sesudahnya, jadi kata sesudahnya diberi `registerUncertain`.

### Khusus Kamus Ukuran

- `pronunciation` adalah lafal seperti tercetak: `ê` = e pepet, `ĕ` = eu.
- `spelling` adalah ejaan dengan é, dibutuhkan konverter aksara. Kalau ada `spellingInferred`, buku tidak mencantumkan lafalnya dan é hanya ditebak dari kebiasaan buku itu. *Rébu* mengikuti penutur, walaupun lafal di bukunya *rêbu*.
- `reviewNote` menjelaskan isi yang janggal di bukunya sendiri. Datanya tidak diubah.
- Dua entri yang tercetak dobel persis (*pancawarna*, *tiluan*) disimpan satu kali.

### Ejaan yang dibetulkan penutur

Di `kamus-indonesia-sunda.json`, padanan bisa punya `spelling` kalau e di bukunya dibetulkan penutur, misalnya *ngewa* → *ngéwa*. `text` tetap sesuai buku. Koreksinya diambil dari `koreksi_ejaan.csv`, jadi jalankan `bersihkan_sumber.py` lagi setiap kali kamus ini diekstrak ulang dari PDF.

### Khusus NusaX

Sumbernya tidak menulis é. `text` adalah ejaan asli, `spelling` ejaan yang sudah dipulihkan dari kamus lain atau dibetulkan penutur. Hurufnya bisa beda dari `text`, misalnya *ecreug* → *eucreug*. `spellingInferred` berarti é diambil dari kata dasarnya, dan `spellingGuessed` berarti tebakan Claude yang belum dikonfirmasi. Tebakannya ada di `Tools/DataPrep/koreksi_ejaan.csv`: betulkan kolom `ejaan`, isi `status` dengan `benar`, lalu jalankan ulang skripnya. Pakai `spelling` untuk konverter aksara.

### Khusus Wiktionary

- `aksara` dari Wiktionary hanya disimpan kalau terbaca balik jadi lemanya. Kalau ada `aksaraGenerated`, aksaranya hasil konverter. Koreksi penutur untuk ejaan, bentuk lain, dan labelnya ada di `Tools/DataPrep/koreksi_wiktionary.csv`. Aksara dibiarkan kosong kalau é di lemanya diduga hilang, misalnya *mega* (seharusnya *méga*). Label sumbernya `cohag` disimpan sebagai `kasar`.
- `posDetail` adalah kelas kata asli kalau `pos` terlalu umum atau kosong.
- `spelling` ada kalau lemanya memakai ejaan lama atau é-nya hanya terlihat di aksara. `spellingCandidate` adalah usulan dari kamus lain, belum dipastikan.
- Arti dipisah di titik koma, dan di koma kalau semua bagiannya pendek. `group` adalah arti umum yang menaungi beberapa makna.
- Makna bisa punya `labels`, `registerNote`, `examples`, `synonyms`, `antonyms`, dan `refersTo` (rujukan ke ejaan lain).
- Entri bisa punya `ipa`, `etymology`, `active`, `passive`, `plural`, `imperative`, `derived`, dan `related`.

### Arti `review`

| Nilai | Arti |
|---|---|
| `tanpa-kelas-kata` | Kelas kata tidak tercetak |
| `urutan-abjad` | Lema melompati urutan abjad, mungkin sebenarnya kata turunan |
| `ragam-setelah-label` | Ada `registerUncertain` |
| `koma` | Koma mungkin pemisah padanan |
| `lema-janggal`, `teks-janggal` | Ada kurung, tanda aneh, atau teks terpotong |
| `kelas-m` | Tercetak `m`, dianggap salah cetak dari `n` |
| `lafal-tak-cocok` | Lafal tidak sama dengan lema |
| `janggal-di-buku` | Lihat `reviewNote` |
| `é-ditebak` | Ada `spellingGuessed` |
| `é-beda-dengan-kamus-lain` | Lihat `spellingCandidate` |
| `aksara-rusak` | Semua ejaan aksara di sumber tidak sah, jadi diganti hasil konverter atau dikosongkan |
| `é-belum-dicek` | Aksaranya hasil konverter, dan belum ada kamus lain atau lafal yang memastikan e di lemanya |
| `aksara-tak-baku` | Memakai pamaéh padahal ada panyecek, panglayar, atau pangwisad |
| `tanpa-arti` | Sumber tidak memberi arti |

## Membuat ulang

`kamus-indonesia-sunda.json` dibuat oleh `Tools/DataPrep/kamus_indonesia_sunda.py` (Python dan Ghostscript). Menjalankannya lagi menimpa koreksi manual, jadi perbaikan sebaiknya lewat skrip. Dua file NusaX dan Wiktionary dibuat oleh `bersihkan_sumber.py`, yang memakai dua kamus Balai Bahasa sebagai pembanding é. Setelah `bersihkan_sumber.py`, selalu jalankan `dotnet run --project Tools/IsiAksara -- Library/Dictionary/Data/wiktionary-sunda-inggris.json` untuk mengisi lagi aksara hasil konverter. Kamus Ukuran disalin manual, jadi koreksinya langsung di JSON.
