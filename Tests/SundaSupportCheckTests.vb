Option Strict On

Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SundaNET
Imports SundaNET.Aksara

''' <summary>The outcome depends on the computer, so most tests only check that its parts agree with each other.</summary>
<TestClass>
Public Class SundaSupportCheckTests

    <TestMethod>
    <DataRow(True, True, False, SundaSupport.Supported)>
    <DataRow(True, False, True, SundaSupport.PartlySupported)>
    <DataRow(False, False, True, SundaSupport.NeedsExplicitFont)>
    <DataRow(False, False, False, SundaSupport.NotSupported)>
    Public Sub SummarisesTheRenderers(first As Boolean, second As Boolean, hasFont As Boolean, expected As SundaSupport)
        Dim renderers = {New SundaRendererSupport("a", first, Nothing), New SundaRendererSupport("b", second, Nothing)}
        Assert.AreEqual(expected, SundaSupportReport.GetStatus(renderers, hasFont))
    End Sub

    <TestMethod>
    Public Sub DoesNotGuessWithoutRenderers()
        Assert.AreEqual(SundaSupport.Unknown, SundaSupportReport.GetStatus({}, True))
    End Sub

    <TestMethod>
    Public Sub RequiresEverythingTheConverterWrites()
        Dim written = New SundaConverter().ToSunda(
            "ka qa ga nga ca ja za nya ta da na pa fa va ba ma ya ra la wa sa xa ha kha sya a i u é o e eu " &
            "ki ku ké ko ke keu kang kar kah kak kya kra kla 0123456789")
        Dim letters = written.Where(Function(c) c <> " "c AndAlso c <> "|"c).Distinct().Order()
        Assert.AreEqual(String.Concat(letters), SundaSupportCheck.RequiredCharacters)
    End Sub

    <TestMethod>
    <OSCondition(OperatingSystems.Windows)>
    Public Sub ChecksBothWindowsEngines()
        Dim report = SundaSupportCheck.Check()
        CollectionAssert.AreEqual({"DirectWrite", "GDI"}, report.Renderers.Select(Function(r) r.Name).ToArray())
        Assert.AreNotEqual(SundaSupport.Unknown, report.Status)
        Assert.IsFalse(String.IsNullOrEmpty(report.UIFont))
        Console.WriteLine($"{report.UIFont}: {report.Status}")
    End Sub

    <TestMethod>
    <OSCondition(OperatingSystems.OSX)>
    Public Sub ChecksCoreText()
        Dim report = SundaSupportCheck.Check()
        Assert.AreEqual("Core Text", report.Renderers.Single().Name)
        Assert.IsFalse(String.IsNullOrEmpty(report.UIFont))
        Assert.AreEqual(report.Renderers(0).IsSupported, report.Renderers(0).FontName IsNot Nothing)
    End Sub

    ''' <summary>A font that has the script must work in every engine when it is chosen directly.</summary>
    <TestMethod>
    <OSCondition(OperatingSystems.Windows Or OperatingSystems.OSX)>
    Public Sub AgreesThatInstalledFontsWork()
        Dim fonts = SundaSupportCheck.Check().InstalledFonts
        If fonts.Count = 0 Then Assert.Inconclusive("No Sundanese font is installed.")
        For Each font In fonts
            Dim report = SundaSupportCheck.Check(font)
            Assert.AreEqual(SundaSupport.Supported, report.Status, font)
            Assert.AreEqual(font, report.Renderers(0).FontName)
        Next
    End Sub

    <TestMethod>
    <OSCondition(OperatingSystems.Windows)>
    Public Sub CanRunSeveralTimesAtOnce()
        Dim results(39) As SundaSupport
        Parallel.For(0, results.Length, Sub(i) results(i) = SundaSupportCheck.Check("No Such Font").Status)
        Assert.HasCount(1, results.Distinct())
    End Sub

End Class
