Option Strict On

Imports System.Linq
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SundaNET.UndakUsuk

<TestClass>
Public Class UndakUsukDictionaryTests

    Private Shared ReadOnly Words As New UndakUsukDictionary()

    <TestMethod>
    <DataRow(SpeechLevel.Kasar, "nyatu")>
    <DataRow(SpeechLevel.Loma, "dahar")>
    <DataRow(SpeechLevel.LemesForSelf, "neda")>
    <DataRow(SpeechLevel.LemesForOthers, "tuang")>
    Public Sub TellsLevelsApart(level As SpeechLevel, word As String)
        Dim entry = Words.FindIndonesian("Makan").Single()
        Assert.AreEqual(word, entry.GetWords(level)(0))
        Assert.AreEqual(level, entry.GetLevels(word).Single())
        Assert.AreSame(entry, Words.FindSundanese(word).Single())
    End Sub

    <TestMethod>
    Public Sub FindsWordsThatServeBothPoliteLevels()
        CollectionAssert.AreEqual({SpeechLevel.LemesForSelf, SpeechLevel.LemesForOthers},
                                  Words.FindSundanese(" Dinten ").Single().GetLevels("dinten").ToArray())
    End Sub

    <TestMethod>
    Public Sub FindsWordsThatAreBothKasarAndLoma()
        For Each word In {"paéh", "modar", "heueuh"}
            CollectionAssert.AreEqual({SpeechLevel.Kasar, SpeechLevel.Loma}, Words.FindSundanese(word).Single().GetLevels(word).ToArray(), word)
        Next
    End Sub

    <TestMethod>
    Public Sub SplitsAlternatives()
        Assert.HasCount(2, Words.FindIndonesian("kamu").Single().GetWords(SpeechLevel.LemesForOthers))
        Assert.AreSame(Words.FindIndonesian("dan").Single(), Words.FindIndonesian("dengan").Single())
    End Sub

    <TestMethod>
    Public Sub HasCompleteEntries()
        Assert.HasCount(92, Words.Entries)
        Assert.HasCount(Words.Entries.Count, Words.Entries.Select(Function(e) e.Meanings(0)).Distinct())
        For Each entry In Words.Entries
            Assert.IsTrue(entry.IsReviewed, entry.Meanings(0))
            Assert.IsNotEmpty(entry.GetWords(SpeechLevel.Loma), entry.Meanings(0))
            Assert.IsNotEmpty(entry.GetWords(SpeechLevel.LemesForSelf).Concat(entry.GetWords(SpeechLevel.LemesForOthers)), entry.Meanings(0))
        Next
    End Sub

    <TestMethod>
    Public Sub FindsNothingForUnknownWords()
        Assert.IsEmpty(Words.FindSundanese("xyz"))
        Assert.IsEmpty(Words.FindIndonesian(""))
    End Sub

End Class
