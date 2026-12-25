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

        Public ReadOnly Property Kind As MatchKind

        ''' <summary>The text in the dictionary that matched.</summary>
        Public ReadOnly Property MatchedText As String

        Public ReadOnly Property Translations As IReadOnlyList(Of String)
        Public ReadOnly Property TranslationLanguage As DictionaryLanguage

        ''' <summary>The full entry, with speech levels, examples and so on.</summary>
        Public ReadOnly Property Entry As DictionaryEntry

        ''' <summary>The sense that matched, or Nothing when the headword matched.</summary>
        Public ReadOnly Property Sense As DictionarySense

        ''' <summary>The term that matched, or Nothing when the headword matched.</summary>
        Public ReadOnly Property Term As DictionaryTerm

        Public ReadOnly Property Source As DictionarySource
            Get
                Return Entry.Source
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return $"{MatchedText} = {String.Join(", ", Translations)} ({Source})"
        End Function

    End Class

End Namespace
