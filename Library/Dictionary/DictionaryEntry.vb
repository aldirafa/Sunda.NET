Option Strict On

Imports System.Collections.Generic
Imports System.Text.Json.Serialization

Namespace Kamus

    ''' <summary>
    ''' A dictionary entry as stored in the JSON files; Dictionary/Data/README.md explains every field.
    ''' Lists are empty, and other properties Nothing, when the source has no such information.
    ''' </summary>
    Public Class DictionaryEntry

        ''' <summary>The dictionary this entry comes from. Show its name together with the entry.</summary>
        <JsonIgnore>
        Public Property Source As DictionarySource

        ''' <summary>A number that stays the same as long as the source file does. It is only unique within its source.</summary>
        Public Property Id As String
        ''' <summary>The word or phrase that is looked up, exactly as in the source. Show <see cref="DisplayText"/> instead.</summary>
        Public Property Headword As String

        ''' <summary>The headword with é written out, when the source spells it differently.</summary>
        Public Property Spelling As String

        ''' <summary>The é in <see cref="Spelling"/> follows the habits of the book instead of a printed pronunciation.</summary>
        Public Property SpellingInferred As Boolean

        ''' <summary>A spelling suggested by another dictionary, not confirmed.</summary>
        Public Property SpellingCandidate As String

        ''' <summary>
        ''' Sundanese script, from the source or, when <see cref="AksaraGenerated"/> is set, from the converter.
        ''' </summary>
        Public Property Aksara As IReadOnlyList(Of String) = Array.Empty(Of String)()

        ''' <summary><see cref="Aksara"/> comes from the converter, because the source has none or a broken one.</summary>
        Public Property AksaraGenerated As Boolean

        ''' <summary>Other forms of the headword.</summary>
        Public Property Forms As IReadOnlyList(Of String) = Array.Empty(Of String)()

        ''' <summary>lemma, derived or compound.</summary>
        Public Property Type As String

        ''' <summary>The headword that a derived word or compound is listed under in the book.</summary>
        Public Property Parent As String

        ''' <summary>Tells apart headwords that are spelled the same but have nothing to do with each other: 1, 2, and so on.</summary>
        <JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)>
        Public Property Homonym As Integer?

        ''' <summary>n, v, a, adv, num, p, pron, peribahasa, or Nothing.</summary>
        <JsonPropertyName("pos")>
        Public Property PartOfSpeech As String

        ''' <summary>The word class named by the source, when <see cref="PartOfSpeech"/> is too general.</summary>
        <JsonPropertyName("posDetail")>
        Public Property PartOfSpeechDetail As String

        ''' <summary>Other labels in the source, abbreviated as in the book: "cak" for colloquial, "Isl" for Islam.</summary>
        Public Property Labels As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>The meanings of the headword.</summary>
        Public Property Senses As IReadOnlyList(Of DictionarySense) = Array.Empty(Of DictionarySense)()
        ''' <summary>The pronunciation as printed. Kamus Ukuran writes ê for e, and ĕ for eu.</summary>
        Public Property Pronunciation As String
        ''' <summary>The pronunciation in the International Phonetic Alphabet, from Wiktionary.</summary>
        Public Property Ipa As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Where the word comes from, in English, from Wiktionary.</summary>
        Public Property Etymology As String
        ''' <summary>Active forms of a verb, as "ngaput" is of "kaput". From Wiktionary.</summary>
        Public Property Active As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Passive forms of a verb, as "dikaput" is of "kaput". From Wiktionary.</summary>
        Public Property Passive As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Plural forms, as "barudak". From Wiktionary.</summary>
        Public Property Plural As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Forms used to give an order. From Wiktionary.</summary>
        Public Property Imperative As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Words with the same meaning, when the source does not say which sense they belong to.</summary>
        Public Property Synonyms As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Words with the opposite meaning, when the source does not say which sense they belong to.</summary>
        Public Property Antonyms As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Words and names made from the headword. From Wiktionary.</summary>
        Public Property Derived As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Words with the same origin. From Wiktionary.</summary>
        Public Property Related As IReadOnlyList(Of String) = Array.Empty(Of String)()

        ''' <summary>The printed page number.</summary>
        Public Property Page As Integer?

        ''' <summary>Why the entry still needs checking; empty when nothing is known to be wrong.</summary>
        Public Property Review As IReadOnlyList(Of String) = Array.Empty(Of String)()

        ''' <summary>What is odd about the entry in the book, in Indonesian. The entry itself is left as printed.</summary>
        Public Property ReviewNote As String

        ''' <summary>The headword to show, and to give to <see cref="Aksara.SundaConverter"/>.</summary>
        <JsonIgnore>
        Public ReadOnly Property DisplayText As String
            Get
                Return If(Spelling, Headword)
            End Get
        End Property

        ''' <summary>Returns <see cref="DisplayText"/>.</summary>
        ''' <returns>The headword to show.</returns>
        Public Overrides Function ToString() As String
            Return DisplayText
        End Function

    End Class

    ''' <summary>One meaning of an entry.</summary>
    Public Class DictionarySense

        ''' <summary>The translations in this sense.</summary>
        Public Property Terms As IReadOnlyList(Of DictionaryTerm) = Array.Empty(Of DictionaryTerm)()

        ''' <summary>A broader meaning shared by several senses.</summary>
        Public Property Group As String

        ''' <summary>Set when this sense has another word class than the entry.</summary>
        <JsonPropertyName("pos")>
        Public Property PartOfSpeech As String

        ''' <summary>The speech level of the headword in this sense: lemes, loma or kasar.</summary>
        Public Property Register As String

        ''' <summary>A remark about <see cref="Register"/>, for example "ka batur": only about others.</summary>
        Public Property RegisterNote As String
        ''' <summary>Labels in the source for this sense only, for example "collective".</summary>
        Public Property Labels As IReadOnlyList(Of String) = Array.Empty(Of String)()

        ''' <summary>The headwords this sense merely points to, as "mega" does to "méga".</summary>
        Public Property RefersTo As IReadOnlyList(Of String) = Array.Empty(Of String)()

        ''' <summary>Sentences or phrases that show the headword in this sense.</summary>
        Public Property Examples As IReadOnlyList(Of DictionaryExample) = Array.Empty(Of DictionaryExample)()
        ''' <summary>Words with the same meaning.</summary>
        Public Property Synonyms As IReadOnlyList(Of String) = Array.Empty(Of String)()
        ''' <summary>Words with the opposite meaning.</summary>
        Public Property Antonyms As IReadOnlyList(Of String) = Array.Empty(Of String)()

    End Class

    ''' <summary>A translation of the headword.</summary>
    Public Class DictionaryTerm

        ''' <summary>The text exactly as in the source.</summary>
        Public Property Text As String

        ''' <summary>The corrected spelling, when it is known to differ or to be right.</summary>
        Public Property Spelling As String

        ''' <summary>The é in <see cref="Spelling"/> comes from the root of the word.</summary>
        Public Property SpellingInferred As Boolean

        ''' <summary><see cref="Spelling"/> is a guess that no speaker has confirmed.</summary>
        Public Property SpellingGuessed As Boolean

        ''' <summary>A remark in brackets behind the term in the book.</summary>
        Public Property Note As String

        ''' <summary>The speech level of this word: lemes or kasar.</summary>
        Public Property Register As String

        ''' <summary>The book does not make clear whether a preceding speech level applies to this word too.</summary>
        Public Property RegisterUncertain As Boolean

        ''' <summary>The book marks this translation as figurative.</summary>
        Public Property Figurative As Boolean

        ''' <summary>The text to show, and to give to <see cref="Aksara.SundaConverter"/>.</summary>
        <JsonIgnore>
        Public ReadOnly Property DisplayText As String
            Get
                Return If(Spelling, Text)
            End Get
        End Property

        ''' <summary>Returns <see cref="DisplayText"/>.</summary>
        ''' <returns>The text to show.</returns>
        Public Overrides Function ToString() As String
            Return DisplayText
        End Function

    End Class

    ''' <summary>A phrase or sentence that shows how a word is used.</summary>
    Public Class DictionaryExample
        ''' <summary>The example in Sundanese.</summary>
        Public Property Text As String
        ''' <summary>What the example means, in English.</summary>
        Public Property Translation As String

        ''' <summary>Where the example was quoted from.</summary>
        <JsonPropertyName("ref")>
        Public Property Reference As String
    End Class

End Namespace
