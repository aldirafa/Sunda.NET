# Merilis versi baru

Rilis berjalan sendiri lewat [release.yml](../.github/workflows/release.yml) setiap kali tag versi di-push. Paketnya dikirim ke nuget.org dan GitHub Packages, lalu dilampirkan di GitHub Releases.

## Sekali saja: Trusted Publishing di nuget.org

Dengan Trusted Publishing, nuget.org langsung mempercayai workflow di repo ini. Tidak ada API key yang perlu dibuat atau disimpan.

1. Masuk ke [nuget.org](https://www.nuget.org) dengan akun `oichidan`.
2. Klik nama akun di kanan atas, lalu pilih **Trusted Publishing**.
3. Tambahkan policy baru:

   | Kolom | Isi |
   |---|---|
   | Policy Name | `Sunda.NET` (bebas) |
   | Package Owner | `oichidan` |
   | Repository Owner | `aldirafa` |
   | Repository | `Sunda.NET` |
   | Workflow File | `release.yml` |
   | Environment | kosongkan |

   Kalau diminta memilih scope, izinkan paket baru dan versi baru, dengan pola `Sunda.NET`.
4. Simpan.

Di GitHub tidak ada yang perlu diatur.

## Setiap rilis

1. Pastikan CI di `main` hijau.
2. Buat tag bertanda tangan, lalu push:

   ```
   git tag -s v0.1.0 -m "Sunda.NET 0.1.0"
   git push origin v0.1.0
   ```

3. Lihat jalannya di tab **Actions**. Setelah selesai, nuget.org masih butuh beberapa menit sebelum paketnya bisa dicari.

Versi percobaan ditulis seperti `v0.2.0-beta.1`.

Versi yang sudah terbit di nuget.org tidak bisa dihapus atau diganti, hanya disembunyikan (*unlist*). Kalau ada yang salah, terbitkan versi berikutnya.

## Memilih nomor versi

- Data atau perbaikan: `0.1.0` → `0.1.1`
- Fitur baru, atau perubahan yang merusak kode lama selama masih 0.x: `0.1.0` → `0.2.0`
- `1.0.0` kalau API-nya sudah tidak akan sering berubah.

## Kalau gagal

- **Masuk ke nuget.org ditolak:** cocokkan isi policy dengan tabel di atas. Nama workflow cukup `release.yml`, tanpa folder.
- **Gagal di tengah jalan:** buka run-nya, pilih **Re-run failed jobs**. Paket yang sudah terkirim dilewati.
