Option Strict On

Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Runtime.Versioning

''' <summary>
''' Draws letters with GDI, the text engine of Windows Forms and older applications. GDI cannot be asked which font it
''' falls back to, so the pictures are compared instead: missing letters all look the same.
''' </summary>
<SupportedOSPlatform("windows")>
Friend Module Gdi

    Private Const PictureSize As Integer = 64
    Private Const FontHeight As Integer = -32

    ''' <summary>The basic consonants, which look different from each other in every font.</summary>
    Private Const TestLetters As String = "ᮊᮌᮍᮎᮏᮑᮒᮓᮔᮕᮘᮙᮚᮛᮜᮝᮞᮠ"

    ''' <summary>A code point that is reserved for good, so no font has it.</summary>
    Private Const MissingLetter As String = ChrW(&HFFFE)

    Public Function GetMessageFontName() As String
        Dim metrics As New NonClientMetrics With {.Size = Marshal.SizeOf(Of NonClientMetrics)()}
        If Not SystemParametersInfo(&H29, metrics.Size, metrics, 0) Then Throw New Win32Exception()
        Return metrics.MessageFont.FaceName
    End Function

    Public Function Check(uiFont As String) As SundaRendererSupport
        Dim pictures = DrawLetters(uiFont, TestLetters.Select(Function(c) c.ToString()).Append(" ").Append(MissingLetter))
        Dim letters = pictures.Take(TestLetters.Length).ToArray()
        Dim isSupported = letters.Distinct().Count() = letters.Length AndAlso
            Not letters.Contains(pictures(TestLetters.Length)) AndAlso
            Not letters.Contains(pictures(TestLetters.Length + 1))
        Return New SundaRendererSupport("GDI", isSupported, Nothing)
    End Function

    ''' <summary>Draws each text on its own and returns the pixels in a form that can be compared.</summary>
    Private Function DrawLetters(fontName As String, texts As IEnumerable(Of String)) As List(Of String)
        Dim result As New List(Of String)
        Dim dc, bitmap, font, oldBitmap, oldFont As IntPtr
        Try
            dc = CreateCompatibleDC(IntPtr.Zero)
            If dc = IntPtr.Zero Then Throw New Win32Exception()

            Dim info As New BitmapInfoHeader With {
                .Size = Marshal.SizeOf(Of BitmapInfoHeader)(), .Width = PictureSize, .Height = PictureSize, .Planes = 1, .BitCount = 32}
            Dim bits As IntPtr
            bitmap = CreateDIBSection(dc, info, 0, bits, IntPtr.Zero, 0)
            If bitmap = IntPtr.Zero Then Throw New Win32Exception()
            oldBitmap = SelectObject(dc, bitmap)

            Dim description As New LogFont With {.Height = FontHeight, .Weight = 400, .CharSet = 1, .FaceName = fontName}
            font = CreateFontIndirect(description)
            If font = IntPtr.Zero Then Throw New Win32Exception()
            oldFont = SelectObject(dc, font)

            For Each value In texts
                PatBlt(dc, 0, 0, PictureSize, PictureSize, &HFF0062) ' WHITENESS
                If Not TextOut(dc, 8, 8, value, value.Length) Then Throw New Win32Exception()
                GdiFlush()
                Dim pixels(PictureSize * PictureSize * 4 - 1) As Byte
                Marshal.Copy(bits, pixels, 0, pixels.Length)
                result.Add(Convert.ToHexString(pixels))
            Next
        Finally
            If oldFont <> IntPtr.Zero Then SelectObject(dc, oldFont)
            If oldBitmap <> IntPtr.Zero Then SelectObject(dc, oldBitmap)
            If font <> IntPtr.Zero Then DeleteObject(font)
            If bitmap <> IntPtr.Zero Then DeleteObject(bitmap)
            If dc <> IntPtr.Zero Then DeleteDC(dc)
        End Try
        Return result
    End Function

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Private Structure LogFont
        Public Height, Width, Escapement, Orientation, Weight As Integer
        Public Italic, Underline, StrikeOut, CharSet, OutPrecision, ClipPrecision, Quality, PitchAndFamily As Byte
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=32)> Public FaceName As String
    End Structure

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Private Structure NonClientMetrics
        Public Size, BorderWidth, ScrollWidth, ScrollHeight, CaptionWidth, CaptionHeight As Integer
        Public CaptionFont As LogFont
        Public SmallCaptionWidth, SmallCaptionHeight As Integer
        Public SmallCaptionFont As LogFont
        Public MenuWidth, MenuHeight As Integer
        Public MenuFont, StatusFont, MessageFont As LogFont
        Public PaddedBorderWidth As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure BitmapInfoHeader
        Public Size, Width, Height As Integer
        Public Planes, BitCount As Short
        Public Compression, SizeImage, HorizontalResolution, VerticalResolution, ColorsUsed, ColorsImportant As Integer
    End Structure

    <DllImport("user32.dll", EntryPoint:="SystemParametersInfoW", SetLastError:=True)>
    Private Function SystemParametersInfo(action As Integer, size As Integer, ByRef metrics As NonClientMetrics, flags As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("gdi32.dll", SetLastError:=True)>
    Private Function CreateCompatibleDC(dc As IntPtr) As IntPtr
    End Function

    <DllImport("gdi32.dll", SetLastError:=True)>
    Private Function CreateDIBSection(dc As IntPtr, ByRef info As BitmapInfoHeader, usage As Integer, <Out> ByRef bits As IntPtr, section As IntPtr, offset As Integer) As IntPtr
    End Function

    <DllImport("gdi32.dll", EntryPoint:="CreateFontIndirectW", SetLastError:=True)>
    Private Function CreateFontIndirect(ByRef font As LogFont) As IntPtr
    End Function

    <DllImport("gdi32.dll", EntryPoint:="TextOutW", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Function TextOut(dc As IntPtr, x As Integer, y As Integer, text As String, length As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("gdi32.dll")>
    Private Function PatBlt(dc As IntPtr, x As Integer, y As Integer, width As Integer, height As Integer, operation As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("gdi32.dll")>
    Private Function GdiFlush() As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("gdi32.dll")>
    Private Function SelectObject(dc As IntPtr, item As IntPtr) As IntPtr
    End Function

    <DllImport("gdi32.dll")>
    Private Function DeleteObject(item As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("gdi32.dll")>
    Private Function DeleteDC(dc As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

End Module
