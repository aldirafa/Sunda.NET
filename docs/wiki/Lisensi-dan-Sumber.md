# Lisensi dan sumber

Kode dan data kamus punya ketentuan yang berbeda. Rinciannya ada di [LICENSE-DATA.md](https://github.com/aldirafa/Sunda.NET/blob/main/LICENSE-DATA.md); halaman ini ringkasannya, bukan nasihat hukum.

## Kode

[GPL-3.0-or-later](https://github.com/aldirafa/Sunda.NET/blob/main/LICENSE). Kamu bebas memakai dan mengubahnya. Kalau aplikasi yang memakainya kamu sebarkan, kode sumbernya juga harus tersedia dengan lisensi yang cocok dengan GPL.

## Data

| Sumber | Boleh dijual | Kewajiban |
|---|---|---|
| Kamus Indonesia-Sunda-Cerbon, Balai Bahasa Provinsi Jawa Barat | **Tidak** | Sebut sumbernya, jangan sebarkan PDF bukunya |
| Kamus Ukuran Sunda-Indonesia, Balai Bahasa Provinsi Jawa Barat | **Tidak** | Sebut sumbernya, jangan sebarkan PDF bukunya |
| NusaX | Ya | Sebut sumbernya, ubahannya memakai CC BY-SA |
| Wiktionary | Ya | Sebut sumbernya, ubahannya memakai CC BY-SA |

Tiap hasil pencarian membawa `Source` berisi nama, lisensi, dan tautan sumbernya. Tampilkan namanya bersama isinya.

## Aplikasi berbayar

Dua kamus Balai Bahasa tidak boleh ikut di aplikasi yang dijual. Tambahkan ini di file project-mu supaya keduanya tidak disalin:

```xml
<PropertyGroup>
  <SundaNetIncludeBalaiBahasa>false</SundaNetIncludeBalaiBahasa>
</PropertyGroup>
```

Lalu sebutkan sumber yang tersisa, dan berikan kamus itu ke kelas lain yang membutuhkannya:

```vb
Imports SundaNET.Aksara
Imports SundaNET.Kamus

Dim kamus As New SundaDictionary({DictionarySource.NusaX, DictionarySource.Wiktionary})
Dim latihan As New AksaraPractice(kamus)
```

`New SundaDictionary()` dan `SundaIndoDictionary` akan error, karena filenya memang tidak ada. Ketentuan GPL untuk kodenya tetap berlaku.
