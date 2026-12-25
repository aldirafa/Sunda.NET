Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports SundaNET.Aksara

Namespace Kamus

    ''' <summary>
    ''' Searches one or more dictionaries at once, in either direction. Results are never merged: each names its source.
    ''' </summary>
    ''' <remarks>
    ''' Creating an instance reads and indexes the files, so keep it and share it. Searching is safe from several threads.
    ''' </remarks>
    Public Class SundaDictionary

        Private Shared ReadOnly JsonOptions As New JsonSerializerOptions(JsonSerializerDefaults.Web)
        Private Shared ReadOnly Converter As New SundaConverter()

        Private ReadOnly indexes As New Dictionary(Of DictionaryLanguage, SearchIndex)

        ''' <summary>Loads every dictionary from the folder that is copied next to the application.</summary>
        Public Sub New()
            Me.New(DictionarySource.All)
        End Sub

        ''' <param name="sources">The dictionaries to load. Their order ranks equally good results.</param>
        ''' <param name="folder">The folder with the JSON files; by default Data/Kamus next to the application.</param>
        Public Sub New(sources As IEnumerable(Of DictionarySource), Optional folder As String = Nothing)
            ArgumentNullException.ThrowIfNull(sources)

            Me.Sources = sources.Distinct().ToList().AsReadOnly()
            folder = If(folder, Path.Combine(AppContext.BaseDirectory, "Data", "Kamus"))
            For Each language In [Enum].GetValues(Of DictionaryLanguage)()
                indexes.Add(language, New SearchIndex(language))
            Next

            Dim allEntries As New List(Of DictionaryEntry)
            For Each source In Me.Sources
                Using file = IO.File.OpenRead(Path.Combine(folder, source.FileName))
                    For Each entry In JsonSerializer.Deserialize(Of List(Of DictionaryEntry))(file, JsonOptions)
                        entry.Source = source
                        allEntries.Add(entry)
                        AddToIndex(entry)
                    Next
                End Using
            Next
            Entries = allEntries.AsReadOnly()
        End Sub

        Public ReadOnly Property Sources As IReadOnlyList(Of DictionarySource)

        ''' <summary>Every entry, in the order of the sources.</summary>
        Public ReadOnly Property Entries As IReadOnlyList(Of DictionaryEntry)

        ''' <summary>Finds a word or phrase, best matches first.</summary>
        ''' <param name="text">
        ''' The text to find. Sundanese may be typed without é, or in Sundanese script.
        ''' </param>
        ''' <param name="language">The language of <paramref name="text"/>.</param>
        ''' <returns>
        ''' At most one result per entry. Common words give many <see cref="MatchKind.WithinText"/> results at the end of the list.
        ''' </returns>
        Public Function Search(text As String, language As DictionaryLanguage) As IReadOnlyList(Of SearchResult)
            ArgumentNullException.ThrowIfNull(text)

            Dim index As SearchIndex = Nothing
            If Not indexes.TryGetValue(language, index) Then Throw New ArgumentOutOfRangeException(NameOf(language))
            If language = DictionaryLanguage.Sundanese Then text = Converter.ToLatin(text)

            Dim hits = index.Find(text)
            For Each reference In hits.
                Where(Function(h) h.Kind < MatchKind.WithinText AndAlso h.Candidate.Term Is Nothing).
                SelectMany(Function(h) h.Candidate.Entry.Senses).
                SelectMany(Function(s) s.RefersTo).Distinct().ToArray()

                hits.AddRange(index.Find(reference).
                    Where(Function(h) h.Kind = MatchKind.Exact AndAlso h.Candidate.Term Is Nothing).
                    Select(Function(h) (MatchKind.Reference, h.Candidate)))
            Next

            ' Both sorts are stable, so ties keep the order of the sources.
            Return hits.
                OrderBy(Function(h) h.Kind).
                ThenBy(Function(h) If(h.Kind = MatchKind.WithinText, h.Candidate.WordCount, 0)).
                DistinctBy(Function(h) h.Candidate.Entry).
                Select(Function(h) New SearchResult(h.Kind, h.Candidate.Text, h.Candidate.Entry, h.Candidate.Sense, h.Candidate.Term)).
                ToArray()
        End Function

        Private Sub AddToIndex(entry As DictionaryEntry)
            Dim headwords = indexes(entry.Source.HeadwordLanguage)
            headwords.Add(New SearchCandidate(entry.DisplayText, entry))
            For Each value In entry.Forms.Concat(GetMisspelling(entry.DisplayText, entry.Headword))
                headwords.Add(New SearchCandidate(value, entry, isForm:=True))
            Next

            Dim terms = indexes(entry.Source.TermLanguage)
            For Each sense In entry.Senses.Where(Function(s) s.RefersTo.Count = 0)
                For Each term In sense.Terms
                    terms.Add(New SearchCandidate(term.DisplayText, entry, sense:=sense, term:=term))
                    For Each value In GetMisspelling(term.DisplayText, term.Text)
                        terms.Add(New SearchCandidate(value, entry, isForm:=True, sense:=sense, term:=term))
                    Next
                Next
            Next
        End Sub

        ''' <summary>
        ''' The original text when its letters differ from the corrected one, so that it can still be found.
        ''' Missing accents need no extra text, because the search ignores them anyway.
        ''' </summary>
        Private Shared Function GetMisspelling(corrected As String, original As String) As String()
            Return If(SearchIndex.RemoveAccents(corrected) = SearchIndex.RemoveAccents(original), {}, {original})
        End Function

    End Class

End Namespace
