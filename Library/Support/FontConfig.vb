Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Runtime.InteropServices

''' <summary>
''' Asks fontconfig, which most Linux desktops use to choose fonts. Applications go through its sorted list until a font
''' has the character, so any suitable font that is installed gets used.
''' </summary>
Friend Module FontConfig

    Private Const Library As String = "libfontconfig.so.1"
    Private Const MatchPattern As Integer = 0

    Public Function Check(uiFont As String) As (Renderer As SundaRendererSupport, InstalledFonts As IReadOnlyList(Of String))
        If FcInit() = 0 Then Throw New InvalidOperationException("fontconfig could not be initialised.")

        Dim used As New Dictionary(Of Char, String)
        Dim complete As New SortedSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim pattern = FcPatternCreate()
        Dim fonts As IntPtr
        Try
            FcPatternAddString(pattern, "family", uiFont)
            FcConfigSubstitute(IntPtr.Zero, pattern, MatchPattern)
            FcDefaultSubstitute(pattern)
            Dim result As Integer
            fonts = FcFontSort(IntPtr.Zero, pattern, 0, IntPtr.Zero, result)
            If fonts = IntPtr.Zero Then Return (New SundaRendererSupport("fontconfig", False, Nothing), {})

            Dim fontSet = Marshal.PtrToStructure(Of FontSet)(fonts)
            For i = 0 To fontSet.Count - 1
                Dim font = Marshal.ReadIntPtr(fontSet.Fonts, i * IntPtr.Size)
                Dim characters, name As IntPtr
                If FcPatternGetCharSet(font, "charset", 0, characters) <> 0 OrElse FcPatternGetString(font, "family", 0, name) <> 0 Then Continue For

                Dim family = Marshal.PtrToStringUTF8(name)
                Dim found = SundaSupportCheck.RequiredCharacters.Where(Function(c) FcCharSetHasChar(characters, AscW(c)) <> 0).ToArray()
                If found.Length = SundaSupportCheck.RequiredCharacters.Length Then complete.Add(family)
                For Each character In found
                    used.TryAdd(character, family)
                Next
            Next
        Finally
            If fonts <> IntPtr.Zero Then FcFontSetDestroy(fonts)
            FcPatternDestroy(pattern)
        End Try

        Dim isSupported = used.Count = SundaSupportCheck.RequiredCharacters.Length
        Dim names = If(isSupported, String.Join(", ", SundaSupportCheck.RequiredCharacters.Select(Function(c) used(c)).Distinct()), Nothing)
        Return (New SundaRendererSupport("fontconfig", isSupported, names), complete.ToList().AsReadOnly())
    End Function

    ''' <summary>FcFontSet.</summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure FontSet
        Public Count As Integer
        Public Capacity As Integer
        Public Fonts As IntPtr
    End Structure

    <DllImport(Library)>
    Private Function FcInit() As Integer
    End Function

    <DllImport(Library)>
    Private Function FcPatternCreate() As IntPtr
    End Function

    <DllImport(Library)>
    Private Function FcPatternAddString(pattern As IntPtr, <MarshalAs(UnmanagedType.LPUTF8Str)> [property] As String, <MarshalAs(UnmanagedType.LPUTF8Str)> value As String) As Integer
    End Function

    <DllImport(Library)>
    Private Function FcConfigSubstitute(config As IntPtr, pattern As IntPtr, kind As Integer) As Integer
    End Function

    <DllImport(Library)>
    Private Sub FcDefaultSubstitute(pattern As IntPtr)
    End Sub

    <DllImport(Library)>
    Private Function FcFontSort(config As IntPtr, pattern As IntPtr, trim As Integer, characters As IntPtr, <Out> ByRef result As Integer) As IntPtr
    End Function

    <DllImport(Library)>
    Private Function FcPatternGetCharSet(pattern As IntPtr, <MarshalAs(UnmanagedType.LPUTF8Str)> [property] As String, index As Integer, <Out> ByRef characters As IntPtr) As Integer
    End Function

    <DllImport(Library)>
    Private Function FcPatternGetString(pattern As IntPtr, <MarshalAs(UnmanagedType.LPUTF8Str)> [property] As String, index As Integer, <Out> ByRef value As IntPtr) As Integer
    End Function

    <DllImport(Library)>
    Private Function FcCharSetHasChar(characters As IntPtr, character As Integer) As Integer
    End Function

    <DllImport(Library)>
    Private Sub FcFontSetDestroy(fonts As IntPtr)
    End Sub

    <DllImport(Library)>
    Private Sub FcPatternDestroy(pattern As IntPtr)
    End Sub

End Module
