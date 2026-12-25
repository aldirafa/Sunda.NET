Option Strict On

Namespace UndakUsuk

    Public Enum UndakUsukTopic
        ''' <summary>What undak-usuk is and where it comes from.</summary>
        Overview
        Levels
        ''' <summary>Which level to use, given the listener and the person talked about.</summary>
        ChoosingWords
        CommonMistakes
    End Enum

    ''' <summary>Explains the speech levels. For the words themselves, see <see cref="UndakUsukDictionary"/>.</summary>
    Public Module UndakUsukGuide

        ''' <summary>Explains a topic.</summary>
        Public Function Explain(topic As UndakUsukTopic, language As ExplanationLanguage) As Explanation
            Return New Explanation(Explanation.ReadMarkdown("UndakUsuk", topic.ToString(), language), language)
        End Function

    End Module

End Namespace
