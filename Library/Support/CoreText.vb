Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Runtime.Versioning

''' <summary>Asks Core Text, the text engine of macOS, which font it would use.</summary>
<SupportedOSPlatform("macos")>
Friend Module CoreText

    Private Const CoreTextLibrary As String = "/System/Library/Frameworks/CoreText.framework/CoreText"
    Private Const CoreFoundationLibrary As String = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation"
    Private Const SystemUIFont As Integer = 2 ' kCTFontUIFontSystem
    Private Const FontSize As Double = 16

    ''' <param name="uiFont">The font to check, or Nothing for the system font; returns the name that was checked.</param>
    Public Function Check(ByRef uiFont As String) As SundaRendererSupport
        Dim font = If(uiFont Is Nothing, CTFontCreateUIFontForLanguage(SystemUIFont, FontSize, IntPtr.Zero), CreateFont(uiFont))
        If font = IntPtr.Zero Then Throw New InvalidOperationException("Core Text returned no font.")
        Try
            uiFont = If(uiFont, GetFamilyName(font))
            Dim names As New List(Of String)
            For Each character In SundaSupportCheck.RequiredCharacters
                Dim text = CreateString(character.ToString())
                Dim used = CTFontCreateForString(font, text, New Range With {.Length = 1})
                CFRelease(text)
                If used = IntPtr.Zero Then Return New SundaRendererSupport("Core Text", False, Nothing)
                Try
                    ' The last resort font has a box for every character, so its name gives it away.
                    Dim name = GetFamilyName(used)
                    If name.Contains("LastResort", StringComparison.OrdinalIgnoreCase) OrElse Not HasCharacters(used, character) Then
                        Return New SundaRendererSupport("Core Text", False, Nothing)
                    End If
                    names.Add(name)
                Finally
                    CFRelease(used)
                End Try
            Next
            Return New SundaRendererSupport("Core Text", True, String.Join(", ", names.Distinct()))
        Finally
            CFRelease(font)
        End Try
    End Function

    Public Function GetInstalledFonts() As IReadOnlyList(Of String)
        Dim families = CTFontManagerCopyAvailableFontFamilyNames()
        Dim names As New List(Of String)
        Try
            For i = 0 To CInt(CFArrayGetCount(families)) - 1
                Dim family = ReadString(CFArrayGetValueAtIndex(families, New IntPtr(i)))
                If family.Contains("LastResort", StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim font = CreateFont(family)
                If font = IntPtr.Zero Then Continue For
                ' An unknown name gives another font, so compare the names.
                If GetFamilyName(font) = family AndAlso HasCharacters(font, SundaSupportCheck.RequiredCharacters) Then names.Add(family)
                CFRelease(font)
            Next
        Finally
            CFRelease(families)
        End Try
        names.Sort(StringComparer.OrdinalIgnoreCase)
        Return names.AsReadOnly()
    End Function

    Private Function HasCharacters(font As IntPtr, characters As String) As Boolean
        Dim glyphs(characters.Length - 1) As UShort
        Return CTFontGetGlyphsForCharacters(font, characters.ToCharArray(), glyphs, New IntPtr(glyphs.Length)) <> 0
    End Function

    Private Function CreateFont(name As String) As IntPtr
        Dim nameReference = CreateString(name)
        Dim font = CTFontCreateWithName(nameReference, FontSize, IntPtr.Zero)
        CFRelease(nameReference)
        Return font
    End Function

    Private Function GetFamilyName(font As IntPtr) As String
        Dim name = CTFontCopyFamilyName(font)
        Dim value = ReadString(name)
        CFRelease(name)
        Return value
    End Function

    Private Function CreateString(value As String) As IntPtr
        Return CFStringCreateWithCharacters(IntPtr.Zero, value.ToCharArray(), New IntPtr(value.Length))
    End Function

    Private Function ReadString(value As IntPtr) As String
        Dim characters(CInt(CFStringGetLength(value)) - 1) As Char
        CFStringGetCharacters(value, New Range With {.Length = characters.Length}, characters)
        Return New String(characters)
    End Function

    ''' <summary>CFRange; its members are as wide as a pointer.</summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure Range
        Public Location As Long
        Public Length As Long
    End Structure

    <DllImport(CoreTextLibrary)>
    Private Function CTFontCreateUIFontForLanguage(kind As Integer, size As Double, language As IntPtr) As IntPtr
    End Function

    <DllImport(CoreTextLibrary)>
    Private Function CTFontCreateWithName(name As IntPtr, size As Double, matrix As IntPtr) As IntPtr
    End Function

    <DllImport(CoreTextLibrary)>
    Private Function CTFontCreateForString(font As IntPtr, text As IntPtr, range As Range) As IntPtr
    End Function

    <DllImport(CoreTextLibrary)>
    Private Function CTFontCopyFamilyName(font As IntPtr) As IntPtr
    End Function

    <DllImport(CoreTextLibrary)>
    Private Function CTFontGetGlyphsForCharacters(font As IntPtr, <MarshalAs(UnmanagedType.LPArray, ArraySubType:=UnmanagedType.U2)> characters As Char(), <Out> glyphs As UShort(), count As IntPtr) As Byte
    End Function

    <DllImport(CoreTextLibrary)>
    Private Function CTFontManagerCopyAvailableFontFamilyNames() As IntPtr
    End Function

    <DllImport(CoreFoundationLibrary)>
    Private Function CFStringCreateWithCharacters(allocator As IntPtr, <MarshalAs(UnmanagedType.LPArray, ArraySubType:=UnmanagedType.U2)> characters As Char(), length As IntPtr) As IntPtr
    End Function

    <DllImport(CoreFoundationLibrary)>
    Private Function CFStringGetLength(value As IntPtr) As IntPtr
    End Function

    <DllImport(CoreFoundationLibrary)>
    Private Sub CFStringGetCharacters(value As IntPtr, range As Range, <Out, MarshalAs(UnmanagedType.LPArray, ArraySubType:=UnmanagedType.U2)> buffer As Char())
    End Sub

    <DllImport(CoreFoundationLibrary)>
    Private Function CFArrayGetCount(array As IntPtr) As IntPtr
    End Function

    <DllImport(CoreFoundationLibrary)>
    Private Function CFArrayGetValueAtIndex(array As IntPtr, index As IntPtr) As IntPtr
    End Function

    <DllImport(CoreFoundationLibrary)>
    Private Sub CFRelease(value As IntPtr)
    End Sub

End Module
