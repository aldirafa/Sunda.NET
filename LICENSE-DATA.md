# Lisensi data

Kode Sunda.NET berlisensi [GPL-3.0-or-later](LICENSE). **Data kamus tidak ikut lisensi itu.** Tiap file punya ketentuannya sendiri dan sengaja tidak digabung.

| File | Sumber | Ketentuan |
|---|---|---|
| `kamus-indonesia-sunda.json` | *Kamus Indonesia-Sunda-Cerbon*, Balai Bahasa Provinsi Jawa Barat, 2022 ([sumber](https://repositori.kemendikdasmen.go.id/34665/)) | Hak cipta Balai Bahasa, lihat di bawah |
| `kamus-ukuran-sunda-indonesia.json` | *Kamus Ukuran Sunda-Indonesia*, Balai Bahasa Provinsi Jawa Barat, 2022 ([sumber](https://repositori.kemendikdasmen.go.id/34569/)) | Hak cipta Balai Bahasa, lihat di bawah |
| `nusax-indonesia-sunda.json`, `sundanese.csv` | [NusaX](https://github.com/IndoNLP/nusax) | CC BY-SA |
| `wiktionary-sunda-inggris.json`, `kaikki.org-dictionary-Sundanese.jsonl` | Para penulis [Wiktionary](https://en.wiktionary.org/), diambil lewat [Kaikki](https://kaikki.org/dictionary/Sundanese/index.html) | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |

## Dua kamus Balai Bahasa

Dipakai dengan izin yang diterima pemilik project:

- Karya turunan yang ditulis sendiri boleh dikomersialkan.
- Isi kamus tidak boleh disalin mentah lalu dijual, atau diakui sebagai karya sendiri. Dua file JSON di atas isinya hampir sama dengan bukunya, jadi **termasuk salinan mentah dan tidak untuk dijual**, juga sebagai bagian dari aplikasi berbayar.
- PDF bukunya tidak boleh disebarkan. Unduh langsung dari tautan sumbernya.

## NusaX dan Wiktionary

Boleh dipakai dan diubah, termasuk untuk komersial, asalkan sumbernya disebut dan hasil ubahannya memakai lisensi yang sama.

Yang diubah Sunda.NET: formatnya disamakan, pasangan dobel dan makna kosong dibuang, é dipulihkan atau dibetulkan bersama penutur, arti dipisah per padanan, dan aksara yang rusak atau kosong diganti hasil konverter.

## File lain yang memuat isi kamus

- `Tests/Data/acuan.jsonl` memuat potongan dari keempat kamus.
- `Tools/DataPrep/koreksi_ejaan.csv` dan `koreksi_wiktionary.csv` memuat kata dan arti dari sumber di atas.

Untuk bagian yang disalin dari kamus, ketentuan sumbernya tetap berlaku.
