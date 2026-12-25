Option Strict On

Namespace UndakUsuk

    ''' <summary>What <see cref="UndakUsukGuide"/> can explain.</summary>
    Public Enum UndakUsukTopic
        ''' <summary>What undak-usuk is and where it comes from.</summary>
        Overview
        ''' <summary>The levels one by one, with examples.</summary>
        Levels
        ''' <summary>Which level to use, given the listener and the person talked about.</summary>
        ChoosingWords
        ''' <summary>Mistakes that are often made, and what to say instead.</summary>
        CommonMistakes
    End Enum

    ''' <summary>Explains the speech levels. For the words themselves, see <see cref="UndakUsukDictionary"/>.</summary>
    Public Module UndakUsukGuide

        ''' <summary>Explains a topic.</summary>
        ''' <param name="topic">What to explain.</param>
        ''' <param name="language">The language of the text.</param>
        ''' <returns>The explanation.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">The topic or the language is unknown.</exception>
        Public Function Explain(topic As UndakUsukTopic, language As ExplanationLanguage) As Explanation
            Return New Explanation(Explanation.ReadMarkdown("UndakUsuk", topic.ToString(), language), language)
        End Function

    End Module

End Namespace
