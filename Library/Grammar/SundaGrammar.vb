Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports SundaNET.Kamus

Namespace Gramatika

    ''' <summary>What <see cref="SundaGrammar"/> can explain.</summary>
    Public Enum GrammarTopic
        ''' <summary>Kecap barang.</summary>
        Nouns
        ''' <summary>Kecap sulur.</summary>
        Pronouns
        ''' <summary>Kecap pagawéan.</summary>
        Verbs
        ''' <summary>Kecap sipat.</summary>
        Adjectives
        ''' <summary>Adverbs.</summary>
        Adverbs
        ''' <summary>Kecap bilangan.</summary>
        Numerals
        ''' <summary>Short words that connect or stress others.</summary>
        Particles
        ''' <summary>Kecap anteuran, the short words that lead into a verb, as gék in gék diuk.</summary>
        LeadWords
        ''' <summary>Prefixes, suffixes, and combinations of them. Infixes are under <see cref="Plurals"/>.</summary>
        Affixes
        ''' <summary>The infixes -ar- and -al-.</summary>
        Plurals
        ''' <summary>Kecap rajékan: words made by repeating (part of) a word.</summary>
        Reduplication
        ''' <summary>Word order, and kinds of sentences.</summary>
        Sentences
    End Enum

    ''' <summary>Explains Sundanese grammar. Word classes come with random examples from the dictionaries.</summary>
    ''' <remarks>
    ''' The dictionaries are read when examples are first needed, which takes about a second, so keep the instance.
    ''' It is not safe to use from several threads at once.
    ''' </remarks>
    Public NotInheritable Class SundaGrammar

        ''' <summary>Longer meanings are descriptions rather than translations.</summary>
        Private Const MaximumMeaningLength As Integer = 50

        ''' <summary>The topics about a word class, with its name in <see cref="DictionaryEntry.PartOfSpeech"/>.</summary>
        Private Shared ReadOnly WordClasses As New Dictionary(Of GrammarTopic, String) From {
            {GrammarTopic.Nouns, "n"}, {GrammarTopic.Pronouns, "pron"}, {GrammarTopic.Verbs, "v"}, {GrammarTopic.Adjectives, "a"},
            {GrammarTopic.Adverbs, "adv"}, {GrammarTopic.Numerals, "num"}, {GrammarTopic.Particles, "p"}}

        Private ReadOnly random As Random
        Private ReadOnly texts As Lazy(Of TeachingTexts)

        ''' <summary>Prepares the explanations. The dictionaries are not read yet.</summary>
        ''' <param name="dictionary">Where examples come from; by default every dictionary that comes with the library.</param>
        ''' <param name="random">Pass a seeded one to get the same examples again.</param>
        Public Sub New(Optional dictionary As SundaDictionary = Nothing, Optional random As Random = Nothing)
            Me.random = If(random, New Random())
            texts = New Lazy(Of TeachingTexts)(Function() New TeachingTexts(If(dictionary, New SundaDictionary())),
                                               LazyThreadSafetyMode.None)
        End Sub

        ''' <summary>Explains a topic.</summary>
        ''' <param name="topic">What to explain.</param>
        ''' <param name="language">The language of the text, and of the meanings in the examples.</param>
        ''' <param name="exampleCount">
        ''' How many words to add from the dictionaries, different ones each time. Only word classes have them; there are fewer
        ''' when the dictionaries do not have enough.
        ''' </param>
        ''' <returns>The explanation, with examples at the end if there are any.</returns>
        ''' <exception cref="ArgumentOutOfRangeException"><paramref name="exampleCount"/> is negative, or another value is unknown.</exception>
        Public Function Explain(topic As GrammarTopic, language As ExplanationLanguage, Optional exampleCount As Integer = 5) As Explanation
            ArgumentOutOfRangeException.ThrowIfNegative(exampleCount)
            Dim markdown = Explanation.ReadMarkdown("Grammar", topic.ToString(), language)
            Dim examples = GetExamples(topic, language, exampleCount)
            If examples.Count > 0 Then
                markdown &= vbLf & vbLf & If(language = ExplanationLanguage.Indonesian, "## Contoh dari kamus", "## Examples from the dictionaries") &
                    vbLf & vbLf & String.Join(vbLf, examples.Select(Function(t) $"- *{t.Latin}*: {t.Meaning} ({t.Source.Name})"))
            End If
            Return New Explanation(markdown, language)
        End Function

        Private Function GetExamples(topic As GrammarTopic, language As ExplanationLanguage, count As Integer) As IReadOnlyList(Of TeachingText)
            Dim wordClass As String = Nothing
            If count = 0 OrElse Not WordClasses.TryGetValue(topic, wordClass) Then Return {}

            Dim meaningLanguage = If(language = ExplanationLanguage.Indonesian, DictionaryLanguage.Indonesian, DictionaryLanguage.English)
            Dim candidates = texts.Value.Words.
                Where(Function(t) t.PartOfSpeech = wordClass AndAlso t.MeaningLanguage = meaningLanguage AndAlso
                          t.Meaning IsNot Nothing AndAlso t.Meaning.Length <= MaximumMeaningLength AndAlso
                          Not t.Meaning.Equals(t.Latin.Replace("é"c, "e"c), StringComparison.OrdinalIgnoreCase)).
                DistinctBy(Function(t) t.Latin.ToLowerInvariant()).ToArray()
            random.Shuffle(candidates)
            Return candidates.Take(count).ToArray()
        End Function

    End Class

End Namespace
