Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SundaNET.Aksara

<Assembly: Parallelize(Scope:=ExecutionScope.MethodLevel)>

<TestClass>
Public Class SundaConverterTests

    Private ReadOnly converter As New SundaConverter()

    ''' <summary>
    ''' Compares with the output of the original TypeScript code (see Data/buat_acuan.ts).
    ''' Set SUNDANET_ACUAN to the path of another file to compare more texts.
    ''' </summary>
    <TestMethod>
    Public Sub MatchesReferenceImplementation()
        Dim files As New List(Of String) From {Path.Combine(AppContext.BaseDirectory, "Data", "acuan.jsonl")}
        Dim extra = Environment.GetEnvironmentVariable("SUNDANET_ACUAN")
        If Not String.IsNullOrEmpty(extra) Then files.Add(extra)

        Dim count = 0
        For Each line In files.SelectMany(Function(f) File.ReadLines(f))
            Dim item = JsonSerializer.Deserialize(Of String())(line)
            Dim actual = If(item(0) = "sunda", converter.ToSunda(item(1)), converter.ToLatin(item(1)))
            Assert.AreEqual(item(2), actual, $"{item(0)}: {item(1)}")
            count += 1
        Next
        Assert.IsGreaterThan(3000, count)
        Console.WriteLine($"{count} texts compared")
    End Sub

    ' Words from "Panduan Menulis Aksara Sunda" (Ilham Nurwansah) and the RBD 2025 module.
    <TestMethod>
    <DataRow("ieu", "ᮄᮉ")>
    <DataRow("ngalalana", "ᮍᮜᮜᮔ")>
    <DataRow("hésé", "ᮠᮦᮞᮦ")>
    <DataRow("beungeut", "ᮘᮩᮍᮩᮒ᮪")>
    <DataRow("gajah", "ᮌᮏᮂ")>
    <DataRow("gambar", "ᮌᮙ᮪ᮘᮁ")>
    <DataRow("bangkong", "ᮘᮀᮊᮧᮀ")>
    <DataRow("putra", "ᮕᮥᮒᮢ")>
    <DataRow("keclak", "ᮊᮨᮎᮣᮊ᮪")>
    <DataRow("gebyar", "ᮌᮨᮘᮡᮁ")>
    <DataRow("indra", "ᮄᮔ᮪ᮓᮢ")>
    <DataRow("dingdong", "ᮓᮤᮀᮓᮧᮀ")>
    <DataRow("jemblung", "ᮏᮨᮙ᮪ᮘᮣᮥᮀ")>
    <DataRow("transportasi", "ᮒᮢᮔ᮪ᮞ᮪ᮕᮧᮁᮒᮞᮤ")>
    <DataRow("qurban", "ᮋᮥᮁᮘᮔ᮪")>
    <DataRow("taun 1455 Saka.", "ᮒᮅᮔ᮪ |᮱᮴᮵᮵| ᮞᮊ.")>
    Public Sub WritesWordsFromTheGuides(latin As String, sunda As String)
        Assert.AreEqual(sunda, converter.ToSunda(latin))
        Assert.AreEqual(latin.ToLowerInvariant(), converter.ToLatin(sunda))
        Assert.IsTrue(converter.IsValidSpelling(latin, sunda))
        CollectionAssert.AreEqual({sunda}, converter.GetSpellings(latin).ToArray())
    End Sub

    <TestMethod>
    <DataRow("karya", "ᮊᮛᮡ", "ᮊᮁᮚ")>
    <DataRow("panglayar", "ᮕᮍᮣᮚᮁ", "ᮕᮀᮜᮚᮁ")>
    <DataRow("ragrag", "ᮛᮌᮢᮌ᮪", "ᮛᮌ᮪ᮛᮌ᮪")>
    <DataRow("150.000", "|᮱᮵᮰|.|᮰᮰᮰|", "|᮱᮵᮰.᮰᮰᮰|")>
    Public Sub ListsBothSpellings(latin As String, reference As String, other As String)
        CollectionAssert.AreEqual({reference, other}, converter.GetSpellings(latin).ToArray())
        Assert.AreEqual(reference, converter.ToSunda(latin))
        For Each spelling In {reference, other}
            Assert.IsTrue(converter.IsValidSpelling(latin, spelling), spelling)
            Assert.AreEqual(latin, converter.ToLatin(spelling))
        Next
    End Sub

    <TestMethod>
    <DataRow("putra", "ᮕᮥᮒ᮪ᮛ")>
    <DataRow("keclak", "ᮊᮨᮎ᮪ᮜᮊ᮪")>
    <DataRow("gebyar", "ᮌᮨᮘ᮪ᮚᮁ")>
    <DataRow("gajah", "ᮌᮏᮠ᮪")>
    <DataRow("karya", "ᮊᮛ᮪ᮚ")>
    <DataRow("karya", "ᮊᮛᮡᮡ")>
    <DataRow("karya", "ᮊ")>
    <DataRow("karya", "")>
    Public Sub RejectsWrongSpellings(latin As String, sunda As String)
        Assert.IsFalse(converter.IsValidSpelling(latin, sunda))
    End Sub

    <TestMethod>
    Public Sub CombinesChoicesOfSeveralWords()
        CollectionAssert.AreEqual({"ᮊᮛᮡ ᮞᮥᮛᮡ", "ᮊᮛᮡ ᮞᮥᮁᮚ", "ᮊᮁᮚ ᮞᮥᮛᮡ", "ᮊᮁᮚ ᮞᮥᮁᮚ"},
                                  converter.GetSpellings("karya surya").ToArray())
    End Sub

    <TestMethod>
    Public Sub HandlesLongTexts()
        Dim latin = String.Join(" "c, Enumerable.Repeat("karya", 2000))
        Dim sunda = String.Join(" "c, Enumerable.Repeat("ᮊᮁᮚ", 2000))
        Assert.IsTrue(converter.IsValidSpelling(latin, sunda))
        Assert.AreEqual(converter.ToSunda(latin), converter.GetSpellings(latin).First())
    End Sub

    <TestMethod>
    Public Sub AcceptsDecomposedAccents()
        Assert.AreEqual("ᮒᮦᮂ", converter.ToSunda("te" & ChrW(&H301) & "h"))
    End Sub

    <TestMethod>
    Public Sub KeepsBrokenSurrogates()
        Assert.AreEqual("ᮊ" & ChrW(&HD800), converter.ToSunda("ka" & ChrW(&HD800)))
    End Sub

    <TestMethod>
    Public Sub HandlesEmptyAndNothing()
        CollectionAssert.AreEqual({""}, converter.GetSpellings("").ToArray())
        Assert.IsTrue(converter.IsValidSpelling("", ""))
        Assert.ThrowsExactly(Of ArgumentNullException)(Function() converter.ToSunda(Nothing))
        Assert.ThrowsExactly(Of ArgumentNullException)(Function() converter.ToLatin(Nothing))
        Assert.ThrowsExactly(Of ArgumentNullException)(Function() converter.GetSpellings(Nothing))
        Assert.ThrowsExactly(Of ArgumentNullException)(Function() converter.IsValidSpelling("ka", Nothing))
    End Sub

End Class
