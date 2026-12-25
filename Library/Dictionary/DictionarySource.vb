Option Strict On

Imports System.Collections.Generic

Namespace Kamus

    Public Enum DictionaryLanguage
        Sundanese
        Indonesian
        English
    End Enum

    ''' <summary>One of the dictionaries behind the search results. Show its name when showing its content.</summary>
    Public NotInheritable Class DictionarySource

        Public Shared ReadOnly Property IndonesiaSunda As New DictionarySource(
            "Kamus Indonesia-Sunda-Cerbon", "Balai Bahasa Provinsi Jawa Barat; not for sale",
            "https://repositori.kemendikdasmen.go.id/34665/",
            "kamus-indonesia-sunda.json", DictionaryLanguage.Indonesian, DictionaryLanguage.Sundanese)

        Public Shared ReadOnly Property UkuranSundaIndonesia As New DictionarySource(
            "Kamus Ukuran Sunda-Indonesia", "Balai Bahasa Provinsi Jawa Barat; not for sale",
            "https://repositori.kemendikdasmen.go.id/34569/",
            "kamus-ukuran-sunda-indonesia.json", DictionaryLanguage.Sundanese, DictionaryLanguage.Indonesian)

        Public Shared ReadOnly Property NusaX As New DictionarySource(
            "NusaX", "CC BY-SA",
            "https://github.com/IndoNLP/nusax",
            "nusax-indonesia-sunda.json", DictionaryLanguage.Indonesian, DictionaryLanguage.Sundanese)

        Public Shared ReadOnly Property Wiktionary As New DictionarySource(
            "Wiktionary", "CC BY-SA 4.0",
            "https://kaikki.org/dictionary/Sundanese/index.html",
            "wiktionary-sunda-inggris.json", DictionaryLanguage.Sundanese, DictionaryLanguage.English)

        ''' <summary>Every source, in the order used to rank equally good results.</summary>
        Public Shared ReadOnly Property All As IReadOnlyList(Of DictionarySource) =
            Array.AsReadOnly({IndonesiaSunda, UkuranSundaIndonesia, NusaX, Wiktionary})

        Private Sub New(name As String, license As String, url As String, fileName As String,
                        headwordLanguage As DictionaryLanguage, termLanguage As DictionaryLanguage)
            Me.Name = name
            Me.License = license
            Me.Url = url
            Me.FileName = fileName
            Me.HeadwordLanguage = headwordLanguage
            Me.TermLanguage = termLanguage
        End Sub

        Public ReadOnly Property Name As String
        Public ReadOnly Property License As String
        Public ReadOnly Property Url As String
        Public ReadOnly Property FileName As String

        ''' <summary>The language of <see cref="DictionaryEntry.Headword"/>.</summary>
        Public ReadOnly Property HeadwordLanguage As DictionaryLanguage

        ''' <summary>The language of <see cref="DictionaryTerm.Text"/>.</summary>
        Public ReadOnly Property TermLanguage As DictionaryLanguage

        Public Overrides Function ToString() As String
            Return Name
        End Function

    End Class

End Namespace
