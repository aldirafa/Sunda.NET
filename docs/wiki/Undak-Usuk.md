# Undak-usuk

Kata Sunda berganti tergantung kepada siapa kamu bicara dan siapa yang dibicarakan. `UndakUsukDictionary` mencari padanannya, `UndakUsukGuide` menjelaskan aturannya.

```vb
Imports SundaNET.UndakUsuk

Dim entri = New UndakUsukDictionary().FindSundanese("dahar")(0)
For Each tingkat In [Enum].GetValues(Of SpeechLevel)()
    Console.WriteLine($"{tingkat}: {String.Join(", ", entri.GetWords(tingkat))}")
Next
```

```text
Kasar: nyatu, lebok, hakan
Loma: dahar
LemesForSelf: neda
LemesForOthers: tuang
```

| `SpeechLevel` | Dipakai untuk |
|---|---|
| `Kasar` | Marah, atau sesama teman yang sangat dekat |
| `Loma` | Sehari-hari dengan teman sebaya |
| `LemesForSelf` | Halus, tentang diri sendiri (*lemes keur sorangan*) |
| `LemesForOthers` | Halus, tentang orang yang dihormati (*lemes keur batur*) |

- Tidak semua tingkat punya kata sendiri. Kalau tidak ada, daftarnya kosong.
- Cari dengan arti Indonesianya lewat `FindIndonesian`, atau kata Sundanya lewat `FindSundanese`. Di sini é harus ditulis.
- `GetLevels` memberi tahu tingkat sebuah kata.

Tabelnya berisi 92 arti yang sering dipakai, ditulis untuk project ini dan sudah dicek penutur.

## Penjelasan

```vb
Imports SundaNET
Imports SundaNET.UndakUsuk

Dim penjelasan = UndakUsukGuide.Explain(UndakUsukTopic.ChoosingWords, ExplanationLanguage.Indonesian)
Console.WriteLine(penjelasan.ToPlainText())
```

Topiknya: `Overview`, `Levels`, `ChoosingWords`, dan `CommonMistakes`.
