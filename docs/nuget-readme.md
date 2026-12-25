# Sunda.NET

Sundanese for .NET. Works offline, from VB.NET, C# or F#.

- **Script:** convert between Latin and Sundanese script (aksara Sunda)
- **Dictionaries:** Sundanese ⇄ Indonesian and Sundanese ⇄ English, 15,635 entries from four sources
- **Speech levels (undak-usuk):** rude, everyday and polite words for one meaning
- **Grammar and loanwords:** short explanations in Indonesian and English
- **Exercises:** random script questions, and a checker for the answers
- **Support check:** whether this computer shows the script or boxes

```csharp
using SundaNET.Aksara;
using SundaNET.Kamus;

var converter = new SundaConverter();
Console.WriteLine(converter.ToSunda("Bandung"));

var dictionary = new SundaEnglishDictionary();
Console.WriteLine(dictionary.SearchSundanese("kuda")[0]);
```

```text
ᮘᮔ᮪ᮓᮥᮀ
kuda = horse (Wiktionary)
```

Write é where the word has it, as in *saré*: the converter cannot guess it.

## Licence

The code is GPL-3.0-or-later. The dictionaries have [their own terms](https://github.com/aldirafa/Sunda.NET/blob/main/LICENSE-DATA.md): two of them may not be sold, not even inside a paid application. Set `<SundaNetIncludeBalaiBahasa>false</SundaNetIncludeBalaiBahasa>` in your project to leave those out.

[Documentation in Indonesian](https://github.com/aldirafa/Sunda.NET/wiki) · [English readme](https://github.com/aldirafa/Sunda.NET/blob/main/README.en.md) · [Report a wrong word](https://github.com/aldirafa/Sunda.NET/issues/new/choose)
