Option Strict On

Imports System.Collections.Generic
Imports System.Linq

''' <summary>Whether Sundanese script can be read in ordinary user interface text.</summary>
Public Enum SundaSupport
    ''' <summary>This operating system cannot be checked.</summary>
    Unknown
    ''' <summary>Boxes everywhere: no installed font has the script.</summary>
    NotSupported
    ''' <summary>Boxes, although a suitable font is installed: applications have to choose that font themselves.</summary>
    NeedsExplicitFont
    ''' <summary>Some text engines show the script and others show boxes.</summary>
    PartlySupported
    ''' <summary>The script is shown without choosing a font.</summary>
    Supported
End Enum

''' <summary>How one text engine of the operating system handles the script.</summary>
Public NotInheritable Class SundaRendererSupport

    Friend Sub New(name As String, isSupported As Boolean, fontName As String)
        Me.Name = name
        Me.IsSupported = isSupported
        Me.FontName = fontName
    End Sub

    ''' <summary>DirectWrite and GDI on Windows, Core Text on macOS, fontconfig on Linux.</summary>
    Public ReadOnly Property Name As String

    ''' <summary>Whether the script is shown, instead of boxes.</summary>
    Public ReadOnly Property IsSupported As Boolean

    ''' <summary>The font that shows the script, or Nothing when there is none or the engine does not tell.</summary>
    Public ReadOnly Property FontName As String

End Class

''' <summary>The outcome of <see cref="SundaSupportCheck.Check"/>.</summary>
Public NotInheritable Class SundaSupportReport

    Friend Sub New(uiFont As String, renderers As IReadOnlyList(Of SundaRendererSupport), installedFonts As IReadOnlyList(Of String))
        Me.UIFont = uiFont
        Me.Renderers = renderers
        Me.InstalledFonts = installedFonts
        Status = GetStatus(renderers, installedFonts.Count > 0)
    End Sub

    ''' <summary>The conclusion from all text engines together.</summary>
    Public ReadOnly Property Status As SundaSupport

    ''' <summary>The font that was checked, or Nothing when nothing could be checked.</summary>
    Public ReadOnly Property UIFont As String

    ''' <summary>The outcome for each text engine; empty when nothing could be checked.</summary>
    Public ReadOnly Property Renderers As IReadOnlyList(Of SundaRendererSupport)

    ''' <summary>Installed font families that have the whole script. Offer these when the status is not Supported.</summary>
    Public ReadOnly Property InstalledFonts As IReadOnlyList(Of String)

    Friend Shared Function GetStatus(renderers As IReadOnlyList(Of SundaRendererSupport), hasFont As Boolean) As SundaSupport
        If renderers.Count = 0 Then Return SundaSupport.Unknown
        If renderers.All(Function(r) r.IsSupported) Then Return SundaSupport.Supported
        If renderers.Any(Function(r) r.IsSupported) Then Return SundaSupport.PartlySupported
        Return If(hasFont, SundaSupport.NeedsExplicitFont, SundaSupport.NotSupported)
    End Function

End Class

''' <summary>
''' Checks whether the operating system shows Sundanese script in user interface text, or boxes.
''' </summary>
''' <remarks>
''' <para>
''' User interface fonts rarely have the script themselves, so what counts is the font the system falls back to.
''' Having a Sundanese font installed is not enough.
''' </para>
''' <para>
''' Works on Windows, macOS, and Linux with fontconfig; elsewhere the status is <see cref="SundaSupport.Unknown"/>. Applications that
''' choose fallback fonts on their own can still differ from the outcome. WPF and Qt do: they may show
''' boxes although DirectWrite does not, so set a font from <see cref="SundaSupportReport.InstalledFonts"/> there. The Linux
''' check has not been run on Linux yet.
''' </para>
''' </remarks>
Public Module SundaSupportCheck

    ''' <summary>The letters, vowel signs and digits of the modern script: everything the converter can write.</summary>
    Friend ReadOnly RequiredCharacters As String = String.Concat(
        Enumerable.Range(&H1B80, &H1BAB - &H1B80).Concat(Enumerable.Range(&H1BAE, &H1BBA - &H1BAE)).Select(Function(c) ChrW(c)))

    ''' <summary>Runs the check. It takes a moment, so keep the outcome.</summary>
    ''' <param name="uiFont">The font to check; by default the one the system uses.</param>
    ''' <exception cref="ComponentModel.Win32Exception">Windows refused a drawing or font request.</exception>
    ''' <exception cref="Runtime.InteropServices.COMException">DirectWrite refused a request.</exception>
    ''' <returns>The outcome, for each text engine and in short.</returns>
    Public Function Check(Optional uiFont As String = Nothing) As SundaSupportReport
        If OperatingSystem.IsWindowsVersionAtLeast(6, 3) Then
            uiFont = If(uiFont, Gdi.GetMessageFontName())
            Dim directWrite As New DirectWrite()
            Return New SundaSupportReport(uiFont, {directWrite.Check(uiFont), Gdi.Check(uiFont)}, directWrite.GetInstalledFonts())
        End If
        If OperatingSystem.IsMacOS() Then
            Dim renderer = CoreText.Check(uiFont)
            Return New SundaSupportReport(uiFont, {renderer}, CoreText.GetInstalledFonts())
        End If
        If OperatingSystem.IsLinux() Then
            uiFont = If(uiFont, "sans-serif")
            Try
                Dim outcome = FontConfig.Check(uiFont)
                Return New SundaSupportReport(uiFont, {outcome.Renderer}, outcome.InstalledFonts)
            Catch ex As DllNotFoundException
                ' No fontconfig, as on many servers.
            End Try
        End If
        Return New SundaSupportReport(Nothing, {}, {})
    End Function

End Module
