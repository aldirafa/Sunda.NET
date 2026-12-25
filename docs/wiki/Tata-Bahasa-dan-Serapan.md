# Tata bahasa dan serapan

Penjelasannya pendek, dalam bahasa Indonesia atau Inggris, dan bisa diambil sebagai Markdown atau teks biasa.

```vb
Imports SundaNET
Imports SundaNET.Gramatika

Dim gramatika As New SundaGrammar()
Dim penjelasan = gramatika.Explain(GrammarTopic.Verbs, ExplanationLanguage.Indonesian)
Console.WriteLine(penjelasan.Title)
Console.WriteLine(penjelasan.ToMarkdown().Length > 0)
```

```text
Kata kerja (verba)
True
```

`ToMarkdown` menulis teks Sunda dengan huruf miring. `ToPlainText` tidak memakai tanda apa pun, cocok untuk konsol.

## Topik tata bahasa

| `GrammarTopic` | Isinya |
|---|---|
| `Nouns`, `Pronouns`, `Verbs`, `Adjectives`, `Adverbs`, `Numerals`, `Particles` | Kelas kata |
| `LeadWords` | Kecap anteuran, seperti *gék* di *gék diuk* |
| `Affixes` | Imbuhan |
| `Plurals` | Sisipan *-ar-* dan *-al-* |
| `Reduplication` | Kecap rajékan |
| `Sentences` | Susunan kalimat |

Topik kelas kata mendapat contoh acak dari kamus. Jumlahnya bisa diatur: `Explain(topik, bahasa, exampleCount:=10)`, atau 0 kalau tidak mau.

## Topik serapan

```vb
Imports SundaNET
Imports SundaNET.Serapan

Dim serapan As New SundaLoanwords()
Console.WriteLine(serapan.Explain(LoanwordTopic.Origins, ExplanationLanguage.Indonesian).ToPlainText())
```

| `LoanwordTopic` | Isinya |
|---|---|
| `Origins` | Bahasa asalnya, dengan contoh acak dari Wiktionary |
| `SoundChanges` | Perubahan bunyi |
| `Spelling` | Cara menulisnya |
| `WordForms` | Imbuhan dan perulangan |
| `MeaningShifts` | Arti yang bergeser |
| `StandardForms` | Bentuk mana yang dipakai kalau ada beberapa |

## Dari mana isinya

Teksnya ditulis sendiri dengan buku tata bahasa dan penelitian sebagai rujukan, dan contoh Sundanya sudah dicek penutur. Penjelasan ini pengantar, bukan pengganti buku tata bahasa.
