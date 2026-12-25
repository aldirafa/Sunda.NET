Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.RegularExpressions
Imports SundaNET.Kamus

Namespace Aksara

    ''' <summary>Makes questions for practising Sundanese script, from the dictionaries and from sentence templates.</summary>
    ''' <remarks>
    ''' Texts are left out when their é is not certain, because that would teach a wrong spelling, and when they are crude.
    ''' Creating an instance reads the dictionaries, so keep it. It is not safe to use from several threads at once.
    ''' </remarks>
    Public NotInheritable Class AksaraPractice

        Private Const ChoiceCount As Integer = 4

        Private Shared ReadOnly SentencePattern As New Regex("^(?!.*(?-i:[A-Z]{2}))[a-zé ,.?!-]{8,80}$", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
        Private Shared ReadOnly LetterPattern As New Regex("ng|ny|eu|[a-zé]", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)

        ''' <summary>Letters that learners mix up, used to make wrong choices.</summary>
        Private Shared ReadOnly SimilarLetters As New Dictionary(Of String, String()) From {
            {"a", {"i", "u"}}, {"i", {"é", "u"}}, {"u", {"o", "eu"}}, {"o", {"u", "a"}},
            {"é", {"e", "i"}}, {"e", {"é", "eu"}}, {"eu", {"e", "u"}},
            {"k", {"g"}}, {"g", {"k"}}, {"c", {"j"}}, {"j", {"c"}}, {"t", {"d"}}, {"d", {"t"}}, {"p", {"b"}}, {"b", {"p"}},
            {"n", {"ng", "ny"}}, {"ng", {"n"}}, {"ny", {"n"}}, {"r", {"l"}}, {"l", {"r"}}}

        Private ReadOnly converter As New SundaConverter()
        Private ReadOnly random As Random
        Private ReadOnly wordTexts As IReadOnlyList(Of TeachingText)
        Private ReadOnly sentenceTexts As IReadOnlyList(Of TeachingText)
        Private ReadOnly templateTexts As IReadOnlyList(Of TeachingText)

        ''' <summary>Collects the words and sentences that are suitable for practising.</summary>
        ''' <param name="dictionary">Where words come from; by default every dictionary that comes with the library.</param>
        ''' <param name="random">Pass a seeded one to get the same questions again.</param>
        Public Sub New(Optional dictionary As SundaDictionary = Nothing, Optional random As Random = Nothing)
            dictionary = If(dictionary, New SundaDictionary())
            Me.random = If(random, New Random())

            Dim texts As New TeachingTexts(dictionary)
            wordTexts = texts.Words.
                Where(Function(t) converter.ToLatin(converter.ToSunda(t.Latin)) = t.Latin.ToLowerInvariant()).
                DistinctBy(Function(t) t.Latin.ToLowerInvariant()).ToList().AsReadOnly()
            sentenceTexts = texts.Examples.
                Where(Function(t) SentencePattern.IsMatch(t.Latin) AndAlso t.Latin.Trim().Contains(" "c)).
                DistinctBy(Function(t) t.Latin).ToList().AsReadOnly()
            templateTexts = SentenceTemplates.GetAll().ToList().AsReadOnly()
        End Sub

        ''' <summary>How many different words can be asked.</summary>
        Public ReadOnly Property WordCount As Integer
            Get
                Return wordTexts.Count
            End Get
        End Property

        ''' <summary>How many different sentences can be asked.</summary>
        Public ReadOnly Property SentenceCount As Integer
            Get
                Return sentenceTexts.Count + templateTexts.Count
            End Get
        End Property

        ''' <summary>Makes a question about a random word.</summary>
        ''' <exception cref="InvalidOperationException">The dictionary has no suitable words.</exception>
        ''' <param name="kind">The kind of question.</param>
        ''' <returns>A new question. The same word can come up again.</returns>
        Public Function CreateWordQuestion(kind As QuestionKind) As PracticeQuestion
            If wordTexts.Count = 0 Then Throw New InvalidOperationException("The dictionary has no suitable words.")
            ' Some words are too short for wrong choices.
            For attempt = 1 To 1000
                Dim question = TryCreate(kind, Pick(wordTexts))
                If question IsNot Nothing Then Return question
            Next
            Throw New InvalidOperationException("The dictionary has no suitable words.")
        End Function

        ''' <summary>Makes a question about a random sentence: half the time an example from a dictionary, if there are any.</summary>
        ''' <param name="kind">The kind of question.</param>
        ''' <returns>A new question. The same sentence can come up again.</returns>
        Public Function CreateSentenceQuestion(kind As QuestionKind) As PracticeQuestion
            Dim useExample = sentenceTexts.Count > 0 AndAlso random.Next(2) = 0
            Return TryCreate(kind, Pick(If(useExample, sentenceTexts, templateTexts)))
        End Function

        ''' <summary>Makes a question about your own text.</summary>
        ''' <param name="kind">The kind of question.</param>
        ''' <param name="latin">Sundanese in Latin letters, with é, e, and eu written apart.</param>
        ''' <exception cref="ArgumentException">The text is empty, or too short to make wrong choices from.</exception>
        ''' <returns>A new question, without a meaning or a source.</returns>
        Public Function CreateQuestion(kind As QuestionKind, latin As String) As PracticeQuestion
            ArgumentException.ThrowIfNullOrWhiteSpace(latin)
            Dim question = TryCreate(kind, New TeachingText(latin, Nothing, DictionaryLanguage.Indonesian, Nothing))
            If question Is Nothing Then Throw New ArgumentException("The text is too short to make wrong choices from.", NameOf(latin))
            Return question
        End Function

        ''' <summary>Returns Nothing when the text is too short to make wrong choices from.</summary>
        Private Function TryCreate(kind As QuestionKind, text As TeachingText) As PracticeQuestion
            Dim aksara = converter.ToSunda(text.Latin)
            If kind = QuestionKind.WriteAksara OrElse kind = QuestionKind.WriteLatin Then Return New PracticeQuestion(kind, text, aksara, {})

            Dim wrong = GetWrongTexts(text.Latin)
            If wrong.Count < ChoiceCount - 1 Then Return Nothing
            If kind = QuestionKind.TrueOrFalse Then
                Return New PracticeQuestion(kind, text, If(random.Next(2) = 0, aksara, converter.ToSunda(wrong(0))), {})
            End If

            Dim choices = wrong.Append(text.Latin).ToArray()
            random.Shuffle(choices)
            If kind = QuestionKind.ChooseAksara Then choices = choices.Select(AddressOf converter.ToSunda).ToArray()
            Return New PracticeQuestion(kind, text, aksara, Array.AsReadOnly(choices))
        End Function

        ''' <summary>
        ''' Replaces one letter by a similar one, in random places. The results are all spelled differently in Sundanese script.
        ''' </summary>
        Private Function GetWrongTexts(latin As String) As List(Of String)
            Dim candidates As New List(Of String)
            For Each letter As Match In LetterPattern.Matches(latin)
                Dim similar As String() = Nothing
                If Not SimilarLetters.TryGetValue(letter.Value.ToLowerInvariant(), similar) Then Continue For
                For Each replacement In similar
                    If Char.IsUpper(letter.Value(0)) Then replacement = Char.ToUpperInvariant(replacement(0)) & replacement.Substring(1)
                    candidates.Add(latin.Remove(letter.Index, letter.Length).Insert(letter.Index, replacement))
                Next
            Next

            Dim shuffled = candidates.ToArray()
            random.Shuffle(shuffled)
            Dim aksara = converter.ToSunda(latin)
            Return shuffled.Where(Function(value) Not converter.IsValidSpelling(latin, converter.ToSunda(value)) AndAlso
                                      Not converter.IsValidSpelling(value, aksara)).
                DistinctBy(AddressOf converter.ToSunda).Take(ChoiceCount - 1).ToList()
        End Function

        Private Function Pick(texts As IReadOnlyList(Of TeachingText)) As TeachingText
            Return texts(random.Next(texts.Count))
        End Function

    End Class

End Namespace
