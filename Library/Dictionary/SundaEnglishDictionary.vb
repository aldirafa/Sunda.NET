Option Strict On

Imports System.Collections.Generic

Namespace Kamus

    ''' <summary>A Sundanese–English dictionary from Wiktionary (https://kaikki.org/dictionary/Sundanese/index.html).</summary>
    ''' <remarks>
    ''' The source only goes from Sundanese to English. The other direction searches the definitions, so check
    ''' <see cref="SearchResult.Kind"/>: only an exact match is close to a translation.
    ''' </remarks>
    Public Class SundaEnglishDictionary
        Inherits SundaDictionary

        ''' <summary>Loads the dictionary.</summary>
        ''' <param name="folder">The folder with the JSON files; by default Data/Kamus next to the application.</param>
        ''' <exception cref="IO.IOException">A file is missing or cannot be read.</exception>
        Public Sub New(Optional folder As String = Nothing)
            MyBase.New({DictionarySource.Wiktionary}, folder)
        End Sub

        ''' <summary>Finds the English for a Sundanese word or phrase.</summary>
        ''' <param name="text">A Sundanese word or phrase, with or without é, or in Sundanese script.</param>
        ''' <returns>At most one result per entry, best matches first.</returns>
        Public Function SearchSundanese(text As String) As IReadOnlyList(Of SearchResult)
            Return Search(text, DictionaryLanguage.Sundanese)
        End Function

        ''' <summary>Finds Sundanese words whose English definition has a word or phrase.</summary>
        ''' <param name="text">An English word or phrase.</param>
        ''' <returns>At most one result per entry, best matches first.</returns>
        Public Function SearchEnglish(text As String) As IReadOnlyList(Of SearchResult)
            Return Search(text, DictionaryLanguage.English)
        End Function

    End Class

End Namespace
