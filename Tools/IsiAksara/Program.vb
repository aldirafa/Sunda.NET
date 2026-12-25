Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports SundaNET.Aksara
Imports SundaNET.Kamus

''' <summary>
''' Fills in the Sundanese script that Wiktionary lacks, and marks it with "aksaraGenerated".
''' Usage: dotnet run --project Tools/IsiAksara -- Library/Dictionary/Data/wiktionary-sunda-inggris.json
''' Running it again refreshes the generated spellings; those from Wiktionary are never touched.
''' </summary>
Module Program

    ' Each entry is one line. A quote inside a JSON string is escaped, so these only match real properties.
    Private ReadOnly Generated As New Regex("""aksara"": \[""[^""]*""\], ""aksaraGenerated"": true, ")
    Private ReadOnly Senses As New Regex("""senses"": \[")

    Private ReadOnly Converter As New SundaConverter()

    Function Main(args As String()) As Integer
        If args.Length <> 1 Then
            Console.Error.WriteLine("Usage: IsiAksara <wiktionary-sunda-inggris.json>")
            Return 1
        End If
        Console.OutputEncoding = Text.Encoding.UTF8

        Dim options As New JsonSerializerOptions(JsonSerializerDefaults.Web)
        Dim lines = File.ReadAllLines(args(0))
        Dim filled = 0
        Dim skipped As New List(Of String)

        For i = 0 To lines.Length - 1
            If Not lines(i).StartsWith("{"c) Then Continue For
            Dim line = Generated.Replace(lines(i), "")
            Dim entry = JsonSerializer.Deserialize(Of DictionaryEntry)(line.TrimEnd(","c), options)
            If entry.Aksara.Count = 0 Then
                If HasDoubtfulSpelling(entry) Then
                    skipped.Add(entry.Headword)
                Else
                    Dim aksara = JsonSerializer.Serialize(Converter.ToSunda(entry.DisplayText),
                        New JsonSerializerOptions With {.Encoder = Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping})
                    line = Senses.Replace(line, $"""aksara"": [{aksara}], ""aksaraGenerated"": true, $0", 1)
                    filled += 1
                End If
            End If
            lines(i) = line
        Next

        File.WriteAllText(args(0), String.Join(vbLf, lines) & vbLf)
        Console.WriteLine($"{filled} filled, {skipped.Count} skipped: {String.Join(", ", skipped)}")
        Return 0
    End Function

    ''' <summary>The headword is known, or suspected, to lack an é, which would make the script wrong.</summary>
    Private Function HasDoubtfulSpelling(entry As DictionaryEntry) As Boolean
        Return entry.SpellingCandidate IsNot Nothing OrElse
            entry.Senses.SelectMany(Function(s) s.RefersTo).Any(
                Function(r) r <> entry.DisplayText AndAlso r.Replace("é"c, "e"c) = entry.DisplayText.Replace("é"c, "e"c))
    End Function

End Module
