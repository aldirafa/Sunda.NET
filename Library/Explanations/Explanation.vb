Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>The languages explanations are written in.</summary>
Public Enum ExplanationLanguage
    ''' <summary>Indonesian.</summary>
    Indonesian
    ''' <summary>English.</summary>
    English
End Enum

''' <summary>A short text about a topic, as Markdown or as plain text.</summary>
Public NotInheritable Class Explanation

    Private Shared ReadOnly EmphasisPattern As New Regex("(\*\*|\*)(.+?)\1", RegexOptions.CultureInvariant)

    Private ReadOnly markdown As String

    Friend Sub New(markdown As String, language As ExplanationLanguage)
        Me.markdown = markdown.ReplaceLineEndings(vbLf).Trim()
        Me.Language = language
        Title = RemoveEmphasis(Me.markdown.Split(vbLf(0))(0).TrimStart("#"c, " "c))
    End Sub

    ''' <summary>The title, without markup.</summary>
    Public ReadOnly Property Title As String
    ''' <summary>The language the text is written in.</summary>
    Public ReadOnly Property Language As ExplanationLanguage

    ''' <summary>Returns the text as Markdown. Sundanese is in italics; tables follow the GitHub style.</summary>
    ''' <returns>The whole text, starting with the title as a heading.</returns>
    Public Function ToMarkdown() As String
        Return markdown.ReplaceLineEndings()
    End Function

    ''' <summary>Returns the text without markup. Headings are underlined and table columns are aligned with spaces.</summary>
    ''' <returns>The whole text, starting with the title.</returns>
    Public Function ToPlainText() As String
        Dim result As New StringBuilder()
        Dim lines = markdown.Split(vbLf(0))
        Dim i = 0
        While i < lines.Length
            If lines(i).StartsWith("|"c) Then
                Dim rows = lines.Skip(i).TakeWhile(Function(line) line.StartsWith("|"c)).ToArray()
                AppendTable(result, rows)
                i += rows.Length
            Else
                Dim text = RemoveEmphasis(lines(i).TrimStart("#"c).TrimStart())
                result.AppendLine(text)
                If lines(i).StartsWith("#"c) Then result.AppendLine(New String(If(lines(i).StartsWith("##"), "-"c, "="c), text.Length))
                i += 1
            End If
        End While
        Return result.ToString().TrimEnd()
    End Function

    ''' <summary>Returns <see cref="Title"/>.</summary>
    ''' <returns>The title.</returns>
    Public Overrides Function ToString() As String
        Return Title
    End Function

    ''' <summary>Reads a text that is embedded in the library.</summary>
    Friend Shared Function ReadMarkdown(folder As String, topic As String, language As ExplanationLanguage) As String
        Dim code As String
        Select Case language
            Case ExplanationLanguage.Indonesian : code = "id"
            Case ExplanationLanguage.English : code = "en"
            Case Else : Throw New ArgumentOutOfRangeException(NameOf(language))
        End Select

        Dim stream = GetType(Explanation).Assembly.GetManifestResourceStream($"{folder}.{code}.{topic}")
        If stream Is Nothing Then Throw New ArgumentOutOfRangeException(NameOf(topic))
        Using reader As New StreamReader(stream)
            Return reader.ReadToEnd().TrimEnd()
        End Using
    End Function

    ''' <summary>Writes a table row by row; the line under the header is left out.</summary>
    Private Shared Sub AppendTable(result As StringBuilder, rows As IEnumerable(Of String))
        Dim cells = rows.Where(Function(row, index) index <> 1).
            Select(Function(row) row.Trim("|"c).Split("|"c).Select(Function(cell) RemoveEmphasis(cell.Trim())).ToArray()).ToArray()
        Dim widths = Enumerable.Range(0, cells(0).Length).Select(Function(column) cells.Max(Function(row) row(column).Length)).ToArray()
        For Each row In cells
            result.AppendLine(String.Join("  ", row.Select(Function(cell, column) cell.PadRight(widths(column)))).TrimEnd())
        Next
    End Sub

    Private Shared Function RemoveEmphasis(text As String) As String
        Return EmphasisPattern.Replace(text, "$2")
    End Function

End Class
