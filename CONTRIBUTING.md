# Ikut membantu Sunda.NET

## Melaporkan kata yang keliru

Buka [formulir kata keliru](https://github.com/aldirafa/Sunda.NET/issues/new/choose). Isi katanya, yang menurutmu benar, dan dari mana kamu tahu. "Di keluargaku bilangnya begini" juga boleh, sebutkan saja daerahnya.

Kalau penutur dan buku berbeda, ejaan penutur yang dipakai. Teks asli bukunya tetap disimpan.

## Mengubah kode

Kamu butuh .NET SDK 11 dan runtime .NET 10.

```
dotnet build Sunda.NET.slnx
dotnet test Tests/Tests.vbproj
```

Yang perlu diperhatikan:

- Semua yang publik harus punya dokumentasi XML dalam bahasa Inggris. Ada tes yang memeriksanya.
- Contoh kode di README dan wiki ikut dijalankan di CI. Untuk mencobanya sendiri:

  ```
  dotnet pack Library -c Release -o artifacts
  python Tools/CekContoh/cek_contoh.py artifacts/Sunda.NET.0.1.0.nupkg
  ```

- Wiki ditulis di `docs/wiki`. Perubahan lewat halaman wiki di GitHub akan tertimpa.
- Penjelasan tata bahasa, undak-usuk, dan serapan ditulis sendiri, bukan disalin dari buku.
- Jangan pernah memasukkan PDF bukunya ke repo.

Susunan kode dan alasan di balik keputusannya ada di [docs/RENCANA.md](docs/RENCANA.md). Format data kamus ada di [Library/Dictionary/Data/README.md](Library/Dictionary/Data/README.md).

Kode yang kamu kirim dirilis dengan lisensi [GPL-3.0-or-later](LICENSE).
