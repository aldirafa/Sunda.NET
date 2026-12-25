<p align="center">
  <img src="./assets/readme/hero.svg" width="100%" alt="Sunda.NET, serba-Sunda untuk .NET. Contohnya kata 'tidur': aksaranya ᮞᮛᮦ, bahasa akrabnya saré, halusnya mondok untuk diri sendiri dan kulem untuk orang lain.">
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Sunda.NET"><img src="https://img.shields.io/nuget/vpre/Sunda.NET?label=NuGet&color=0F4C3A" alt="Versi di NuGet"></a>
  <a href="https://github.com/aldirafa/Sunda.NET/actions/workflows/ci.yml"><img src="https://github.com/aldirafa/Sunda.NET/actions/workflows/ci.yml/badge.svg" alt="Status CI"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/kode-GPL--3.0--or--later-0F4C3A" alt="Lisensi kode: GPL-3.0-or-later"></a>
</p>

<p align="center">
  <a href="https://github.com/aldirafa/Sunda.NET/wiki">Wiki</a> · <a href="#pasang">Pasang</a> · <a href="#contoh">Contoh</a> · <a href="#lisensi">Lisensi</a> · <a href="README.en.md">English</a>
</p>

**Sunda.NET** adalah library .NET untuk aksara, kosakata, dan tata bahasa Sunda. Semuanya jalan offline, dan bisa dipakai dari VB.NET, C#, atau F#.

| Bagian | Gunanya |
|---|---|
| [Aksara](https://github.com/aldirafa/Sunda.NET/wiki/Konverter-Aksara) | Latin ⇄ aksara Sunda, termasuk kata yang ejaannya boleh lebih dari satu |
| [Kamus](https://github.com/aldirafa/Sunda.NET/wiki/Kamus) | Sunda ⇄ Indonesia dan Sunda ⇄ Inggris, 15.635 entri dari empat sumber |
| [Undak-usuk](https://github.com/aldirafa/Sunda.NET/wiki/Undak-Usuk) | Padanan kasar, loma, dan lemes untuk 92 arti yang sering dipakai |
| [Tata bahasa dan serapan](https://github.com/aldirafa/Sunda.NET/wiki/Tata-Bahasa-dan-Serapan) | Penjelasan singkat dalam bahasa Indonesia dan Inggris |
| [Latihan aksara](https://github.com/aldirafa/Sunda.NET/wiki/Latihan-Aksara) | Soal acak beserta pemeriksa jawabannya |
| [Cek dukungan](https://github.com/aldirafa/Sunda.NET/wiki/Cek-Dukungan-Aksara) | Apakah aksara Sunda tampil di komputer ini, atau cuma kotak-kotak |

## Pasang

Butuh .NET 10 atau yang lebih baru.

```
dotnet add package Sunda.NET
```

## Contoh

### Mengubah Latin ke aksara

```vb
Imports SundaNET.Aksara

Dim konverter As New SundaConverter()
Console.WriteLine(konverter.ToSunda("Wilujeng sumping di Bandung"))
Console.WriteLine(konverter.ToLatin("ᮞᮛᮦ"))
```

```text
ᮝᮤᮜᮥᮏᮨᮀ ᮞᮥᮙ᮪ᮕᮤᮀ ᮓᮤ ᮘᮔ᮪ᮓᮥᮀ
saré
```

> [!IMPORTANT]
> Bahasa Sunda membedakan **é**, **e**, dan **eu**. Tulis *é* pada kata seperti *saré*, karena konverter tidak bisa menebaknya.

### Mencari di kamus

```vb
Imports SundaNET.Kamus

Dim kamus As New SundaIndoDictionary()
Dim hasil = kamus.SearchIndonesian("tidur")(0)
Console.WriteLine($"{String.Join(", ", hasil.Translations)} ({hasil.Source})")
```

```text
kulem, saré, bobo (Kamus Indonesia-Sunda-Cerbon)
```

Mencari kata Sunda boleh tanpa é, atau langsung dengan aksaranya.

### Memilih tingkat bahasa

```vb
Imports SundaNET.UndakUsuk

Dim tidur = New UndakUsukDictionary().FindIndonesian("tidur")(0)
Console.WriteLine($"Akrab       : {String.Join(", ", tidur.GetWords(SpeechLevel.Loma))}")
Console.WriteLine($"Diri sendiri: {String.Join(", ", tidur.GetWords(SpeechLevel.LemesForSelf))}")
Console.WriteLine($"Orang lain  : {String.Join(", ", tidur.GetWords(SpeechLevel.LemesForOthers))}")
```

```text
Akrab       : saré
Diri sendiri: mondok
Orang lain  : kulem
```

### Dari C#

```csharp
using SundaNET.Aksara;

var konverter = new SundaConverter();

// "karya" boleh ditulis dengan dua cara, dan dua-duanya diterima.
foreach (var ejaan in konverter.GetSpellings("karya"))
    Console.WriteLine($"{ejaan} {konverter.IsValidSpelling("karya", ejaan)}");
```

```text
ᮊᮛᮡ True
ᮊᮁᮚ True
```

Contoh lain, termasuk latihan aksara dan penjelasan tata bahasa, ada di [wiki](https://github.com/aldirafa/Sunda.NET/wiki).

## Lisensi

- **Kode: [GPL-3.0-or-later](LICENSE).** Kalau aplikasimu memakai Sunda.NET dan kamu sebarkan, kode sumber aplikasimu juga harus tersedia dengan lisensi yang cocok dengan GPL.
- **Data kamus punya ketentuan sendiri**, dirinci di [LICENSE-DATA.md](LICENSE-DATA.md). Dua kamus dari Balai Bahasa Provinsi Jawa Barat **tidak boleh dijual**, juga sebagai bagian dari aplikasi berbayar. Keduanya bisa [dikeluarkan dari aplikasimu](https://github.com/aldirafa/Sunda.NET/wiki/Lisensi-dan-Sumber#aplikasi-berbayar).
- **Sebut sumbernya** kalau menampilkan isi kamus. Tiap hasil pencarian membawa nama sumbernya.

## Ikut membantu

Nemu kata yang ejaan, arti, atau tingkat bahasanya keliru? [Laporkan di sini](https://github.com/aldirafa/Sunda.NET/issues/new/choose). Kamu tidak perlu bisa ngoding. Untuk mengubah kodenya, baca [CONTRIBUTING.md](CONTRIBUTING.md).

Konverternya berasal dari algoritma Dian Tresna Nugraha, lewat [Konversi Aksara Sunda](https://github.com/aldirafa/Konversi-Aksara-Sunda), yaitu aplikasi desktopnya.
