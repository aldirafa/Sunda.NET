# Cek dukungan aksara

Banyak komputer belum punya font aksara Sunda, jadi tulisannya muncul sebagai kotak-kotak. `SundaSupportCheck` memeriksanya sebelum pengguna yang menemukannya.

```vb
Imports SundaNET

Dim laporan = SundaSupportCheck.Check()
Console.WriteLine(laporan.Status.ToString())
For Each mesin In laporan.Renderers
    Console.WriteLine($"{mesin.Name}: {If(mesin.IsSupported, "tampil", "kotak-kotak")}")
Next
```

| `Status` | Artinya | Yang bisa kamu lakukan |
|---|---|---|
| `Supported` | Langsung tampil | Tidak perlu apa-apa |
| `PartlySupported` | Tampil di sebagian aplikasi | Pilih font dari `InstalledFonts` |
| `NeedsExplicitFont` | Fontnya ada, tapi tidak dipilih otomatis | Pilih font dari `InstalledFonts` |
| `NotSupported` | Tidak ada font Sunda | Sertakan font di aplikasimu |
| `Unknown` | Sistem ini belum bisa dicek | Sertakan font di aplikasimu |

Font gratis yang bisa disertakan: [Noto Sans Sundanese](https://fonts.google.com/noto/specimen/Noto+Sans+Sundanese).

## Batasnya

- Yang dicek adalah sistem operasinya. WPF dan Qt memilih font pengganti sendiri, jadi bisa tetap kotak-kotak walaupun hasilnya `Supported`. Di sana, selalu pilih fontnya langsung.
- Yang didukung: Windows 8.1 ke atas, macOS, dan Linux yang memakai fontconfig.
- Hasil di Windows dan macOS sudah dibandingkan di komputer sungguhan. Di Linux belum.
