Option Strict On

Imports System.Runtime.InteropServices
Imports SundaNET

' Mencetak hasil cek dukungan aksara di komputer ini.
' Pakai: dotnet run --project Tools/CekDukungan [nama font]
Module Program

    Sub Main(args As String())
        Console.OutputEncoding = Text.Encoding.UTF8
        Dim report = SundaSupportCheck.Check(If(args.Length > 0, args(0), Nothing))

        Console.WriteLine($"OS             : {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})")
        Console.WriteLine($"Font yang dicek: {report.UIFont}")
        Console.WriteLine($"Hasil          : {report.Status}")
        For Each renderer In report.Renderers
            Console.WriteLine($"  {renderer.Name}: {If(renderer.IsSupported, "tampil", "kotak-kotak")} {renderer.FontName}")
        Next
        Console.WriteLine($"Font Sunda     : {String.Join(", ", report.InstalledFonts)}")
        Console.WriteLine("Contoh         : ᮊᮛᮡ ᮞᮆ ᮞᮥᮔ᮪ᮓ")
    End Sub

End Module
