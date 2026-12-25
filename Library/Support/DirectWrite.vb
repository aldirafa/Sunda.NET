Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Runtime.Versioning

''' <summary>Asks DirectWrite, the text engine of modern Windows applications, which font it would use.</summary>
<SupportedOSPlatform("windows6.3")>
Friend NotInheritable Class DirectWrite

    Private Const NormalWeight As Integer = 400
    Private Const NormalStretch As Integer = 5

    Private ReadOnly factory As IDWriteFactory2

    Public Sub New()
        factory = DWriteCreateFactory(0, GetType(IDWriteFactory2).GUID)
    End Sub

    Public Function Check(uiFont As String) As SundaRendererSupport
        ' Signs only make sense on a letter.
        Dim text = String.Concat(SundaSupportCheck.RequiredCharacters.Select(Function(c) If(IsSign(c), "ᮊ" & c, c.ToString())))
        Dim fallback = factory.GetSystemFontFallback()
        Dim collection As IDWriteFontCollection = Nothing
        factory.GetSystemFontCollection(collection, False) ' Without it, DirectWrite ignores uiFont.
        Dim fonts As New List(Of String)

        Using source As New TextSource(text)
            Dim position = 0
            While position < text.Length
                Dim mappedLength As Integer
                Dim font As IDWriteFont = Nothing
                Dim scale As Single
                fallback.MapCharacters(source, position, text.Length - position, collection, uiFont,
                                       NormalWeight, 0, NormalStretch, mappedLength, font, scale)
                If font Is Nothing OrElse mappedLength <= 0 Then Return New SundaRendererSupport("DirectWrite", False, Nothing)
                If Not text.Substring(position, mappedLength).All(Function(c) font.HasCharacter(AscW(c))) Then
                    Return New SundaRendererSupport("DirectWrite", False, Nothing)
                End If
                fonts.Add(GetName(font.GetFontFamily()))
                position += mappedLength
            End While
        End Using

        Return New SundaRendererSupport("DirectWrite", True, String.Join(", ", fonts.Distinct()))
    End Function

    ''' <summary>The font families that have every required character.</summary>
    Public Function GetInstalledFonts() As IReadOnlyList(Of String)
        Dim collection As IDWriteFontCollection = Nothing
        factory.GetSystemFontCollection(collection, False)
        Dim names As New List(Of String)
        For i = 0 To collection.GetFontFamilyCount() - 1
            Dim family = collection.GetFontFamily(i)
            Dim font = family.GetFirstMatchingFont(NormalWeight, NormalStretch, 0)
            If SundaSupportCheck.RequiredCharacters.All(Function(c) font.HasCharacter(AscW(c))) Then names.Add(GetName(family))
        Next
        names.Sort(StringComparer.OrdinalIgnoreCase)
        Return names.AsReadOnly()
    End Function

    Private Shared Function IsSign(c As Char) As Boolean
        Return (c >= "ᮀ"c AndAlso c <= "ᮂ"c) OrElse (c >= "ᮡ"c AndAlso c <= "᮪"c)
    End Function

    Private Shared Function GetName(family As IDWriteFontFamily) As String
        Dim names = family.GetFamilyNames()
        Dim index As Integer
        Dim exists As Boolean
        names.FindLocaleName("en-us", index, exists)
        If Not exists Then index = 0

        Dim buffer(names.GetStringLength(index)) As Char
        names.GetString(index, buffer, buffer.Length)
        Return New String(buffer, 0, buffer.Length - 1)
    End Function

    ''' <summary>Hands the text to DirectWrite, which keeps pointers into it while mapping.</summary>
    Private NotInheritable Class TextSource
        Implements IDWriteTextAnalysisSource, IDisposable

        Private ReadOnly length As Integer
        Private ReadOnly text As IntPtr
        Private ReadOnly locale As IntPtr

        Public Sub New(text As String)
            length = text.Length
            Me.text = Marshal.StringToHGlobalUni(text)
            locale = Marshal.StringToHGlobalUni("")
        End Sub

        Private Sub GetTextAtPosition(position As Integer, ByRef result As IntPtr, ByRef count As Integer) Implements IDWriteTextAnalysisSource.GetTextAtPosition
            Dim inside = position < length
            result = If(inside, text + position * 2, IntPtr.Zero)
            count = If(inside, length - position, 0)
        End Sub

        Private Sub GetTextBeforePosition(position As Integer, ByRef result As IntPtr, ByRef count As Integer) Implements IDWriteTextAnalysisSource.GetTextBeforePosition
            Dim inside = position > 0 AndAlso position <= length
            result = If(inside, text, IntPtr.Zero)
            count = If(inside, position, 0)
        End Sub

        Private Function GetParagraphReadingDirection() As Integer Implements IDWriteTextAnalysisSource.GetParagraphReadingDirection
            Return 0 ' Left to right.
        End Function

        Private Sub GetLocaleName(position As Integer, ByRef count As Integer, ByRef result As IntPtr) Implements IDWriteTextAnalysisSource.GetLocaleName
            count = length - position
            result = locale
        End Sub

        Private Sub GetNumberSubstitution(position As Integer, ByRef count As Integer, ByRef result As IntPtr) Implements IDWriteTextAnalysisSource.GetNumberSubstitution
            count = length - position
            result = IntPtr.Zero
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            Marshal.FreeHGlobal(text)
            Marshal.FreeHGlobal(locale)
        End Sub

    End Class

    <DllImport("dwrite.dll", PreserveSig:=False)>
    Private Shared Function DWriteCreateFactory(factoryType As Integer, <MarshalAs(UnmanagedType.LPStruct)> iid As Guid) As <MarshalAs(UnmanagedType.Interface)> IDWriteFactory2
    End Function

    ' COM interfaces, from dwrite.h and dwrite_2.h. Methods must keep their order; Slot* methods are not used here.

    <ComImport, Guid("0439fc60-ca44-4994-8dee-3a9af7b732ec"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IDWriteFactory2
        Sub GetSystemFontCollection(<Out> ByRef collection As IDWriteFontCollection, <MarshalAs(UnmanagedType.Bool)> checkForUpdates As Boolean)
        Sub Slot1()
        Sub Slot2()
        Sub Slot3()
        Sub Slot4()
        Sub Slot5()
        Sub Slot6()
        Sub Slot7()
        Sub Slot8()
        Sub Slot9()
        Sub Slot10()
        Sub Slot11()
        Sub Slot12()
        Sub Slot13()
        Sub Slot14()
        Sub Slot15()
        Sub Slot16()
        Sub Slot17()
        Sub Slot18()
        Sub Slot19()
        Sub Slot20()
        Sub Slot21()
        Sub Slot22()
        Function GetSystemFontFallback() As IDWriteFontFallback
    End Interface

    <ComImport, Guid("efa008f9-f7a1-48bf-b05c-f224713cc0ff"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IDWriteFontFallback
        Sub MapCharacters(source As IDWriteTextAnalysisSource, position As Integer, length As Integer,
                          baseCollection As IDWriteFontCollection, <MarshalAs(UnmanagedType.LPWStr)> baseFamily As String,
                          weight As Integer, style As Integer, stretch As Integer,
                          <Out> ByRef mappedLength As Integer, <Out> ByRef mappedFont As IDWriteFont, <Out> ByRef scale As Single)
    End Interface

    <ComImport, Guid("688e1a58-5094-47c8-adc8-fbcea60ae92b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IDWriteTextAnalysisSource
        Sub GetTextAtPosition(position As Integer, <Out> ByRef result As IntPtr, <Out> ByRef count As Integer)
        Sub GetTextBeforePosition(position As Integer, <Out> ByRef result As IntPtr, <Out> ByRef count As Integer)
        <PreserveSig> Function GetParagraphReadingDirection() As Integer
        Sub GetLocaleName(position As Integer, <Out> ByRef count As Integer, <Out> ByRef result As IntPtr)
        Sub GetNumberSubstitution(position As Integer, <Out> ByRef count As Integer, <Out> ByRef result As IntPtr)
    End Interface

    <ComImport, Guid("a84cee02-3eea-4eee-a827-87c1a02a0fcc"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IDWriteFontCollection
        <PreserveSig> Function GetFontFamilyCount() As Integer
        Function GetFontFamily(index As Integer) As IDWriteFontFamily
    End Interface

    <ComImport, Guid("da20d8ef-812a-4c43-9802-62ec4abd7add"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IDWriteFontFamily
        Sub Slot1()
        Sub Slot2()
        Sub Slot3()
        Function GetFamilyNames() As IDWriteLocalizedStrings
        Function GetFirstMatchingFont(weight As Integer, stretch As Integer, style As Integer) As IDWriteFont
    End Interface

    <ComImport, Guid("acd16696-8c14-4f5d-877e-fe3fc1d32737"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IDWriteFont
        Function GetFontFamily() As IDWriteFontFamily
        Sub Slot1()
        Sub Slot2()
        Sub Slot3()
        Sub Slot4()
        Sub Slot5()
        Sub Slot6()
        Sub Slot7()
        Sub Slot8()
        Function HasCharacter(character As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Interface

    <ComImport, Guid("08256209-099a-4b34-b86d-c22b110e7771"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IDWriteLocalizedStrings
        Sub Slot1()
        Sub FindLocaleName(<MarshalAs(UnmanagedType.LPWStr)> name As String, <Out> ByRef index As Integer, <Out> <MarshalAs(UnmanagedType.Bool)> ByRef exists As Boolean)
        Sub Slot2()
        Sub Slot3()
        Function GetStringLength(index As Integer) As Integer
        Sub GetString(index As Integer, <Out, MarshalAs(UnmanagedType.LPArray, ArraySubType:=UnmanagedType.U2)> buffer As Char(), size As Integer)
    End Interface

End Class
