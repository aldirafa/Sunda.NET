Option Strict On

Imports System.Collections.Generic
Imports System.Linq

Namespace Kamus

    ''' <summary>How a result matches the search text, best first.</summary>
    Public Enum MatchKind
        ''' <summary>The same text, apart from capitals, punctuation, remarks in brackets, and English "to", "a", "an", "the".</summary>
        Exact
        ''' <summary>The same text without telling é from e.</summary>
        AccentInsensitive
        ''' <summary>Another form of the headword, or a misspelling in the source.</summary>
        Form
        ''' <summary>The headword that a matching entry points to.</summary>
        Reference
        ''' <summary>The search text is part of a longer text.</summary>
        WithinText
    End Enum

    ''' <summary>One entry found by a search.</summary>
    Public NotInheritable Class SearchResult

        Friend Sub New(kind As MatchKind, matchedText As String, entry As DictionaryEntry, sense As DictionarySense, term As DictionaryTerm)
            Me.Kind = kind
            Me.MatchedText = matchedText
            Me.Entry = entry
            Me.Sense = sense
            Me.Term = term
            If term Is Nothing Then
                TranslationLanguage = entry.Source.TermLanguage
                Translations = entry.Senses.SelectMany(Function(s) s.Terms).Select(Function(t) t.DisplayText).Distinct().ToArray()
            Else
                TranslationLanguage = entry.Source.HeadwordLanguage
                Translations = {entry.DisplayText}
            End If
        End Sub

        ''' <summary>How well the entry matches the search text.</summary>
        Public ReadOnly Property Kind As MatchKind

        ''' <summary>The text in the dictionary that matched.</summary>
        Public ReadOnly Property MatchedText As String

        ''' <summary>The translations of the entry, in <see cref="TranslationLanguage"/>.</summary>
        Public ReadOnly Property Translations As IReadOnlyList(Of String)
        ''' <summary>The language of <see cref="Translations"/>.</summary>
        Public ReadOnly Property TranslationLanguage As DictionaryLanguage

        ''' <summary>The full entry, with speech levels, examples and so on.</summary>
        Public ReadOnly Property Entry As DictionaryEntry

        ''' <summary>The sense that matched, or Nothing when the headword matched.</summary>
        Public ReadOnly Property Sense As DictionarySense

        ''' <summary>The term that matched, or Nothing when the headword matched.</summary>
        Public ReadOnly Property Term As DictionaryTerm

        ''' <summary>The dictionary the entry comes from. Show its name together with the result.</summary>
        Public ReadOnly Property Source As DictionarySource
            Get
                Return Entry.Source
            End Get
        End Property

        ''' <summary>Returns the matched text, its translations and the source on one line.</summary>
        ''' <returns>For example "tidur = saré (NusaX)".</returns>
        Public Overrides Function ToString() As String
            Return $"{MatchedText} = {String.Join(", ", Translations)} ({Source})"
        End Function

    End Class

End Namespace
