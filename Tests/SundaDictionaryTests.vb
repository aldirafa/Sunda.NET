Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports System.Threading.Tasks
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SundaNET.Aksara
Imports SundaNET.Kamus

<TestClass>
Public Class SundaDictionaryTests

    Private Shared ReadOnly All As New SundaDictionary()
    Private Shared ReadOnly Indonesian As New SundaIndoDictionary()
    Private Shared ReadOnly English As New SundaEnglishDictionary()

    <TestMethod>
    Public Sub LoadsEverySource()
        CollectionAssert.AreEqual({11442, 1103, 477, 2613},
                                  All.Entries.GroupBy(Function(e) e.Source).Select(Function(g) g.Count()).ToArray())
        Assert.HasCount(15635, All.Entries.Select(Function(e) e.Id).ToHashSet())
        Assert.HasCount(3, Indonesian.Sources)
        Assert.HasCount(1, English.Sources)
    End Sub

    ''' <summary>A field that the classes do not know would otherwise be dropped silently.</summary>
    <TestMethod>
    Public Sub ReadsEveryField()
        Dim strict As New JsonSerializerOptions(JsonSerializerDefaults.Web) With {
            .UnmappedMemberHandling = Serialization.JsonUnmappedMemberHandling.Disallow}
        For Each source In DictionarySource.All
            Dim json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Kamus", source.FileName))
            Assert.IsNotEmpty(JsonSerializer.Deserialize(Of List(Of DictionaryEntry))(json, strict))
        Next
    End Sub

    ''' <summary>Everything in the files can be found by its own text.</summary>
    <TestMethod>
    Public Sub FindsEveryHeadwordAndTerm()
        Parallel.ForEach(All.Entries,
            Sub(entry)
                AssertFinds(entry, entry.DisplayText, entry.Source.HeadwordLanguage, MatchKind.Exact)
                AssertFinds(entry, entry.Headword, entry.Source.HeadwordLanguage, MatchKind.Form)
                For Each term In entry.Senses.Where(Function(s) s.RefersTo.Count = 0).SelectMany(Function(s) s.Terms)
                    AssertFinds(entry, term.DisplayText, entry.Source.TermLanguage, MatchKind.Exact)
                    AssertFinds(entry, term.Text, entry.Source.TermLanguage, MatchKind.Form)
                Next
            End Sub)
    End Sub

    Private Shared Sub AssertFinds(entry As DictionaryEntry, value As String, language As DictionaryLanguage, worst As MatchKind)
        If Not value.Any(AddressOf Char.IsLetterOrDigit) Then Return
        Dim result = All.Search(value, language).FirstOrDefault(Function(r) r.Entry Is entry)
        Assert.IsNotNull(result, $"{entry.Id}: {value}")
        Assert.IsLessThanOrEqualTo(CInt(worst), CInt(result.Kind), $"{entry.Id}: {value}")
    End Sub

    <TestMethod>
    <DataRow("saé", MatchKind.Exact)>
    <DataRow("SAÉ!", MatchKind.Exact)>
    <DataRow("ᮞᮆ", MatchKind.Exact)>
    <DataRow("sae", MatchKind.AccentInsensitive)>
    Public Sub FindsSundaneseHoweverItIsTyped(text As String, kind As MatchKind)
        Dim results = Indonesian.SearchSundanese(text)
        Assert.AreEqual(kind, results(0).Kind)
        Assert.AreEqual("saé", results(0).MatchedText)
        Assert.AreSame(DictionarySource.IndonesiaSunda, results(0).Source)
        Assert.AreEqual(DictionaryLanguage.Indonesian, results(0).TranslationLanguage)
        CollectionAssert.Contains(results.SelectMany(Function(r) r.Translations).ToArray(), "baik")
    End Sub

    <TestMethod>
    Public Sub FindsSundaneseForIndonesian()
        Dim best = Indonesian.SearchIndonesian("tidur")(0)
        CollectionAssert.AreEqual({"kulem", "saré", "bobo"}, best.Translations.ToArray())
        Assert.IsNull(best.Term)

        ' Kamus Ukuran only goes from Sundanese to Indonesian.
        Dim reversed = Indonesian.SearchIndonesian("besar").First(Function(r) r.Source Is DictionarySource.UkuranSundaIndonesia)
        Assert.IsNotNull(reversed.Term)
        Assert.AreEqual(DictionaryLanguage.Sundanese, reversed.TranslationLanguage)
    End Sub

    <TestMethod>
    <DataRow("laugh", "seuri")>
    <DataRow("to laugh", "seuri")>
    <DataRow("moon", "bulan")>
    <DataRow("horse", "kuda")>
    Public Sub FindsSundaneseForEnglish(text As String, expected As String)
        Dim exact = English.SearchEnglish(text).Where(Function(r) r.Kind = MatchKind.Exact)
        CollectionAssert.Contains(exact.SelectMany(Function(r) r.Translations).ToArray(), expected)
    End Sub

    <TestMethod>
    Public Sub FindsEnglishForSundanese()
        CollectionAssert.AreEqual({"horse"}, English.SearchSundanese("kuda")(0).Translations.ToArray())
    End Sub

    <TestMethod>
    Public Sub UsesCorrectedSpellings()
        Dim corrected = Indonesian.SearchSundanese("ngéwa")
        Assert.HasCount(2, corrected)
        Assert.IsTrue(corrected.All(Function(r) r.Kind = MatchKind.Exact))
        Assert.AreEqual("ngewa", corrected(0).Term.Text)

        ' NusaX writes "ecreug".
        Assert.AreEqual(MatchKind.Exact, Indonesian.SearchSundanese("eucreug").Single().Kind)
        Assert.AreEqual(MatchKind.Form, Indonesian.SearchSundanese("ecreug").Single().Kind)
    End Sub

    <TestMethod>
    Public Sub FollowsReferences()
        ' "koneng" only points to "konéng"; "arek" to "arék".
        For Each pair In {("koneng", "yellow"), ("arek", "want")}
            Dim translations = English.SearchSundanese(pair.Item1).SelectMany(Function(r) r.Translations)
            Assert.IsTrue(translations.Any(Function(t) t.Contains(pair.Item2)), pair.Item1)
        Next
        ' The reference itself is not a definition.
        Assert.IsEmpty(English.SearchEnglish("alternative spelling"))
    End Sub

    <TestMethod>
    Public Sub RanksBetterMatchesFirst()
        Dim results = All.Search("kuda", DictionaryLanguage.Sundanese)
        CollectionAssert.AreEqual(results.Select(Function(r) r.Kind).Order().ToArray(), results.Select(Function(r) r.Kind).ToArray())
        Assert.AreEqual(MatchKind.WithinText, results.Last().Kind)
        Assert.HasCount(results.Count, results.Select(Function(r) r.Entry).ToHashSet())
        ' Whole words only.
        Assert.IsFalse(results.Any(Function(r) r.MatchedText.Contains("kudang")))
    End Sub

    ''' <summary>The generated script has to be refreshed (Tools/IsiAksara) when a spelling changes.</summary>
    <TestMethod>
    Public Sub HasUpToDateGeneratedScript()
        Dim converter As New SundaConverter()
        Dim generated = English.Entries.Where(Function(e) e.AksaraGenerated).ToArray()
        Assert.IsGreaterThan(800, generated.Length)
        For Each entry In generated
            Assert.AreEqual(converter.ToSunda(entry.DisplayText), entry.Aksara.Single(), entry.Id)
        Next
    End Sub

    ''' <summary>"mega" stands for "méga", so script made from it would be wrong.</summary>
    <TestMethod>
    Public Sub LeavesScriptOfDoubtfulSpellingsEmpty()
        Dim mega = English.SearchSundanese("mega")(0).Entry
        Assert.AreEqual("mega", mega.Headword)
        Assert.IsEmpty(mega.Aksara)
        Assert.HasCount(10, English.Entries.Where(Function(e) e.Aksara.Count = 0))
    End Sub

    <TestMethod>
    Public Sub WorksWithTheConverter()
        Dim word = Indonesian.SearchIndonesian("benci").SelectMany(Function(r) r.Translations).First(Function(t) t.StartsWith("ng", StringComparison.Ordinal))
        Assert.AreEqual("ᮍᮦᮝ", New SundaConverter().ToSunda(word))
    End Sub

    <TestMethod>
    <DataRow("")>
    <DataRow(" (?!) ")>
    <DataRow("xyzzy")>
    <DataRow("kuda xyzzy")>
    Public Sub ReturnsNothingForUnknownText(text As String)
        For Each language In [Enum].GetValues(Of DictionaryLanguage)()
            Assert.IsEmpty(All.Search(text, language))
        Next
    End Sub

    <TestMethod>
    Public Sub RejectsBadArguments()
        Assert.ThrowsExactly(Of ArgumentNullException)(Function() All.Search(Nothing, DictionaryLanguage.English))
        Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() All.Search("kuda", CType(9, DictionaryLanguage)))
        Assert.ThrowsExactly(Of DirectoryNotFoundException)(
            Function() New SundaIndoDictionary(Path.Combine(AppContext.BaseDirectory, "tidak-ada")))
    End Sub

End Class
