Option Strict On

Imports System.Collections.Generic

Namespace Kamus

    ''' <summary>
    ''' A two-way Sundanese–Indonesian dictionary: two books from Balai Bahasa Provinsi Jawa Barat, plus NusaX.
    ''' </summary>
    ''' <remarks>The books may be used here as long as they are not resold and their PDFs are not distributed.</remarks>
    Public Class SundaIndoDictionary
        Inherits SundaDictionary

        ''' <param name="folder">The folder with the JSON files; by default Data/Kamus next to the application.</param>
        Public Sub New(Optional folder As String = Nothing)
            MyBase.New({DictionarySource.IndonesiaSunda, DictionarySource.UkuranSundaIndonesia, DictionarySource.NusaX}, folder)
        End Sub

        ''' <summary>Finds the Indonesian for a Sundanese word or phrase.</summary>
        Public Function SearchSundanese(text As String) As IReadOnlyList(Of SearchResult)
            Return Search(text, DictionaryLanguage.Sundanese)
        End Function

        ''' <summary>Finds the Sundanese for an Indonesian word or phrase.</summary>
        Public Function SearchIndonesian(text As String) As IReadOnlyList(Of SearchResult)
            Return Search(text, DictionaryLanguage.Indonesian)
        End Function

    End Class

End Namespace
