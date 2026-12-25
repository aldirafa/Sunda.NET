# Latihan aksara

`AksaraPractice` membuat soal dari kamus dan dari templat kalimat, lalu memeriksa jawabannya.

```vb
Imports SundaNET.Aksara

Dim latihan As New AksaraPractice()
Dim soal = latihan.CreateWordQuestion(QuestionKind.ChooseLatin)

Console.WriteLine($"Apa bacaannya? {soal.Prompt}")
For Each pilihan In soal.Choices
    Console.WriteLine($"- {pilihan}")
Next

Dim hasil = soal.Check(soal.Choices(0))
Console.WriteLine(If(hasil.IsCorrect, "Leres!", $"Yang benar: {hasil.CorrectAnswer}"))
```

## Jenis soal

| `QuestionKind` | Yang ditampilkan | Cara menjawab |
|---|---|---|
| `WriteAksara` | Latin | Ketik aksaranya |
| `WriteLatin` | Aksara | Ketik Latinnya |
| `ChooseAksara` | Latin | Pilih satu dari empat aksara |
| `ChooseLatin` | Aksara | Pilih satu dari empat tulisan Latin |
| `TrueOrFalse` | Dua-duanya | `Check(True)` kalau cocok, `Check(False)` kalau tidak |

## Asal soalnya

| Metode | Soal tentang |
|---|---|
| `CreateWordQuestion` | Satu kata dari kamus |
| `CreateSentenceQuestion` | Satu kalimat, dari contoh Wiktionary atau templat |
| `CreateQuestion` | Teksmu sendiri |

Kata yang é-nya belum pasti tidak dipakai, supaya tidak mengajarkan ejaan yang salah. Kata kasar juga tidak.

## Memeriksa jawaban

Semua ejaan yang sah diterima. Huruf besar, spasi berlebih, dan tanda baca di sekitar kata diabaikan. `MissedWords` berisi kata yang salah atau terlewat:

```vb
Imports SundaNET.Aksara

Dim latihan As New AksaraPractice()
Dim soal = latihan.CreateQuestion(QuestionKind.WriteLatin, "Abdi badé ka Bandung")
Dim hasil = soal.Check("abdi bade ka bandung")
Console.WriteLine($"{hasil.IsCorrect}: {String.Join(", ", hasil.MissedWords)}")
Console.WriteLine(hasil.CorrectAnswer)
```

```text
False: ᮘᮓᮦ
Abdi badé ka Bandung
```

Mau soal yang sama setiap kali, misalnya untuk tes? Berikan `New Random(1)` waktu membuat `AksaraPractice`.
