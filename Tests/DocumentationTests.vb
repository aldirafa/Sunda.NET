Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports System.Xml.Linq
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SundaNET.Aksara

''' <summary>The VB compiler does not warn about missing documentation, so this test does.</summary>
<TestClass>
Public Class DocumentationTests

    Private Const Declared As BindingFlags = BindingFlags.Public Or BindingFlags.Instance Or BindingFlags.Static Or BindingFlags.DeclaredOnly

    <TestMethod>
    Public Sub DocumentsEverythingPublic()
        Dim library = GetType(SundaConverter).Assembly
        Dim documented = XDocument.Load(Path.ChangeExtension(library.Location, ".xml")).Descendants("member").
            ToDictionary(Function(m) m.Attribute("name").Value)

        Dim missing As New List(Of String)
        Dim require = Sub(id As String, tags As IEnumerable(Of String), parameters As IEnumerable(Of String))
                          Dim element As XElement = Nothing
                          If Not documented.TryGetValue(id, element) Then element = New XElement("member")
                          missing.AddRange(tags.Where(Function(t) String.IsNullOrWhiteSpace(element.Element(t)?.Value)).
                              Select(Function(t) $"{id}: {t}"))
                          missing.AddRange(parameters.Except(element.Elements("param").Select(Function(e) e.Attribute("name").Value)).
                              Select(Function(p) $"{id}: {p}"))
                      End Sub

        For Each type In library.GetExportedTypes()
            require("T:" & type.FullName, {"summary"}, {})
            For Each field In type.GetFields(Declared).Where(Function(f) Not f.IsSpecialName)
                require($"F:{type.FullName}.{field.Name}", {"summary"}, {})
            Next
            For Each item In type.GetProperties(Declared)
                require($"P:{type.FullName}.{item.Name}", {"summary"}, {})
            Next
            For Each method In type.GetMethods(Declared).Where(Function(m) Not m.IsSpecialName)
                require(GetId(method, method.Name), If(method.ReturnType Is GetType(Void), {"summary"}, {"summary", "returns"}), GetNames(method))
            Next
            ' A constructor without parameters may not be in the code, so nothing is asked of those.
            For Each constructor In type.GetConstructors().Where(Function(c) c.GetParameters().Length > 0)
                require(GetId(constructor, "#ctor"), {"summary"}, GetNames(constructor))
            Next
        Next
        Assert.IsEmpty(missing, String.Join(Environment.NewLine, missing))
    End Sub

    Private Shared Function GetNames(method As MethodBase) As IEnumerable(Of String)
        Return method.GetParameters().Select(Function(p) p.Name)
    End Function

    ''' <summary>The name of a method in the documentation file.</summary>
    Private Shared Function GetId(method As MethodBase, name As String) As String
        Dim types = method.GetParameters().Select(Function(p) GetTypeName(p.ParameterType)).ToArray()
        Return $"M:{method.DeclaringType.FullName}.{name}" & If(types.Length = 0, "", $"({String.Join(",", types)})")
    End Function

    Private Shared Function GetTypeName(type As Type) As String
        If Not type.IsGenericType Then Return type.FullName
        Return type.GetGenericTypeDefinition().FullName.Split("`"c)(0) & "{" & String.Join(",", type.GetGenericArguments().Select(AddressOf GetTypeName)) & "}"
    End Function

End Class
