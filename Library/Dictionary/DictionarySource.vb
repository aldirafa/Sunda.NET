Option Strict On

Imports System.Collections.Generic

Namespace Kamus

    ''' <summary>The languages of the dictionaries.</summary>
    Public Enum DictionaryLanguage
        ''' <summary>Sundanese, in Latin letters or in Sundanese script.</summary>
        Sundanese
        ''' <summary>Indonesian.</summary>
        Indonesian
        ''' <summary>English.</summary>
        English
    End Enum

    ''' <summary>One of the dictionaries behind the search results. Show its name when showing its content.</summary>
    Public NotInheritable Class DictionarySource

        ''' <summary>Kamus Indonesia-Sunda-Cerbon (2022), without its Cirebonese column. The largest source; from Indonesian.</summary>
        Public Shared ReadOnly Property IndonesiaSunda As New DictionarySource(
            "Kamus Indonesia-Sunda-Cerbon", "Balai Bahasa Provinsi Jawa Barat; not for sale",
            "https://repositori.kemendikdasmen.go.id/34665/",
            "kamus-indonesia-sunda.json", DictionaryLanguage.Indonesian, DictionaryLanguage.Sundanese)

        ''' <summary>Kamus Ukuran Sunda-Indonesia (2022): words about size, quantity, distance and time; from Sundanese.</summary>
        Public Shared ReadOnly Property UkuranSundaIndonesia As New DictionarySource(
            "Kamus Ukuran Sunda-Indonesia", "Balai Bahasa Provinsi Jawa Barat; not for sale",
            "https://repositori.kemendikdasmen.go.id/34569/",
            "kamus-ukuran-sunda-indonesia.json", DictionaryLanguage.Sundanese, DictionaryLanguage.Indonesian)

        ''' <summary>The Sundanese word list of the NusaX project; from Indonesian.</summary>
        Public Shared ReadOnly Property NusaX As New DictionarySource(
            "NusaX", "CC BY-SA",
            "https://github.com/IndoNLP/nusax",
            "nusax-indonesia-sunda.json", DictionaryLanguage.Indonesian, DictionaryLanguage.Sundanese)

        ''' <summary>The Sundanese entries of the English Wiktionary, by way of Kaikki; from Sundanese to English.</summary>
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

        ''' <summary>The name to show next to content from this source.</summary>
        Public ReadOnly Property Name As String
        ''' <summary>The terms of the source in short. LICENSE-DATA.md, next to the files, has the details.</summary>
        Public ReadOnly Property License As String
        ''' <summary>The web page of the source.</summary>
        Public ReadOnly Property Url As String
        ''' <summary>The name of the JSON file.</summary>
        Public ReadOnly Property FileName As String

        ''' <summary>The language of <see cref="DictionaryEntry.Headword"/>.</summary>
        Public ReadOnly Property HeadwordLanguage As DictionaryLanguage

        ''' <summary>The language of <see cref="DictionaryTerm.Text"/>.</summary>
        Public ReadOnly Property TermLanguage As DictionaryLanguage

        ''' <summary>Returns <see cref="Name"/>.</summary>
        ''' <returns>The name of the source.</returns>
        Public Overrides Function ToString() As String
            Return Name
        End Function

    End Class

End Namespace
