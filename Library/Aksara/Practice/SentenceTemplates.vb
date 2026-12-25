Option Strict On

Imports System.Collections.Generic
Imports SundaNET.Kamus

Namespace Aksara

    ''' <summary>
    ''' Simple sentences made of interchangeable parts, in everyday (loma) Sundanese with an Indonesian translation.
    ''' </summary>
    Friend Module SentenceTemplates

        Private ReadOnly Subjects As (Sunda As String, Indonesian As String)() = {
            ("kuring", "aku"), ("Asép", "Asep"), ("Nénéng", "Neneng"), ("adi kuring", "adikku"),
            ("budak éta", "anak itu"), ("barudak", "anak-anak")}

        ''' <summary>Activities, each with the places where they make sense.</summary>
        Private ReadOnly Activities As (Sunda As String, Indonesian As String, Places As (Sunda As String, Indonesian As String)())() = {
            ("maca buku", "membaca buku", {("di imah", "di rumah"), ("di sakola", "di sekolah")}),
            ("nulis surat", "menulis surat", {("di imah", "di rumah"), ("di sakola", "di sekolah")}),
            ("nulis aksara Sunda", "menulis aksara Sunda", {("di imah", "di rumah"), ("di sakola", "di sekolah")}),
            ("diajar basa Sunda", "belajar bahasa Sunda", {("di imah", "di rumah"), ("di sakola", "di sekolah")}),
            ("maén bal", "bermain bola", {("di lapang", "di lapangan"), ("di buruan", "di halaman")}),
            ("nyiram kembang", "menyiram bunga", {("di buruan", "di halaman"), ("di kebon", "di kebun")}),
            ("meuli lauk", "membeli ikan", {("di pasar", "di pasar"), ("di warung", "di warung")}),
            ("meuli béas", "membeli beras", {("di pasar", "di pasar"), ("di warung", "di warung")}),
            ("ngadéngékeun lagu", "mendengarkan lagu", {("di imah", "di rumah"), ("di kamar", "di kamar")})}

        ''' <summary>Openings, each with the word that goes before the activity.</summary>
        Private ReadOnly Times As (Sunda As String, Indonesian As String, Aspect As String, IndonesianAspect As String)() = {
            ("kamari", "kemarin", "", ""), ("unggal poé", "setiap hari", "", ""), ("unggal soré", "setiap sore", "", ""),
            ("ayeuna", "sekarang", "keur ", "sedang ")}

        ''' <summary>Makes every sentence.</summary>
        Public Iterator Function GetAll() As IEnumerable(Of PracticeText)
            For Each time In Times
                For Each subject In Subjects
                    For Each activity In Activities
                        For Each place In activity.Places
                            Yield New PracticeText(
                                Finish($"{time.Sunda} {subject.Sunda} {time.Aspect}{activity.Sunda} {place.Sunda}"),
                                Finish($"{time.Indonesian} {subject.Indonesian} {time.IndonesianAspect}{activity.Indonesian} {place.Indonesian}"),
                                DictionaryLanguage.Indonesian, Nothing)
                        Next
                    Next
                Next
            Next
        End Function

        Private Function Finish(sentence As String) As String
            Return Char.ToUpperInvariant(sentence(0)) & sentence.Substring(1) & "."
        End Function

    End Module

End Namespace
