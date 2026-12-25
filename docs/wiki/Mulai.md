# Mulai

## Pasang

Butuh .NET 10 atau yang lebih baru. Di folder project-mu, jalankan:

```
dotnet add package Sunda.NET
```

Di Visual Studio: klik kanan project, pilih **Manage NuGet Packages**, lalu cari `Sunda.NET`.

## Program pertama

```vb
Imports SundaNET.Aksara
Imports SundaNET.Kamus

Dim konverter As New SundaConverter()
Dim kamus As New SundaIndoDictionary()

For Each hasil In kamus.SearchIndonesian("rumah").Take(1)
    For Each kata In hasil.Translations
        Console.WriteLine($"{kata} = {konverter.ToSunda(kata)}")
    Next
Next
```

```text
imah = ᮄᮙᮂ
```

Aksaranya muncul sebagai kotak-kotak? Terminal dan banyak aplikasi tidak punya font Sunda. Lihat [Cek dukungan aksara](Cek-Dukungan-Aksara).

## Yang perlu diketahui

- **Tulis é kalau memang é.** *Saré* dan *sare* jadi aksara yang berbeda. Pencarian kamus tidak mempermasalahkannya, tapi konverter iya.
- **Buat objek kamus sekali saja.** Memuat datanya butuh sekitar satu detik. `AksaraPractice`, `SundaGrammar`, dan `SundaLoanwords` juga memakai kamus, jadi berikan objek yang sama ke semuanya.
- **Kamus boleh dipakai dari beberapa thread sekaligus**, begitu juga `SundaConverter`. `AksaraPractice`, `SundaGrammar`, dan `SundaLoanwords` tidak.

```vb
Imports SundaNET.Aksara
Imports SundaNET.Gramatika
Imports SundaNET.Kamus

Dim kamus As New SundaDictionary()      ' memuat semua sumber
Dim latihan As New AksaraPractice(kamus)
Dim gramatika As New SundaGrammar(kamus)
```

## File yang ikut ke aplikasimu

Data kamus disalin ke folder `Data/Kamus` di sebelah aplikasimu, juga waktu `dotnet publish`. Sertakan folder itu kalau aplikasinya dibagikan. Totalnya kira-kira 3 MB.

Kalau filenya disimpan di tempat lain, sebutkan foldernya: `New SundaIndoDictionary("C:\Data\Kamus")`.

Di Android, iOS, dan Blazor WebAssembly, file seperti itu tidak bisa dibuka dari sebelah aplikasi, jadi kamus belum bisa langsung dipakai. Konverter, tabel undak-usuk, dan penjelasan undak-usuk tidak butuh file. Sunda.NET belum dites di sana.

## Paket dari GitHub Packages

Paket yang sama juga ada di GitHub Packages, tapi GitHub selalu minta login untuk mengunduhnya. Lebih gampang lewat nuget.org seperti di atas.
