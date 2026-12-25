Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions

Namespace Aksara

    ''' <summary>
    ''' Transliterates between Latin and Sundanese script (Unicode block U+1B80–U+1BBF).
    ''' </summary>
    ''' <remarks>
    ''' <para>
    ''' <see cref="ToSunda"/> and <see cref="ToLatin"/> are a VB.NET port of
    ''' https://github.com/aldirafa/Konversi-Aksara-Sunda (src/lib/aksara-sunda.ts), itself a port of the algorithm
    ''' (c) 2008, 2013 Dian Tresna Nugraha, released under the GNU General Public License. Their quirks are kept on purpose.
    ''' </para>
    ''' <para>
    ''' <see cref="GetSpellings"/> and <see cref="IsValidSpelling"/> are additions: some words have more than one correct
    ''' spelling, for example "karya", written KA-RYA or KAR-YA.
    ''' </para>
    ''' <para>
    ''' The Latin text has to distinguish é (paneleng), e (pamepet) and eu (paneuleung).
    ''' Instances hold no state, so one instance can be shared between threads.
    ''' </para>
    ''' </remarks>
    Public Class SundaConverter

        Private Const Consonant As String = "kh|sy|[b-df-hj-mp-tv-z]|ng|ny|n"
        Private Const Vowel As String = "[aiuoé]|eu|e"
        Private Const Medial As String = "[yrl]"
        Private Const Pamaeh As String = "᮪"

        ' \G plays the role of the sticky flag in the original: match exactly at the given position.
        Private Shared ReadOnly SyllablePattern As New Regex(
            $"\G({Consonant})?({Medial})?({Vowel})({Consonant})?({Vowel}|{Medial})?", RegexOptions.CultureInvariant)
        Private Shared ReadOnly ConsonantPattern As New Regex($"\G({Consonant})", RegexOptions.CultureInvariant)
        Private Shared ReadOnly DigitsPattern As New Regex("\G[0-9]+", RegexOptions.CultureInvariant)
        Private Shared ReadOnly GroupedNumberPattern As New Regex("\G[0-9]+(?:[.,][0-9]+)+", RegexOptions.CultureInvariant)

        ' A doubled closed syllable, as in "ragrag".
        Private Shared ReadOnly DoubledSyllablePattern As New Regex(
            $"((?:{Consonant})(?:{Vowel})(?:{Consonant}))\1", RegexOptions.CultureInvariant)

        Private Shared ReadOnly LetterPattern As New Regex("\G([ᮊ-ᮠᮮᮯ])([ᮡ-ᮣ])?([ᮤ-᮪])?([ᮀ-ᮂ])?", RegexOptions.CultureInvariant)
        Private Shared ReadOnly StandaloneVowelPattern As New Regex("\G([ᮃ-ᮉ])([ᮀ-ᮂ])?", RegexOptions.CultureInvariant)
        Private Shared ReadOnly SundaDigitPattern As New Regex("\G\|?([᮰-᮹])\|?", RegexOptions.CultureInvariant)

        Private Shared ReadOnly Letters As New Dictionary(Of String, String) From {
            {"k", "ᮊ"}, {"q", "ᮋ"}, {"g", "ᮌ"}, {"ng", "ᮍ"}, {"c", "ᮎ"}, {"j", "ᮏ"}, {"z", "ᮐ"}, {"ny", "ᮑ"},
            {"t", "ᮒ"}, {"d", "ᮓ"}, {"n", "ᮔ"}, {"p", "ᮕ"}, {"f", "ᮖ"}, {"v", "ᮗ"}, {"b", "ᮘ"}, {"m", "ᮙ"},
            {"y", "ᮚ"}, {"r", "ᮛ"}, {"l", "ᮜ"}, {"w", "ᮝ"}, {"s", "ᮞ"}, {"x", "ᮟ"}, {"h", "ᮠ"},
            {"kh", "ᮮ"}, {"sy", "ᮯ"}}

        ''' <summary>Aksara swara: vowels that stand on their own.</summary>
        Private Shared ReadOnly StandaloneVowels As New Dictionary(Of String, String) From {
            {"a", "ᮃ"}, {"i", "ᮄ"}, {"u", "ᮅ"}, {"é", "ᮆ"}, {"o", "ᮇ"}, {"e", "ᮈ"}, {"eu", "ᮉ"}}

        ''' <summary>Rarangkén that change the vowel of a consonant letter.</summary>
        Private Shared ReadOnly VowelSigns As New Dictionary(Of String, String) From {
            {"a", ""}, {"i", "ᮤ"}, {"u", "ᮥ"}, {"é", "ᮦ"}, {"o", "ᮧ"}, {"e", "ᮨ"}, {"eu", "ᮩ"}}

        ''' <summary>Pamingkal, panyakra and panyiku.</summary>
        Private Shared ReadOnly MedialSigns As New Dictionary(Of String, String) From {
            {"y", "ᮡ"}, {"r", "ᮢ"}, {"l", "ᮣ"}}

        ''' <summary>Panyecek, panglayar and pangwisad.</summary>
        Private Shared ReadOnly FinalSigns As New Dictionary(Of String, String) From {
            {"ng", "ᮀ"}, {"r", "ᮁ"}, {"h", "ᮂ"}}

        Private Shared ReadOnly LatinValues As Dictionary(Of String, String) = BuildLatinValues()

        ''' <summary>Converts Latin text to Sundanese script, exactly as the reference algorithm does.</summary>
        ''' <param name="latin">The text to convert. Characters without a Sundanese counterpart are kept.</param>
        ''' <returns>The text in Sundanese script. Numbers are put between bars, as in |᮲᮰᮲᮶|.</returns>
        Public Function ToSunda(latin As String) As String
            Dim result As New StringBuilder()
            For Each segment In Split(latin)
                result.Append(segment(0))
            Next
            Return result.ToString()
        End Function

        ''' <summary>Converts Sundanese script to Latin text.</summary>
        ''' <param name="sunda">The text to convert. Characters outside the script are kept.</param>
        ''' <returns>The text in lowercase Latin letters.</returns>
        Public Function ToLatin(sunda As String) As String
            ArgumentNullException.ThrowIfNull(sunda)

            Dim text = Compose(sunda)
            Dim result As New StringBuilder()
            Dim position = 0

            While position < text.Length
                Dim m = LetterPattern.Match(text, position)
                If m.Success Then
                    result.Append(LatinValues(m.Groups(1).Value))
                    If m.Groups(2).Success Then result.Append(LatinValues(m.Groups(2).Value))
                    result.Append(If(m.Groups(3).Success, LatinValues(m.Groups(3).Value), "a"))
                    If m.Groups(4).Success Then result.Append(LatinValues(m.Groups(4).Value))
                    position += m.Length
                    Continue While
                End If

                m = StandaloneVowelPattern.Match(text, position)
                If m.Success Then
                    result.Append(LatinValues(m.Groups(1).Value))
                    If m.Groups(2).Success Then result.Append(LatinValues(m.Groups(2).Value))
                    position += m.Length
                    Continue While
                End If

                m = SundaDigitPattern.Match(text, position)
                If m.Success Then
                    result.Append(LatinValues(m.Groups(1).Value))
                    position += m.Length
                    Continue While
                End If

                result.Append(text(position))
                position += 1
            End While

            Return result.ToString()
        End Function

        ''' <summary>
        ''' Lists every accepted spelling of a Latin text. The first one is always the result of <see cref="ToSunda"/>.
        ''' </summary>
        ''' <remarks>
        ''' <para>More than one spelling exists when:</para>
        ''' <list type="bullet">
        ''' <item>r, h or ng meets y, r or l: "karya" is KA-RYA or KAR-YA;</item>
        ''' <item>a doubled syllable meets y, r or l: "ragrag" is RA-GRAG or RAG-RAG;</item>
        ''' <item>a number has separators: "150.000" has one pair of bars, or one pair per group of digits.</item>
        ''' </list>
        ''' <para>
        ''' Other clusters have one spelling, because pamaéh may not replace a medial sign ("putra" is always PU-TRA).
        ''' The number of results doubles with each such place, so they are produced lazily. To check an answer,
        ''' use <see cref="IsValidSpelling"/>.
        ''' </para>
        ''' </remarks>
        ''' <param name="latin">The text to convert.</param>
        ''' <returns>The spellings, made one at a time.</returns>
        Public Function GetSpellings(latin As String) As IEnumerable(Of String)
            Return Combine(Split(latin))
        End Function

        ''' <summary>
        ''' Tells whether <paramref name="sunda"/> is one of the accepted spellings of <paramref name="latin"/>.
        ''' Suitable for long texts.
        ''' </summary>
        ''' <param name="latin">The text in Latin letters.</param>
        ''' <param name="sunda">The text in Sundanese script to check.</param>
        ''' <returns>True when the whole text is an accepted spelling.</returns>
        Public Function IsValidSpelling(latin As String, sunda As String) As Boolean
            ArgumentNullException.ThrowIfNull(sunda)

            Dim answer = Compose(sunda)
            Dim positions As New HashSet(Of Integer) From {0}
            For Each segment In Split(latin)
                Dim reached As New HashSet(Of Integer)
                For Each position In positions
                    For Each spelling In segment
                        If String.CompareOrdinal(answer, position, spelling, 0, spelling.Length) = 0 Then
                            reached.Add(position + spelling.Length)
                        End If
                    Next
                Next
                If reached.Count = 0 Then Return False
                positions = reached
            Next
            Return positions.Contains(answer.Length)
        End Function

        ''' <summary>
        ''' Runs the reference algorithm. Each segment holds the reference spelling first, then the other accepted ones.
        ''' </summary>
        Private Shared Function Split(latin As String) As List(Of String())
            ArgumentNullException.ThrowIfNull(latin)

            Dim text = Compose(latin).ToLowerInvariant()
            Dim segments As New List(Of String())
            Dim doubledAt As New HashSet(Of Integer)(
                DoubledSyllablePattern.Matches(text).Select(Function(d) d.Index + d.Groups(1).Length))
            Dim position = 0
            Dim afterSyllable = False

            While position < text.Length
                Dim m = SyllablePattern.Match(text, position)
                If m.Success Then
                    Dim initial = m.Groups(1).Value
                    Dim medialLetter = m.Groups(2).Value
                    Dim vowelLetter = m.Groups(3).Value
                    ' A consonant followed by a vowel or y/r/l belongs to the next syllable.
                    Dim final = If(m.Groups(5).Success, "", m.Groups(4).Value)

                    If initial = "" Then
                        ' The pattern always gives y, r and l to the initial, so there is no medial here.
                        segments.Add({StandaloneVowels(vowelLetter)})
                    Else
                        If medialLetter = "" Then
                            segments.Add({Letters(initial)})
                        Else
                            Dim joined = Letters(initial) & MedialSigns(medialLetter)
                            Dim mayClose = FinalSigns.ContainsKey(initial) OrElse doubledAt.Contains(position + initial.Length)
                            If afterSyllable AndAlso mayClose Then
                                segments.Add({joined, CloseSyllable(initial) & Letters(medialLetter)})
                            Else
                                segments.Add({joined})
                            End If
                        End If
                        segments.Add({VowelSigns(vowelLetter)})
                    End If
                    If final <> "" Then segments.Add({CloseSyllable(final)})

                    position += initial.Length + medialLetter.Length + vowelLetter.Length + final.Length
                    afterSyllable = True
                    Continue While
                End If

                m = ConsonantPattern.Match(text, position)
                If m.Success Then
                    segments.Add({If(afterSyllable, CloseSyllable(m.Value), Letters(m.Value) & Pamaeh)})
                    position += m.Length
                Else
                    m = GroupedNumberPattern.Match(text, position)
                    If m.Success Then
                        Dim digits = ToSundaDigits(m.Value)
                        Dim perGroup = "|" & digits.Replace(".", "|.|").Replace(",", "|,|") & "|"
                        segments.Add({perGroup, "|" & digits & "|"})
                        position += m.Length
                    Else
                        m = DigitsPattern.Match(text, position)
                        If m.Success Then
                            segments.Add({"|" & ToSundaDigits(m.Value) & "|"})
                            position += m.Length
                        Else
                            segments.Add({text(position).ToString()})
                            position += 1
                        End If
                    End If
                End If
                afterSyllable = False
            End While

            Return segments
        End Function

        Private Shared Iterator Function Combine(segments As List(Of String())) As IEnumerable(Of String)
            Dim choice(segments.Count) As Integer
            While True
                Dim result As New StringBuilder()
                For i = 0 To segments.Count - 1
                    result.Append(segments(i)(choice(i)))
                Next
                Yield result.ToString()

                ' Advance to the next combination, the last segment first.
                Dim index = segments.Count - 1
                While index >= 0
                    choice(index) += 1
                    If choice(index) < segments(index).Length Then Exit While
                    choice(index) = 0
                    index -= 1
                End While
                If index < 0 Then Return
            End While
        End Function

        ''' <summary>h, r and ng have their own final sign; other consonants take pamaéh.</summary>
        Private Shared Function CloseSyllable(consonantLetter As String) As String
            Dim sign As String = Nothing
            Return If(FinalSigns.TryGetValue(consonantLetter, sign), sign, Letters(consonantLetter) & Pamaeh)
        End Function

        Private Shared Function ToSundaDigits(number As String) As String
            Return String.Concat(number.Select(Function(c) If(Char.IsAsciiDigit(c), ChrW(&H1BB0 + AscW(c) - AscW("0"c)), c)))
        End Function

        ''' <summary>Composes é when it was typed as e plus a combining accent.</summary>
        Private Shared Function Compose(text As String) As String
            Try
                Return text.Normalize(NormalizationForm.FormC)
            Catch ex As ArgumentException
                Return text ' Broken surrogate pairs cannot be normalised; JavaScript leaves them alone too.
            End Try
        End Function

        Private Shared Function BuildLatinValues() As Dictionary(Of String, String)
            Dim values As New Dictionary(Of String, String) From {{Pamaeh, ""}}
            For Each table In {Letters, StandaloneVowels, VowelSigns, MedialSigns, FinalSigns}
                For Each pair In table
                    If pair.Value <> "" Then values.Add(pair.Value, pair.Key)
                Next
            Next
            For digit = 0 To 9
                values.Add(ChrW(&H1BB0 + digit).ToString(), digit.ToString(Globalization.CultureInfo.InvariantCulture))
            Next
            Return values
        End Function

    End Class

End Namespace
