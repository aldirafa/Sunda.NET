Option Strict On

Imports System.Collections.Generic

Namespace Kamus

    ''' <summary>
    ''' A two-way Sundanese–Indonesian dictionary: two books from Balai Bahasa Provinsi Jawa Barat, plus NusaX.
    ''' </summary>
    ''' <remarks>The books may be used here as long as they are not resold and their PDFs are not distributed.</remarks>
    Public Class SundaIndoDictionary
        Inherits SundaDictionary

        ''' <summary>Loads the three dictionaries.</summary>
        ''' <param name="folder">The folder with the JSON files; by default Data/Kamus next to the application.</param>
        ''' <exception cref="IO.IOException">A file is missing or cannot be read.</exception>
        Public Sub New(Optional folder As String = Nothing)
            MyBase.New({DictionarySource.IndonesiaSunda, DictionarySource.UkuranSundaIndonesia, DictionarySource.NusaX}, folder)
        End Sub

        ''' <summary>Finds the Indonesian for a Sundanese word or phrase.</summary>
        ''' <param name="text">A Sundanese word or phrase, with or without é, or in Sundanese script.</param>
        ''' <returns>At most one result per entry, best matches first.</returns>
        Public Function SearchSundanese(text As String) As IReadOnlyList(Of SearchResult)
            Return Search(text, DictionaryLanguage.Sundanese)
        End Function

        ''' <summary>Finds the Sundanese for an Indonesian word or phrase.</summary>
        ''' <param name="text">An Indonesian word or phrase.</param>
        ''' <returns>At most one result per entry, best matches first.</returns>
        Public Function SearchIndonesian(text As String) As IReadOnlyList(Of SearchResult)
            Return Search(text, DictionaryLanguage.Indonesian)
        End Function

    End Class

End Namespace
