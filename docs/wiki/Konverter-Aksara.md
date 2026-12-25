# Konverter aksara

`SundaConverter` mengubah tulisan Latin ke aksara Sunda (Unicode) dan sebaliknya.

```vb
Imports SundaNET.Aksara

Dim konverter As New SundaConverter()
Console.WriteLine(konverter.ToSunda("Hatur nuhun"))
Console.WriteLine(konverter.ToLatin("ᮠᮒᮥᮁ ᮔᮥᮠᮥᮔ᮪"))
Console.WriteLine(konverter.ToSunda("Taun 2026"))
```

```text
ᮠᮒᮥᮁ ᮔᮥᮠᮥᮔ᮪
hatur nuhun
ᮒᮅᮔ᮪ |᮲᮰᮲᮶|
```

- Aksara Sunda tidak punya huruf besar, jadi `ToLatin` selalu menghasilkan huruf kecil.
- Angka diapit garis tegak supaya tidak tertukar dengan huruf.
- Tanda baca, spasi, dan huruf lain yang tidak dikenal dibiarkan.

## Tiga macam e

| Latin | Contoh | Tanpa konsonan | Bersama *k* |
|---|---|---|---|
| é | *saré* | ᮆ | ᮊᮦ |
| e | *seger* | ᮈ | ᮊᮨ |
| eu | *peuyeum* | ᮉ | ᮊᮩ |

Kalau teksmu tidak menulis é, konverter menganggapnya e biasa. Untuk mencari ejaan yang benar, cari katanya di [kamus](Kamus) lalu pakai `DisplayText`.

## Satu kata, beberapa ejaan

*Karya* boleh ditulis KA-RYA atau KAR-YA. `ToSunda` memilih satu, `GetSpellings` memberi semuanya, dan `IsValidSpelling` menerima semuanya.

```vb
Imports SundaNET.Aksara

Dim konverter As New SundaConverter()
Console.WriteLine(String.Join("  ", konverter.GetSpellings("karya")))
Console.WriteLine(konverter.IsValidSpelling("karya", "ᮊᮁᮚ"))
```

```text
ᮊᮛᮡ  ᮊᮁᮚ
True
```

Ini terjadi pada tiga keadaan:

| Keadaan | Contoh |
|---|---|
| r, h, atau ng bertemu ya, ra, la | *karya*: ᮊᮛᮡ atau ᮊᮁᮚ |
| Suku kata berulang bertemu ya, ra, la | *ragrag*: ᮛᮌᮢᮌ᮪ atau ᮛᮌ᮪ᮛᮌ᮪ |
| Angka dengan pemisah | 150.000: \|᮱᮵᮰\|.\|᮰᮰᮰\| atau \|᮱᮵᮰.᮰᮰᮰\| |

Untuk memeriksa jawaban orang, pakai `IsValidSpelling`. Jumlah ejaan di `GetSpellings` bisa banyak sekali kalau teksnya panjang.

## Dari mana aturannya

`ToSunda` dan `ToLatin` memakai algoritma Dian Tresna Nugraha lewat [Konversi Aksara Sunda](https://github.com/aldirafa/Konversi-Aksara-Sunda), dan hasilnya dibuat sama persis. Ejaan tambahannya mengikuti [panduan Kairaga](https://www.kairaga.com/wp-content/uploads/2024/08/Panduan-Menulis-Aksara-Sunda.pdf), [modul ajar RBD 2025](https://repositori.kemendikdasmen.go.id/39117/), dan penutur.
