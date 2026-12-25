Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.RegularExpressions
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SundaNET.Gramatika
Imports SundaNET.Kamus
Imports SundaNET.Serapan
Imports SundaNET.UndakUsuk

<TestClass>
Public Class ExplanationTests

    Private Shared ReadOnly Dictionary As New SundaDictionary()
    Private Shared ReadOnly Languages As ExplanationLanguage() = [Enum].GetValues(Of ExplanationLanguage)()

    Private Shared Function CreateGrammar(Optional seed As Integer = 1) As SundaGrammar
        Return New SundaGrammar(Dictionary, New Random(seed))
    End Function

    ''' <summary>Every text in one language, without examples from the dictionaries.</summary>
    Private Shared Function GetAll(language As ExplanationLanguage) As IEnumerable(Of Explanation)
        Dim grammar = CreateGrammar()
        Dim loanwords As New SundaLoanwords(Dictionary)
        Return [Enum].GetValues(Of GrammarTopic)().Select(Function(t) grammar.Explain(t, language, 0)).
            Concat([Enum].GetValues(Of UndakUsukTopic)().Select(Function(t) UndakUsukGuide.Explain(t, language))).
            Concat([Enum].GetValues(Of LoanwordTopic)().Select(Function(t) loanwords.Explain(t, language, 0)))
    End Function

    ''' <summary>The Sundanese in an explanation, which is what is in italics.</summary>
    Private Shared Function GetSundanese(item As Explanation) As IEnumerable(Of String)
        Return Regex.Matches(item.ToMarkdown(), "(?<!\*)\*([^*\r\n]+)\*(?!\*)").Select(Function(m) m.Groups(1).Value.ToLowerInvariant())
    End Function

    <TestMethod>
    Public Sub HasEveryTopicInBothLanguages()
        For Each language In Languages
            For Each item In GetAll(language)
                Assert.AreEqual(language, item.Language)
                Assert.StartsWith("# " & item.Title, item.ToMarkdown())
                Assert.IsGreaterThan(200, item.ToPlainText().Length, item.Title)
                Assert.DoesNotContain("*", item.ToPlainText(), item.Title)
                Assert.DoesNotContain("|", item.ToPlainText(), item.Title)
            Next
        Next
    End Sub

    <TestMethod>
    Public Sub HasTheSameSundaneseInBothLanguages()
        For Each pair In GetAll(ExplanationLanguage.Indonesian).Zip(GetAll(ExplanationLanguage.English))
            CollectionAssert.AreEquivalent(GetSundanese(pair.First).Distinct().ToArray(), GetSundanese(pair.Second).Distinct().ToArray(), pair.First.Title)
        Next
    End Sub

    ''' <summary>Finds words that a dictionary only has with another e.</summary>
    <TestMethod>
    Public Sub SpellsWordsLikeTheDictionaries()
        Dim known = Dictionary.Entries.SelectMany(Function(e) e.Senses.SelectMany(Function(s) s.Terms).Select(Function(t) t.DisplayText).Append(e.DisplayText).Concat(e.Forms)).
            Concat(New UndakUsukDictionary().Entries.SelectMany(Function(e) [Enum].GetValues(Of SpeechLevel)().SelectMany(AddressOf e.GetWords))).
            SelectMany(Function(text) text.ToLowerInvariant().Split(" "c)).ToHashSet()
        Dim withoutAccents = known.Select(Function(word) word.Replace("é"c, "e"c)).ToHashSet()
        Dim wrong = GetAll(ExplanationLanguage.Indonesian).SelectMany(AddressOf GetSundanese).
            SelectMany(Function(text) Regex.Matches(text, "(?<![-\w])[a-zé]+(?![-\w])").Select(Function(m) m.Value)).Distinct().
            Where(Function(word) Not known.Contains(word) AndAlso withoutAccents.Contains(word.Replace("é"c, "e"c)))
        Assert.AreEqual("", String.Join(", ", wrong))
    End Sub

    <TestMethod>
    <DataRow(GrammarTopic.Nouns, "n")>
    <DataRow(GrammarTopic.Pronouns, "pron")>
    <DataRow(GrammarTopic.Verbs, "v")>
    <DataRow(GrammarTopic.Adjectives, "a")>
    <DataRow(GrammarTopic.Adverbs, "adv")>
    <DataRow(GrammarTopic.Numerals, "num")>
    <DataRow(GrammarTopic.Particles, "p")>
    Public Sub AddsExamplesOfTheWordClass(topic As GrammarTopic, wordClass As String)
        For Each language In Languages
            Dim lines = CreateGrammar().Explain(topic, language, 8).ToMarkdown().ReplaceLineEndings(vbLf).Split(vbLf(0)).TakeLast(8).ToArray()
            For Each line In lines
                Dim parts = Regex.Match(line, "^- \*(.+?)\*: .+ \((.+)\)$")
                Assert.IsTrue(parts.Success, line)
                Assert.IsTrue(Dictionary.Search(parts.Groups(1).Value, DictionaryLanguage.Sundanese).Any(
                    Function(r) r.Kind = MatchKind.Exact AndAlso r.Entry.Source.Name = parts.Groups(2).Value AndAlso
                        (r.Entry.PartOfSpeech = wordClass OrElse r.Entry.Senses.Any(Function(s) s.PartOfSpeech = wordClass))), line)
            Next
        Next
    End Sub

    <TestMethod>
    Public Sub AddsLoanwordsFromDifferentLanguages()
        For Each language In Languages
            Dim pattern = If(language = ExplanationLanguage.Indonesian,
                             "^- \*(.+?)\*: dari bahasa (Jawa Kuna|\w+) [^\s(]+ \(Wiktionary\)$", "^- \*(.+?)\*: .+, from (Old Javanese|\w+) [^\s(]+ \(Wiktionary\)$")
            Dim matches = New SundaLoanwords(Dictionary, New Random(1)).Explain(LoanwordTopic.Origins, language, 8).ToMarkdown().
                ReplaceLineEndings(vbLf).Split(vbLf(0)).TakeLast(8).Select(Function(line) Regex.Match(line, pattern)).ToArray()
            Assert.IsTrue(matches.All(Function(m) m.Success))
            Assert.HasCount(8, matches.Select(Function(m) m.Groups(2).Value).Distinct())
        Next
    End Sub

    <TestMethod>
    Public Sub ChangesExamplesEachTime()
        Dim grammar = CreateGrammar()
        Dim first = grammar.Explain(GrammarTopic.Verbs, ExplanationLanguage.English).ToMarkdown()
        Assert.AreNotEqual(first, grammar.Explain(GrammarTopic.Verbs, ExplanationLanguage.English).ToMarkdown())
        Assert.AreEqual(first, CreateGrammar().Explain(GrammarTopic.Verbs, ExplanationLanguage.English).ToMarkdown())
    End Sub

    <TestMethod>
    Public Sub FormatsPlainText()
        Dim text As New Explanation("# *A* b" & vbLf & vbLf & "**C:** *d*" & vbLf & vbLf & "| *e* | f |" & vbLf & "|---|---|" & vbLf &
                                    "| gg | hh |" & vbLf & vbLf & "## I" & vbLf, ExplanationLanguage.English)
        Assert.AreEqual("A b", text.Title)
        Assert.AreEqual(String.Join(Environment.NewLine, "A b", "===", "", "C: d", "", "e   f", "gg  hh", "", "I", "-"), text.ToPlainText())
    End Sub

    <TestMethod>
    Public Sub RejectsUnknownTopicsAndLanguages()
        Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() UndakUsukGuide.Explain(CType(99, UndakUsukTopic), ExplanationLanguage.English))
        Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() UndakUsukGuide.Explain(UndakUsukTopic.Levels, CType(99, ExplanationLanguage)))
        Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() Call New SundaLoanwords(Dictionary).Explain(CType(99, LoanwordTopic), ExplanationLanguage.English))
        Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() Call New SundaLoanwords(Dictionary).Explain(LoanwordTopic.Origins, ExplanationLanguage.English, -1))
        Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() CreateGrammar().Explain(GrammarTopic.Nouns, ExplanationLanguage.English, -1))
    End Sub

End Class
