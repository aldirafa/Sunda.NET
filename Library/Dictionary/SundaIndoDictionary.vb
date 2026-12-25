Public Class SundaIndoDictionary
    ' Uses sundanese.csv, a two-way Sunda <-> Indonesia dictionary (albeit without definitions, unlike the other class)
    ' and provides an interface or a means for users to use such data in their apps.
    ' Source: https://github.com/IndoNLP/nusax/blob/main/datasets/lexicon/sundanese.csv
    ' I was wondering if Claude can create a dataset based on `Buku-Kamus19-Lengkap_compressed.pdf`, it's from Balai Bahasa
    ' Provinsi Jawa Barat (https://repositori.kemendikdasmen.go.id/34665/), available for free download.
    ' And this one too (source: https://repositori.kemendikdasmen.go.id/34569/ (this one is I think strictly Sunda -> Indo), also from
    ' Balai Bahasa Provinsi Jawa Barat): `Buku-Kamus-Ukuran-Sunda-Indonesia-2022.pdf`.
    ' To complement the `sundanese.csv` dataset. Also, we don't need the Cerbon Sundanese variant, just Indo <-> Sunda would be OK.
    ' JSON or XML: which would be better for our context?
    ' Should we merge sundanese.csv and the dataset from the PDF?
    ' I've got permission to extract the knowledge from the PDF into a dataset as long as I don't resell the book or claim it as
    ' my own (in other words, the Library should be open-source), including any apps using the data from the book. I can work with that.
    ' I think there's a license that prevents commercially using the data in this library, right?
    ' Oh, also, the authors asked me not to upload the PDF to GitHub if this library is published.
End Class
