Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.RegularExpressions

Namespace Kamus

    ''' <summary>The Sundanese texts of a dictionary that are fit to teach from.</summary>
    ''' <remarks>Texts are left out when their é is not certain, because that would teach a wrong spelling, and when they are crude.</remarks>
    Friend NotInheritable Class TeachingTexts

        Private Shared ReadOnly WordPattern As New Regex("^[a-zé]{2,}$", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
        Private Shared ReadOnly PartPattern As New Regex("[a-zé]+", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)

        Private Shared ReadOnly CrudeLabels As New HashSet(Of String) From {
            "vulgar", "derogatory", "offensive", "taboo", "slur", "pejorative"}

        ''' <summary>Crude or sexual words that the dictionaries do not label as such.</summary>
        Private Shared ReadOnly CrudeWords As String() = {
            "anus", "bool", "cabul", "gadabah", "goblog", "heunceut", "jahanam", "jima", "jorang", "kanjut", "kéhéd", "kérod",
            "kontol", "maranan", "mémék", "merkosa", "momok", "ngagadabah", "ngaloco", "ngising", "onani", "penis", "podol",
            "sanggama", "sapatemon", "sundel", "tai", "titit", "tumbung", "ublag", "ungkluk", "vagina"}

        Public Sub New(dictionary As SundaDictionary)
            Dim pairs = dictionary.Entries.SelectMany(AddressOf GetPairs).ToList()
            Dim known = pairs.SelectMany(Function(p) SplitParts(p.Text.Latin)).ToHashSet()
            Dim crude = pairs.Where(Function(p) p.IsCrude).SelectMany(Function(p) SplitParts(p.Text.Latin)).
                Concat(CrudeWords).ToHashSet()
            Dim isUsable = Function(text As TeachingText)
                               Return SplitParts(text.Latin).All(
                                   Function(part) Not crude.Contains(part) AndAlso HasCertainE(part, known))
                           End Function

            Words = pairs.Where(Function(p) p.IsReliable).Select(Function(p) p.Text).
                Where(Function(t) WordPattern.IsMatch(t.Latin) AndAlso isUsable(t)).ToList().AsReadOnly()
            Examples = dictionary.Entries.SelectMany(AddressOf GetExamples).Where(isUsable).ToList().AsReadOnly()
        End Sub

        ''' <summary>Single words. A word appears once for each of its meanings.</summary>
        Public ReadOnly Property Words As IReadOnlyList(Of TeachingText)

        ''' <summary>Example sentences and phrases.</summary>
        Public ReadOnly Property Examples As IReadOnlyList(Of TeachingText)

        ''' <summary>Every Sundanese text of an entry with its meaning.</summary>
        Private Shared Iterator Function GetPairs(entry As DictionaryEntry) As IEnumerable(Of (Text As TeachingText, IsReliable As Boolean, IsCrude As Boolean))
            If entry.Senses.Any(Function(s) s.RefersTo.Count > 0) Then Return
            ' "é-…" flags doubt the e of the headword; the others doubt the entry itself.
            Dim isReliable = entry.SpellingCandidate Is Nothing AndAlso Not entry.SpellingInferred AndAlso
                entry.Review.All(Function(r) r = "aksara-rusak" OrElse r = "aksara-tak-baku" OrElse r = "tanpa-kelas-kata")

            For Each sense In entry.Senses
                Dim partOfSpeech = If(sense.PartOfSpeech, entry.PartOfSpeech)
                Dim isCrude = sense.Register = "kasar" OrElse sense.Labels.Any(AddressOf CrudeLabels.Contains)
                If entry.Source.HeadwordLanguage = DictionaryLanguage.Sundanese Then
                    Dim meaning = String.Join(", ", sense.Terms.Take(3).Select(Function(t) t.DisplayText))
                    Yield (New TeachingText(entry.DisplayText, If(meaning = "", Nothing, meaning), entry.Source.TermLanguage, entry.Source, partOfSpeech, entry.Etymology),
                           isReliable, isCrude)
                Else
                    For Each term In sense.Terms
                        Yield (New TeachingText(term.DisplayText, entry.DisplayText, entry.Source.HeadwordLanguage, entry.Source, partOfSpeech),
                               isReliable AndAlso Not term.SpellingInferred AndAlso Not term.SpellingGuessed,
                               isCrude OrElse term.Register = "kasar")
                    Next
                End If
            Next
        End Function

        Private Shared Function GetExamples(entry As DictionaryEntry) As IEnumerable(Of TeachingText)
            If entry.Source.HeadwordLanguage <> DictionaryLanguage.Sundanese Then Return {}
            Return entry.Senses.SelectMany(Function(s) s.Examples).Where(Function(x) x.Text IsNot Nothing).
                Select(Function(x) New TeachingText(x.Text, x.Translation, entry.Source.TermLanguage, entry.Source))
        End Function

        Private Shared Function SplitParts(text As String) As IEnumerable(Of String)
            Return PartPattern.Matches(text).Select(Function(m) m.Value.ToLowerInvariant())
        End Function

        ''' <summary>
        ''' A plain e is certain when the dictionaries have the word like that and never with é in the same places.
        ''' </summary>
        Private Shared Function HasCertainE(word As String, known As HashSet(Of String)) As Boolean
            Dim places = Enumerable.Range(0, word.Length).Where(
                Function(i) word(i) = "e"c AndAlso (i + 1 = word.Length OrElse word(i + 1) <> "u"c)).ToArray()
            If places.Length = 0 Then Return True
            If places.Length > 4 OrElse Not known.Contains(word) Then Return False

            ' Every combination of e and é in those places.
            For combination = 1 To (1 << places.Length) - 1
                Dim accented = word.ToCharArray()
                For i = 0 To places.Length - 1
                    If (combination And (1 << i)) <> 0 Then accented(places(i)) = "é"c
                Next
                If known.Contains(New String(accented)) Then Return False
            Next
            Return True
        End Function

    End Class

    ''' <summary>A Sundanese text with its meaning.</summary>
    Friend NotInheritable Class TeachingText

        Public Sub New(latin As String, meaning As String, meaningLanguage As DictionaryLanguage, source As DictionarySource,
                       Optional partOfSpeech As String = Nothing, Optional etymology As String = Nothing)
            Me.Latin = latin
            Me.Meaning = meaning
            Me.MeaningLanguage = meaningLanguage
            Me.Source = source
            Me.PartOfSpeech = partOfSpeech
            Me.Etymology = etymology
        End Sub

        Public ReadOnly Property Latin As String
        Public ReadOnly Property Meaning As String
        Public ReadOnly Property MeaningLanguage As DictionaryLanguage
        Public ReadOnly Property Source As DictionarySource

        ''' <summary>As in <see cref="DictionaryEntry.PartOfSpeech"/>, or Nothing when unknown.</summary>
        Public ReadOnly Property PartOfSpeech As String

        ''' <summary>As in <see cref="DictionaryEntry.Etymology"/>, or Nothing when unknown.</summary>
        Public ReadOnly Property Etymology As String

    End Class

End Namespace
