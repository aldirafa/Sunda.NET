Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports SundaNET.Kamus

Namespace Serapan

    ''' <summary>What <see cref="SundaLoanwords"/> can explain.</summary>
    Public Enum LoanwordTopic
        ''' <summary>The languages Sundanese borrowed from.</summary>
        Origins
        ''' <summary>How sounds changed, such as f to p and z to j.</summary>
        SoundChanges
        ''' <summary>How loanwords are written.</summary>
        Spelling
        ''' <summary>Affixes and reduplication on loanwords.</summary>
        WordForms
        ''' <summary>Loanwords that came to mean something else.</summary>
        MeaningShifts
        ''' <summary>Which form to use when a loanword has several.</summary>
        StandardForms
    End Enum

    ''' <summary>Explains Sundanese loanwords. The topic about origins comes with random examples from Wiktionary.</summary>
    ''' <remarks>
    ''' The dictionaries are read when examples are first needed, which takes about a second, so keep the instance.
    ''' It is not safe to use from several threads at once.
    ''' </remarks>
    Public NotInheritable Class SundaLoanwords

        ''' <summary>Longer meanings are descriptions rather than translations.</summary>
        Private Const MaximumMeaningLength As Integer = 50

        ''' <summary>The languages examples are given for, by their name in Wiktionary, with their Indonesian name.</summary>
        Private Shared ReadOnly LanguageNames As New Dictionary(Of String, String) From {
            {"Arabic", "Arab"}, {"Dutch", "Belanda"}, {"Hokkien", "Hokkien"}, {"Javanese", "Jawa"}, {"Malay", "Melayu"},
            {"Old Javanese", "Jawa Kuna"}, {"Persian", "Persia"}, {"Portuguese", "Portugis"}, {"Sanskrit", "Sanskerta"}, {"Tamil", "Tamil"}}

        ''' <summary>
        ''' An etymology that starts with the language and the original word: "Borrowed from Dutch ijs." or, in another script,
        ''' "From Arabic عِلْم (ʕilm)." Those that start with "Perhaps" or the like do not match, nor do compounds and phrases.
        ''' </summary>
        Private Shared ReadOnly EtymologyPattern As New Regex(
            "^(?!.*\+)(?:Borrowed from|Learned borrowing from|From|Ultimately from) (?<language>" & String.Join("|", LanguageNames.Keys) & ") " &
            "(?:(?<word>[\p{IsBasicLatin}\p{IsLatin-1Supplement}\p{IsLatinExtended-A}\p{IsLatinExtendedAdditional}-[\s.,;:()/]]+)(?= ?[(.,;]| from |$)|" &
            "[^\s(]+(?: /[^\s(]+)? \((?<word>[^\s\u201C\u201D(),]+)[,)])", RegexOptions.CultureInvariant)

        Private ReadOnly random As Random
        Private ReadOnly loanwords As Lazy(Of IReadOnlyList(Of Loanword))

        ''' <summary>Prepares the explanations. The dictionaries are not read yet.</summary>
        ''' <param name="dictionary">Where examples come from; by default every dictionary that comes with the library.</param>
        ''' <param name="random">Pass a seeded one to get the same examples again.</param>
        Public Sub New(Optional dictionary As SundaDictionary = Nothing, Optional random As Random = Nothing)
            Me.random = If(random, New Random())
            loanwords = New Lazy(Of IReadOnlyList(Of Loanword))(Function() FindLoanwords(If(dictionary, New SundaDictionary())),
                                                                LazyThreadSafetyMode.None)
        End Sub

        ''' <summary>Explains a topic.</summary>
        ''' <param name="topic">What to explain.</param>
        ''' <param name="language">The language of the text. Meanings of examples are only given in English.</param>
        ''' <param name="exampleCount">
        ''' How many words to add from the dictionaries, different ones each time. Only <see cref="LoanwordTopic.Origins"/> has them.
        ''' </param>
        ''' <returns>The explanation, with examples at the end if there are any.</returns>
        ''' <exception cref="ArgumentOutOfRangeException"><paramref name="exampleCount"/> is negative, or another value is unknown.</exception>
        Public Function Explain(topic As LoanwordTopic, language As ExplanationLanguage, Optional exampleCount As Integer = 5) As Explanation
            ArgumentOutOfRangeException.ThrowIfNegative(exampleCount)
            Dim markdown = Explanation.ReadMarkdown("Loanwords", topic.ToString(), language)
            If topic = LoanwordTopic.Origins AndAlso exampleCount > 0 Then
                Dim isIndonesian = language = ExplanationLanguage.Indonesian
                ' Wiktionary only has English meanings, so the Indonesian text leaves them out.
                Dim lines = GetExamples(exampleCount).Select(
                    Function(w) If(isIndonesian,
                                   $"- *{w.Text.Latin}*: dari bahasa {LanguageNames(w.Language)} {w.OriginalWord} ({w.Text.Source.Name})",
                                   $"- *{w.Text.Latin}*: {w.Text.Meaning.TrimEnd("."c)}, from {w.Language} {w.OriginalWord} ({w.Text.Source.Name})")).ToArray()
                If lines.Length > 0 Then
                    markdown &= vbLf & vbLf & If(isIndonesian, "## Contoh dari kamus", "## Examples from the dictionaries") &
                        vbLf & vbLf & String.Join(vbLf, lines)
                End If
            End If
            Return New Explanation(markdown, language)
        End Function

        ''' <summary>Picks words at random, from as many languages as possible.</summary>
        Private Function GetExamples(count As Integer) As IEnumerable(Of Loanword)
            Dim candidates = loanwords.Value.ToArray()
            random.Shuffle(candidates)
            Return candidates.GroupBy(Function(w) w.Language).
                SelectMany(Function(g) g.Select(Function(w, index) (Word:=w, Index:=index))).
                OrderBy(Function(x) x.Index).Take(count).Select(Function(x) x.Word)
        End Function

        Private Shared Function FindLoanwords(dictionary As SundaDictionary) As IReadOnlyList(Of Loanword)
            Return New TeachingTexts(dictionary).Words.Where(Function(t) t.Etymology IsNot Nothing AndAlso t.Meaning IsNot Nothing AndAlso
                                                                    t.Meaning.Length <= MaximumMeaningLength).
                Select(Function(t) (Text:=t, Match:=EtymologyPattern.Match(t.Etymology))).Where(Function(x) x.Match.Success).
                Select(Function(x) New Loanword(x.Text, x.Match.Groups("language").Value, x.Match.Groups("word").Value)).
                DistinctBy(Function(w) w.Text.Latin.ToLowerInvariant()).ToArray()
        End Function

        Private NotInheritable Class Loanword

            Public Sub New(text As TeachingText, language As String, originalWord As String)
                Me.Text = text
                Me.Language = language
                Me.OriginalWord = originalWord
            End Sub

            Public ReadOnly Property Text As TeachingText
            Public ReadOnly Property Language As String
            Public ReadOnly Property OriginalWord As String

        End Class

    End Class

End Namespace
