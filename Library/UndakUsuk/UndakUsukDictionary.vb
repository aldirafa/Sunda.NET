Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq

Namespace UndakUsuk

    ''' <summary>The levels of undak-usuk, from rude to polite.</summary>
    Public Enum SpeechLevel
        ''' <summary>Rude, or among very close friends.</summary>
        Kasar
        ''' <summary>Everyday speech between equals.</summary>
        Loma
        ''' <summary>Polite speech about oneself (lemes keur sorangan).</summary>
        LemesForSelf
        ''' <summary>Polite speech about someone respected (lemes keur batur).</summary>
        LemesForOthers
    End Enum

    ''' <summary>One meaning with its words at each level.</summary>
    Public NotInheritable Class UndakUsukEntry

        Private ReadOnly words As IReadOnlyDictionary(Of SpeechLevel, IReadOnlyList(Of String))

        Friend Sub New(meanings As IReadOnlyList(Of String), words As IReadOnlyDictionary(Of SpeechLevel, IReadOnlyList(Of String)),
                       isReviewed As Boolean, note As String)
            Me.Meanings = meanings
            Me.words = words
            Me.IsReviewed = isReviewed
            Me.Note = note
        End Sub

        ''' <summary>The meanings in Indonesian.</summary>
        Public ReadOnly Property Meanings As IReadOnlyList(Of String)

        ''' <summary>Whether a native speaker has checked the entry.</summary>
        Public ReadOnly Property IsReviewed As Boolean

        ''' <summary>A remark in Indonesian, or Nothing.</summary>
        Public ReadOnly Property Note As String

        ''' <summary>The words at a level; empty when that level has no word of its own.</summary>
        ''' <param name="level">The speech level.</param>
        ''' <returns>The words, in the order of the list.</returns>
        Public Function GetWords(level As SpeechLevel) As IReadOnlyList(Of String)
            Return words(level)
        End Function

        ''' <summary>Every level a word belongs to. Many polite words serve both for oneself and for others.</summary>
        ''' <param name="word">A Sundanese word, with é written out.</param>
        ''' <returns>The levels from rude to polite; empty when the entry does not have the word.</returns>
        Public Function GetLevels(word As String) As IReadOnlyList(Of SpeechLevel)
            ArgumentNullException.ThrowIfNull(word)
            Return words.Where(Function(p) p.Value.Contains(word.Trim(), StringComparer.OrdinalIgnoreCase)).
                Select(Function(p) p.Key).Order().ToList().AsReadOnly()
        End Function

    End Class

    ''' <summary>
    ''' Finds the kasar, loma, and lemes words for one meaning. The list is written for this library and covers common words
    ''' only; for others, see <see cref="Kamus.DictionaryTerm.Register"/>.
    ''' </summary>
    Public NotInheritable Class UndakUsukDictionary

        ''' <summary>Reads the list that is embedded in the library.</summary>
        Public Sub New()
            Using stream = GetType(UndakUsukDictionary).Assembly.GetManifestResourceStream("undak-usuk.csv"),
                  reader As New StreamReader(stream)
                Dim lines = reader.ReadToEnd().Split({vbCr(0), vbLf(0)}, StringSplitOptions.RemoveEmptyEntries)
                Entries = lines.Skip(1).Select(AddressOf ReadEntry).ToList().AsReadOnly()
            End Using
        End Sub

        ''' <summary>Every entry in the list.</summary>
        Public ReadOnly Property Entries As IReadOnlyList(Of UndakUsukEntry)

        ''' <summary>Finds the entries that have a Sundanese word at any level. é has to be written.</summary>
        ''' <param name="word">A Sundanese word; capitals do not matter.</param>
        ''' <returns>The entries; empty when there are none.</returns>
        Public Function FindSundanese(word As String) As IReadOnlyList(Of UndakUsukEntry)
            Return Entries.Where(Function(e) e.GetLevels(word).Count > 0).ToList().AsReadOnly()
        End Function

        ''' <summary>Finds the entries with an Indonesian meaning.</summary>
        ''' <param name="meaning">An Indonesian word; capitals do not matter.</param>
        ''' <returns>The entries; empty when there are none.</returns>
        Public Function FindIndonesian(meaning As String) As IReadOnlyList(Of UndakUsukEntry)
            ArgumentNullException.ThrowIfNull(meaning)
            Return Entries.Where(Function(e) e.Meanings.Contains(meaning.Trim(), StringComparer.OrdinalIgnoreCase)).ToList().AsReadOnly()
        End Function

        ''' <summary>The file has no quoted fields; alternatives are separated by semicolons.</summary>
        Private Shared Function ReadEntry(line As String) As UndakUsukEntry
            Dim fields = line.Split(","c)
            If fields.Length <> 7 Then Throw New InvalidDataException($"Expected 7 fields: {line}")
            Dim words As New Dictionary(Of SpeechLevel, IReadOnlyList(Of String)) From {
                {SpeechLevel.Kasar, ReadList(fields(1))}, {SpeechLevel.Loma, ReadList(fields(2))},
                {SpeechLevel.LemesForSelf, ReadList(fields(3))}, {SpeechLevel.LemesForOthers, ReadList(fields(4))}}
            Return New UndakUsukEntry(ReadList(fields(0)), words, fields(5) = "ya", If(fields(6) = "", Nothing, fields(6)))
        End Function

        Private Shared Function ReadList(field As String) As IReadOnlyList(Of String)
            Return Array.AsReadOnly(field.Split(";"c, StringSplitOptions.RemoveEmptyEntries Or StringSplitOptions.TrimEntries))
        End Function

    End Class

End Namespace
