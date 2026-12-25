Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SundaNET.Aksara
Imports SundaNET.Kamus

<TestClass>
Public Class AksaraPracticeTests

    Private Const SampleSize As Integer = 500

    Private Shared ReadOnly Dictionary As New SundaDictionary()
    Private Shared ReadOnly Converter As New SundaConverter()

    Private Shared Function CreatePractice(Optional seed As Integer = 1) As AksaraPractice
        Return New AksaraPractice(Dictionary, New Random(seed))
    End Function

    Private Shared Iterator Function CreateQuestions(kind As QuestionKind) As IEnumerable(Of PracticeQuestion)
        Dim practice = CreatePractice()
        For i = 1 To SampleSize
            Yield practice.CreateWordQuestion(kind)
            Yield practice.CreateSentenceQuestion(kind)
        Next
    End Function

    <TestMethod>
    <DataRow(QuestionKind.WriteAksara)>
    <DataRow(QuestionKind.WriteLatin)>
    Public Sub AcceptsTheRightText(kind As QuestionKind)
        For Each question In CreateQuestions(kind)
            Dim answer = If(kind = QuestionKind.WriteAksara, question.Aksara, question.Latin)
            Dim result = question.Check(answer)
            Assert.IsTrue(result.IsCorrect, question.Prompt)
            Assert.IsEmpty(result.MissedWords)
            Assert.AreEqual(answer, result.CorrectAnswer)
            Assert.IsFalse(question.Check("").IsCorrect, question.Prompt)
        Next
    End Sub

    <TestMethod>
    <DataRow(QuestionKind.ChooseAksara)>
    <DataRow(QuestionKind.ChooseLatin)>
    Public Sub OffersExactlyOneRightChoice(kind As QuestionKind)
        For Each question In CreateQuestions(kind)
            Assert.HasCount(4, question.Choices.Distinct())
            Dim right = question.Choices.Where(Function(c) question.Check(c).IsCorrect).ToList()
            Assert.HasCount(1, right, question.Prompt)
            Assert.AreEqual(right(0), question.Check(right(0)).CorrectAnswer)
        Next
    End Sub

    <TestMethod>
    Public Sub MixesTrueAndFalse()
        Dim matches As New List(Of Boolean)
        For Each question In CreateQuestions(QuestionKind.TrueOrFalse)
            Dim isMatch = question.Aksara = Converter.ToSunda(question.Latin)
            matches.Add(isMatch)
            Assert.IsTrue(question.Check(isMatch).IsCorrect, question.Latin)
            Assert.IsFalse(question.Check(Not isMatch).IsCorrect, question.Latin)
        Next
        Dim share = matches.Where(Function(m) m).Count() / matches.Count
        Assert.IsTrue(share > 0.4 AndAlso share < 0.6, share.ToString())
    End Sub

    <TestMethod>
    <DataRow("karya", "ᮊᮛᮡ")>
    <DataRow("karya", "ᮊᮁᮚ")>
    <DataRow("ragrag", "ᮛᮌ᮪ᮛᮌ᮪")>
    <DataRow("Punten, a, abdi tiasa?", " ᮕᮥᮔ᮪ᮒᮨᮔ᮪  ᮃ ᮃᮘ᮪ᮓᮤ ᮒᮤᮃᮞ ")>
    <DataRow("taun 2026.", "ᮒᮅᮔ᮪ |᮲᮰᮲᮶|")>
    Public Sub AcceptsOtherSpellingsAndPunctuation(latin As String, answer As String)
        Assert.IsTrue(CreatePractice().CreateQuestion(QuestionKind.WriteAksara, latin).Check(answer).IsCorrect)
    End Sub

    <TestMethod>
    Public Sub ChecksLatinAnswers()
        Dim question = CreatePractice().CreateQuestion(QuestionKind.WriteLatin, "Asép maca buku.")
        Assert.IsTrue(question.Check("asép maca buku").IsCorrect)
        CollectionAssert.AreEqual({Converter.ToSunda("Asép")}, question.Check("asep maca buku").MissedWords.ToArray())
    End Sub

    <TestMethod>
    <DataRow("maca buku di imah", "asép")>
    <DataRow("asép maca di imah", "buku")>
    <DataRow("asép maca buku na imah", "di")>
    <DataRow("asép maca buku anyar di imah", "")>
    <DataRow("maca asép buku di imah", "asép")>
    Public Sub FindsMissedWords(answer As String, missed As String)
        Dim question = CreatePractice().CreateQuestion(QuestionKind.WriteAksara, "asép maca buku di imah")
        Dim result = question.Check(Converter.ToSunda(answer))
        Assert.IsFalse(result.IsCorrect)
        Assert.AreEqual(missed, String.Join(" ", result.MissedWords))
    End Sub

    <TestMethod>
    Public Sub RepeatsQuestionsForTheSameSeed()
        Dim getPrompts = Function() Enumerable.Repeat(CreatePractice(5), 20).
            Select(Function(p) p.CreateWordQuestion(QuestionKind.ChooseAksara)).Select(Function(q) String.Join("/", q.Choices)).ToArray()
        CollectionAssert.AreEqual(getPrompts(), getPrompts())
    End Sub

    <TestMethod>
    Public Sub LeavesOutCrudeAndUncertainWords()
        Dim words = CreateQuestions(QuestionKind.WriteAksara).Concat(CreateQuestions(QuestionKind.WriteLatin)).
            SelectMany(Function(q) q.Latin.ToLowerInvariant().Split({" "c, ","c, "."c, "?"c, "!"c})).ToHashSet()
        For Each word In {"kontol", "podol", "bool", "panglelekan", "wera", "eta"}
            Assert.DoesNotContain(word, words)
        Next
    End Sub

    ''' <summary>The templates are written by hand, so their spelling is checked against the dictionaries and their example sentences.</summary>
    <TestMethod>
    Public Sub UsesKnownWordsInTemplates()
        Dim known = Dictionary.Entries.
            SelectMany(Function(e) If(e.Source.HeadwordLanguage = DictionaryLanguage.Sundanese,
                If(e.Senses.Any(Function(s) s.RefersTo.Count > 0), {}, {e.DisplayText}),
                e.Senses.SelectMany(Function(s) s.Terms).Select(Function(t) t.DisplayText))).
            SelectMany(Function(text) text.ToLowerInvariant().Split(" "c)).Concat({"asép", "nénéng"}).
            Concat(Dictionary.Entries.SelectMany(Function(e) e.Senses).SelectMany(Function(s) s.Examples).
                SelectMany(Function(x) x.Text.ToLowerInvariant().Split(" "c))).ToHashSet()
        Dim unknown = SentenceTemplates.GetAll().SelectMany(Function(t) t.Latin.ToLowerInvariant().TrimEnd("."c).Split(" "c)).
            Distinct().Where(Function(word) Not known.Contains(word))
        Assert.AreEqual("", String.Join(", ", unknown))
    End Sub

    <TestMethod>
    Public Sub RejectsUnsuitableRequests()
        Dim practice = CreatePractice()
        Assert.ThrowsExactly(Of ArgumentException)(Sub() practice.CreateQuestion(QuestionKind.WriteAksara, " "))
        Assert.ThrowsExactly(Of ArgumentException)(Sub() practice.CreateQuestion(QuestionKind.ChooseAksara, "a"))
        Assert.ThrowsExactly(Of InvalidOperationException)(Sub() practice.CreateWordQuestion(QuestionKind.TrueOrFalse).Check("a"))
        Assert.ThrowsExactly(Of InvalidOperationException)(Sub() practice.CreateWordQuestion(QuestionKind.WriteAksara).Check(True))
    End Sub

    <TestMethod>
    Public Sub NamesTheSourceOfDictionaryTexts()
        For Each question In CreateQuestions(QuestionKind.WriteAksara)
            If question.Source Is Nothing Then Assert.AreEqual(DictionaryLanguage.Indonesian, question.MeaningLanguage)
            If Not question.Latin.Contains(" "c) Then Assert.IsNotNull(question.Source, question.Latin)
        Next
    End Sub

End Class
