Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports SundaNET.Kamus

Namespace Aksara

    ''' <summary>What a question shows, and how it is answered.</summary>
    Public Enum QuestionKind
        ''' <summary>Latin text is shown; the answer is typed in Sundanese script.</summary>
        WriteAksara
        ''' <summary>Sundanese script is shown; the answer is typed in Latin letters.</summary>
        WriteLatin
        ''' <summary>Latin text is shown; the answer is one of four texts in Sundanese script.</summary>
        ChooseAksara
        ''' <summary>Sundanese script is shown; the answer is one of four Latin texts.</summary>
        ChooseLatin
        ''' <summary>Both are shown; the answer is whether they match.</summary>
        TrueOrFalse
    End Enum

    ''' <summary>One question from <see cref="AksaraPractice"/>.</summary>
    Public NotInheritable Class PracticeQuestion

        Private Shared ReadOnly Converter As New SundaConverter()

        Friend Sub New(kind As QuestionKind, text As TeachingText, aksara As String, choices As IReadOnlyList(Of String))
            Me.Kind = kind
            Latin = text.Latin
            Me.Aksara = aksara
            Me.Choices = choices
            Meaning = text.Meaning
            MeaningLanguage = text.MeaningLanguage
            Source = text.Source
        End Sub

        ''' <summary>What the question shows, and how it is answered.</summary>
        Public ReadOnly Property Kind As QuestionKind

        ''' <summary>The Latin text. Part of the answer for <see cref="QuestionKind.WriteLatin"/> and <see cref="QuestionKind.ChooseLatin"/>.</summary>
        Public ReadOnly Property Latin As String

        ''' <summary>
        ''' The text in Sundanese script. Part of the answer for <see cref="QuestionKind.WriteAksara"/> and
        ''' <see cref="QuestionKind.ChooseAksara"/>. In a <see cref="QuestionKind.TrueOrFalse"/> question it may be wrong.
        ''' </summary>
        Public ReadOnly Property Aksara As String

        ''' <summary>The text to show. A <see cref="QuestionKind.TrueOrFalse"/> question shows <see cref="Aksara"/> as well.</summary>
        Public ReadOnly Property Prompt As String
            Get
                Return If(Kind = QuestionKind.WriteLatin OrElse Kind = QuestionKind.ChooseLatin, Aksara, Latin)
            End Get
        End Property

        ''' <summary>The texts to choose from, in random order. Empty when there is nothing to choose.</summary>
        Public ReadOnly Property Choices As IReadOnlyList(Of String)

        ''' <summary>What the text means, or Nothing when unknown.</summary>
        Public ReadOnly Property Meaning As String

        ''' <summary>The language of <see cref="Meaning"/>. Without a meaning, this says nothing.</summary>
        Public ReadOnly Property MeaningLanguage As DictionaryLanguage

        ''' <summary>The dictionary the text comes from, or Nothing when it does not come from one. Show its name.</summary>
        Public ReadOnly Property Source As DictionarySource

        ''' <summary>
        ''' Checks a typed or chosen text. Every accepted spelling is right; capitals, extra spaces, and punctuation around
        ''' words are ignored.
        ''' </summary>
        ''' <exception cref="InvalidOperationException">The question asks for true or false.</exception>
        ''' <param name="answer">The text that was typed, or one of <see cref="Choices"/>.</param>
        ''' <returns>Whether the answer is right, and which words were not.</returns>
        Public Function Check(answer As String) As PracticeResult
            ArgumentNullException.ThrowIfNull(answer)
            If Kind = QuestionKind.TrueOrFalse Then Throw New InvalidOperationException("Answer this question with True or False.")

            Dim expected = SplitWords(Prompt)
            Dim given = SplitWords(answer)
            Dim answersInAksara = Kind = QuestionKind.WriteAksara OrElse Kind = QuestionKind.ChooseAksara
            Dim matched = FindMatches(expected, given,
                Function(shown, typed) If(answersInAksara, Converter.IsValidSpelling(shown, typed), Converter.IsValidSpelling(typed, shown)))
            Dim missed = expected.Where(Function(word, i) Not matched.Contains(i)).ToList()

            Return New PracticeResult(missed.Count = 0 AndAlso given.Count = expected.Count,
                                      If(answersInAksara, Converter.ToSunda(Latin), Latin), missed.AsReadOnly())
        End Function

        ''' <summary>Checks the answer to a <see cref="QuestionKind.TrueOrFalse"/> question.</summary>
        ''' <exception cref="InvalidOperationException">The question asks for something else.</exception>
        ''' <param name="answer">True when both texts are said to match.</param>
        ''' <returns>Whether the answer is right.</returns>
        Public Function Check(answer As Boolean) As PracticeResult
            If Kind <> QuestionKind.TrueOrFalse Then Throw New InvalidOperationException("Answer this question with a text.")
            Return New PracticeResult(answer = Converter.IsValidSpelling(Latin, Aksara), Converter.ToSunda(Latin), {})
        End Function

        Private Shared Function SplitWords(text As String) As List(Of String)
            Return text.Split(CType(Nothing, Char()), StringSplitOptions.RemoveEmptyEntries).
                Select(AddressOf TrimPunctuation).Where(Function(word) word <> "").ToList()
        End Function

        ''' <summary>Trims punctuation, but not the bars around Sundanese numbers.</summary>
        Private Shared Function TrimPunctuation(word As String) As String
            Dim first = 0
            Dim last = word.Length - 1
            While first <= last AndAlso Char.IsPunctuation(word(first))
                first += 1
            End While
            While last >= first AndAlso Char.IsPunctuation(word(last))
                last -= 1
            End While
            Return word.Substring(first, last - first + 1)
        End Function

        ''' <summary>
        ''' Returns the positions of the expected words that were given, in the same order (longest common subsequence),
        ''' so one skipped word does not make all the following ones wrong.
        ''' </summary>
        Private Shared Function FindMatches(expected As List(Of String), given As List(Of String),
                                            isMatch As Func(Of String, String, Boolean)) As HashSet(Of Integer)
            Dim same(expected.Count, given.Count) As Boolean
            Dim lengths(expected.Count, given.Count) As Integer
            For i = expected.Count - 1 To 0 Step -1
                For j = given.Count - 1 To 0 Step -1
                    same(i, j) = isMatch(expected(i), given(j))
                    lengths(i, j) = If(same(i, j), lengths(i + 1, j + 1) + 1, Math.Max(lengths(i + 1, j), lengths(i, j + 1)))
                Next
            Next

            Dim result As New HashSet(Of Integer)
            Dim row = 0
            Dim column = 0
            While row < expected.Count AndAlso column < given.Count
                If same(row, column) Then
                    result.Add(row)
                    row += 1
                    column += 1
                ElseIf lengths(row + 1, column) >= lengths(row, column + 1) Then
                    row += 1
                Else
                    column += 1
                End If
            End While
            Return result
        End Function

    End Class

    ''' <summary>The outcome of checking an answer.</summary>
    Public NotInheritable Class PracticeResult

        Friend Sub New(isCorrect As Boolean, correctAnswer As String, missedWords As IReadOnlyList(Of String))
            Me.IsCorrect = isCorrect
            Me.CorrectAnswer = correctAnswer
            Me.MissedWords = missedWords
        End Sub

        ''' <summary>Whether the whole answer is right.</summary>
        Public ReadOnly Property IsCorrect As Boolean

        ''' <summary>A right answer. Others may exist, see <see cref="SundaConverter.GetSpellings"/>.</summary>
        Public ReadOnly Property CorrectAnswer As String

        ''' <summary>The words of <see cref="PracticeQuestion.Prompt"/> that were answered wrongly or skipped.</summary>
        Public ReadOnly Property MissedWords As IReadOnlyList(Of String)

    End Class

End Namespace
