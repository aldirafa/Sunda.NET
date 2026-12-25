# Kamus

| Kelas | Arah | Sumber |
|---|---|---|
| `SundaIndoDictionary` | Sunda ⇄ Indonesia | Dua kamus Balai Bahasa dan NusaX |
| `SundaEnglishDictionary` | Sunda ⇄ Inggris | Wiktionary |
| `SundaDictionary` | Semuanya | Semua, atau yang kamu pilih |

```vb
Imports SundaNET.Kamus

Dim kamus As New SundaIndoDictionary()
Dim hasil = kamus.SearchSundanese("saré")(0)
Console.WriteLine($"{hasil.MatchedText}: {String.Join(", ", hasil.Translations)}")
Console.WriteLine($"Sumber: {hasil.Source.Name}")
```

```text
saré: tidur
Sumber: Kamus Indonesia-Sunda-Cerbon
```

Kata Sunda boleh dicari tanpa é (`sare`) atau dengan aksaranya (`ᮞᮛᮦ`).

## Seberapa cocok hasilnya

Hasil terbaik muncul lebih dulu. `Kind` menjelaskan kenapa sebuah entri ikut muncul:

| `MatchKind` | Artinya |
|---|---|
| `Exact` | Teksnya sama |
| `AccentInsensitive` | Sama kalau é dan e tidak dibedakan |
| `Form` | Bentuk lain dari katanya, atau salah tulis di sumbernya |
| `Reference` | Kata yang dirujuk oleh entri yang cocok |
| `WithinText` | Yang dicari hanya bagian dari teks yang lebih panjang |

Pencarian kata umum bisa memberi banyak hasil `WithinText`. Untuk menampilkan padanannya saja, saring dulu:

```vb
Imports SundaNET.Kamus

Dim kamus As New SundaIndoDictionary()
Dim padanan = kamus.SearchIndonesian("rumah").
    Where(Function(h) h.Kind = MatchKind.Exact).
    SelectMany(Function(h) h.Translations).Distinct()
Console.WriteLine(String.Join(", ", padanan))
```

```text
imah
```

## Isi entri yang lengkap

`hasil.Entry` memuat semua yang ada di sumbernya: kelas kata, makna, tingkat bahasa, contoh kalimat, asal kata, dan lainnya. Tidak semua sumber punya semuanya. Bagian yang tidak ada berisi daftar kosong atau `Nothing`.

```vb
Imports SundaNET.Kamus

Dim kamus As New SundaEnglishDictionary()
Dim entri = kamus.SearchSundanese("jandéla")(0).Entry
Console.WriteLine($"{entri.DisplayText} ({entri.PartOfSpeech}) {String.Join(", ", entri.Aksara)}")
Console.WriteLine(entri.Etymology)
```

```text
jandéla (n) ᮏᮔ᮪ᮓᮦᮜ
From Portuguese janela.
```

Pakai `DisplayText`, bukan `Headword` atau `Text`, untuk teks yang ditampilkan atau diberikan ke [konverter](Konverter-Aksara). Isinya ejaan yang é-nya sudah dibetulkan.

## Sunda ⇄ Inggris

Wiktionary hanya menjelaskan kata Sunda dalam bahasa Inggris. `SearchEnglish` mencari di penjelasan itu, jadi hanya hasil `Exact` yang mendekati terjemahan. Indonesia ⇄ Inggris belum ada.

## Memilih sumber

```vb
Imports SundaNET.Kamus

Dim kamus As New SundaDictionary({DictionarySource.NusaX, DictionarySource.Wiktionary})
Console.WriteLine($"{kamus.Entries.Count} entri")
```

```text
3090 entri
```

Ini berguna untuk [aplikasi berbayar](Lisensi-dan-Sumber#aplikasi-berbayar).

## Seberapa bisa dipercaya

- Isi dua kamus Balai Bahasa diambil dari bukunya. Hurufnya sudah dicocokkan, tapi terjemahannya belum diperiksa penutur satu-satu.
- Entri yang mungkin bermasalah punya alasan di `Entry.Review`.
- Ejaan yang dibetulkan penutur ada di `Spelling`. Teks aslinya tetap ada.
