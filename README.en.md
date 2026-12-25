<p align="center">
  <img src="./assets/readme/hero.svg" width="100%" alt="Sunda.NET: Sundanese for .NET. The example is the word for 'sleep': ᮞᮛᮦ in Sundanese script, saré between friends, mondok politely about yourself and kulem politely about someone else.">
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Sunda.NET"><img src="https://img.shields.io/nuget/vpre/Sunda.NET?label=NuGet&color=0F4C3A" alt="Version on NuGet"></a>
  <a href="https://github.com/aldirafa/Sunda.NET/actions/workflows/ci.yml"><img src="https://github.com/aldirafa/Sunda.NET/actions/workflows/ci.yml/badge.svg" alt="CI status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/code-GPL--3.0--or--later-0F4C3A" alt="Code licence: GPL-3.0-or-later"></a>
</p>

<p align="center">
  <a href="README.md">Bahasa Indonesia</a>
</p>

**Sunda.NET** is a .NET library for the script, vocabulary and grammar of Sundanese, a language spoken mainly in West Java, Indonesia. It works offline, from VB.NET, C# or F#.

| Part | Namespace | What it does |
|---|---|---|
| Script | `SundaNET.Aksara` | Converts between Latin and Sundanese script, and accepts every valid spelling of a word |
| Dictionaries | `SundaNET.Kamus` | Sundanese ⇄ Indonesian and Sundanese ⇄ English, 15,635 entries from four sources |
| Speech levels | `SundaNET.UndakUsuk` | Rude, everyday and polite words for 92 common meanings |
| Grammar | `SundaNET.Gramatika` | Short explanations, in English and Indonesian |
| Loanwords | `SundaNET.Serapan` | Where words come from and how they changed, in English and Indonesian |
| Exercises | `SundaNET.Aksara` | Random script questions, and a checker for the answers |
| Support check | `SundaNET` | Whether this computer shows the script or boxes |

## Install

You need .NET 10 or later.

```
dotnet add package Sunda.NET
```

## Examples

### Convert to Sundanese script

```csharp
using SundaNET.Aksara;

var converter = new SundaConverter();
Console.WriteLine(converter.ToSunda("Wilujeng sumping di Bandung"));
Console.WriteLine(converter.ToLatin("ᮞᮛᮦ"));
```

```text
ᮝᮤᮜᮥᮏᮨᮀ ᮞᮥᮙ᮪ᮕᮤᮀ ᮓᮤ ᮘᮔ᮪ᮓᮥᮀ
saré
```

> [!IMPORTANT]
> Sundanese tells **é**, **e** and **eu** apart. Write the *é* in words such as *saré*: the converter cannot guess it.

### Search the dictionary

```csharp
using SundaNET.Kamus;

var dictionary = new SundaEnglishDictionary();
foreach (var result in dictionary.SearchEnglish("laugh").Where(r => r.Kind == MatchKind.Exact))
    Console.WriteLine($"{string.Join(", ", result.Translations)} ({result.Source})");
```

```text
gumujeng (Wiktionary)
seuri (Wiktionary)
```

Loading the files takes about a second, so create one dictionary and keep it.

### Explain the grammar

```csharp
using SundaNET;
using SundaNET.Gramatika;

var grammar = new SundaGrammar();
var plurals = grammar.Explain(GrammarTopic.Plurals, ExplanationLanguage.English);
Console.WriteLine(plurals.ToPlainText());   // or ToMarkdown()
```

The [wiki](https://github.com/aldirafa/Sunda.NET/wiki) has more, in Indonesian. The API documentation that shows up in your editor is in English.

## Licence

- **Code: [GPL-3.0-or-later](LICENSE).** If you distribute an application that uses Sunda.NET, its source has to be available under a licence that is compatible with the GPL.
- **The dictionaries have their own terms**, in [LICENSE-DATA.md](LICENSE-DATA.md) (Indonesian). The two books by Balai Bahasa Provinsi Jawa Barat **may not be sold**, not even inside a paid application. Set `<SundaNetIncludeBalaiBahasa>false</SundaNetIncludeBalaiBahasa>` in your project to leave them out.
- **Name the source** when you show content from the dictionaries. Every result has it in `Source`.
