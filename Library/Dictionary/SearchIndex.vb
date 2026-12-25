Option Strict On

Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions

Namespace Kamus

    ''' <summary>A text that can be found, with the place it came from.</summary>
    Friend NotInheritable Class SearchCandidate

        Public Sub New(text As String, entry As DictionaryEntry, Optional isForm As Boolean = False,
                       Optional sense As DictionarySense = Nothing, Optional term As DictionaryTerm = Nothing)
            Me.Text = text
            Me.Entry = entry
            Me.IsForm = isForm
            Me.Sense = sense
            Me.Term = term
        End Sub

        Public ReadOnly Property Text As String
        Public ReadOnly Property Entry As DictionaryEntry
        Public ReadOnly Property IsForm As Boolean
        Public ReadOnly Property Sense As DictionarySense
        Public ReadOnly Property Term As DictionaryTerm

        ''' <summary>The normalised text, first in full, then without brackets and leading English particles.</summary>
        Public Property Keys As String()
        Public Property FoldedKeys As String()
        Public Property WordCount As Integer

    End Class

    ''' <summary>Finds texts of one language by the words in them.</summary>
    Friend NotInheritable Class SearchIndex

        Private Shared ReadOnly WordPattern As New Regex("[\p{L}\p{M}\p{N}]+", RegexOptions.CultureInvariant)
        Private Shared ReadOnly BracketPattern As New Regex("\([^()]*\)", RegexOptions.CultureInvariant)
        Private Shared ReadOnly EnglishParticlePattern As New Regex("^(?:to|an?|the) ", RegexOptions.CultureInvariant)

        Private ReadOnly language As DictionaryLanguage
        Private ReadOnly candidatesByWord As New Dictionary(Of String, List(Of SearchCandidate))

        Public Sub New(language As DictionaryLanguage)
            Me.language = language
        End Sub

        Public Sub Add(candidate As SearchCandidate)
            candidate.Keys = GetKeys(candidate.Text)
            candidate.FoldedKeys = Array.ConvertAll(candidate.Keys, AddressOf RemoveAccents)
            If candidate.Keys.Length = 0 Then Return

            Dim words = candidate.FoldedKeys(0).Split(" "c)
            candidate.WordCount = words.Length
            For Each word In words.Distinct()
                Dim list As List(Of SearchCandidate) = Nothing
                If Not candidatesByWord.TryGetValue(word, list) Then
                    list = New List(Of SearchCandidate)
                    candidatesByWord.Add(word, list)
                End If
                list.Add(candidate)
            Next
        End Sub

        Public Function Find(text As String) As List(Of (Kind As MatchKind, Candidate As SearchCandidate))
            Dim hits As New List(Of (Kind As MatchKind, Candidate As SearchCandidate))
            Dim keys = GetKeys(text)
            If keys.Length = 0 Then Return hits

            ' The last key is the shortest one, so its words are in every candidate that can match.
            Dim foldedKeys = Array.ConvertAll(keys, AddressOf RemoveAccents)
            Dim shortest = foldedKeys.Last()
            Dim lists As New List(Of List(Of SearchCandidate))
            For Each word In shortest.Split(" "c)
                Dim list As List(Of SearchCandidate) = Nothing
                If Not candidatesByWord.TryGetValue(word, list) Then Return hits
                lists.Add(list)
            Next

            For Each candidate In lists.MinBy(Function(l) l.Count)
                If candidate.Keys.Intersect(keys).Any() Then
                    hits.Add((If(candidate.IsForm, MatchKind.Form, MatchKind.Exact), candidate))
                ElseIf candidate.FoldedKeys.Intersect(foldedKeys).Any() Then
                    hits.Add((If(candidate.IsForm, MatchKind.Form, MatchKind.AccentInsensitive), candidate))
                ElseIf $" {candidate.FoldedKeys(0)} ".Contains($" {shortest} ", StringComparison.Ordinal) Then
                    hits.Add((MatchKind.WithinText, candidate))
                End If
            Next
            Return hits
        End Function

        Private Function GetKeys(text As String) As String()
            Dim full = Normalize(text)
            Dim brief = Normalize(BracketPattern.Replace(text, " "))
            If language = DictionaryLanguage.English Then brief = EnglishParticlePattern.Replace(brief, "")
            Return {full, brief}.Where(Function(k) k <> "").Distinct().ToArray()
        End Function

        ''' <summary>Lowercase words separated by single spaces.</summary>
        Private Shared Function Normalize(text As String) As String
            Return String.Join(" "c, WordPattern.Matches(Compose(text, NormalizationForm.FormC).ToLowerInvariant()).Select(Function(m) m.Value))
        End Function

        Public Shared Function RemoveAccents(text As String) As String
            Return String.Concat(Compose(text, NormalizationForm.FormD).Where(
                Function(c) CharUnicodeInfo.GetUnicodeCategory(c) <> UnicodeCategory.NonSpacingMark))
        End Function

        Private Shared Function Compose(text As String, form As NormalizationForm) As String
            Try
                Return text.Normalize(form)
            Catch ex As ArgumentException
                Return text ' Broken surrogate pairs cannot be normalised.
            End Try
        End Function

    End Class

End Namespace
