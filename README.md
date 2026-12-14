# Dapur Pecahan

> **Catatan Pengumpulan:** Proposal dan Laporan Akhir dikumpulkan melalui Classroom (bukan di repositori ini). Seluruh bagian pada berkas ini telah diisi sesuai implementasi akhir proyek.

## Tautan

- **Repositori GitHub:** https://github.com/najvvan/Proyek-Akhir-PBO
- **Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan):** https://github.com/najvvan/Proyek-Akhir-PBO/releases/latest

## Kelompok

| Nama | NRP | Akun GitHub |
| :--- | :--- | :--- |
| Najwan Sigit Cahya Buana | 5025251031 | najvvan |
| Zainab Ammar Zahra | 5025251172 | znbzahra |
| Sayyidah Fatimah Azzahrah Rakhmatullah | 5025251223 | sayyydh |

## Ide dan pembeda

- **Ide dalam satu kalimat:** Dapur Pecahan adalah game edukasi desktop Windows berbasis simulasi memasak (*point-and-click*) di mana siswa SD kelas 3–4 berperan sebagai koki yang membagi dan memilih potongan pizza, cokelat, dan kue bolu agar sesuai dengan nilai pecahan maupun pecahan senilai yang dipesan pelanggan.
- **Apa yang membuatnya berbeda dari aplikasi serupa lain:** Memadukan narasi peran koki dengan tantangan bertahap dalam 3 level, melatih manipulasi pemotongan objek multi-geometri (juring lingkaran pada pizza, kisi baris-kolom pada cokelat, dan irisan persegi panjang pada kue bolu) untuk membangun intuisi pecahan senilai lintas bentuk, memberikan umpan balik korektif berbahasa Indonesia secara langsung, serta berjalan sepenuhnya luring (*offline*) tanpa internet, akun, maupun iklan.

## Untuk guru

- **Mata pelajaran dan jenjang:** Matematika, Sekolah Dasar (SD) Kelas 3–4 (fokus utama Kelas 4, Fase B Kurikulum Merdeka).
- **Tujuan belajar:**
  1. Siswa mampu merepresentasikan pecahan dasar (seperti $1/2$, $1/3$, $1/4$, $2/5$, dan $3/8$) dengan membagi dan memilih jumlah potongan hidangan yang tepat secara visual.
  2. Siswa mampu membandingkan besar dua nilai pecahan (misalnya membedakan bahwa $1/2$ lebih besar dari $1/4$) melalui pengamatan langsung luas potongan makanan.
  3. Siswa mampu menentukan dan menyajikan pecahan senilai (misalnya menyajikan $2/4$ atau $3/6$ potongan pizza untuk memenuhi pesanan $1/2$ bagian) pada berbagai bentuk hidangan.
- **Cakupan materi (dan sumber rujukannya):**
  - **Cakupan materi:** Pengenalan konsep pembilang dan penyebut melalui pembagian makanan utuh (Level 1), pemotongan mandiri sesuai penyebut pesanan (Level 2), dan penentuan pecahan senilai pada potongan yang lebih kecil (Level 3).
  - **Sumber rujukan:** *Buku Siswa dan Buku Panduan Guru Matematika untuk SD/MI Kelas IV Kurikulum Merdeka* (Kemendikbudristek, Bab 2: Pecahan) serta *Buku Matematika SD Kelas III* (Pengenalan Pecahan Sederhana).
- **Cara menjalankan dan memakai:**
  1. Unduh berkas `.zip` paket rilis melalui tautan **GitHub Releases** di atas, ekstrak seluruh isi folder ke komputer Windows (tidak memerlukan Visual Studio), lalu klik ganda `Aplikasi.exe`.
  2. Pada layar awal, klik **Cara Main** untuk membaca panduan singkat, **Level** untuk memilih tingkat kesulitan, atau **Mulai** untuk langsung bermain.
  3. Baca kartu pesanan pelanggan yang menampilkan jenis hidangan dan target pecahan.
  4. Pada **Level 2**, pilih jumlah pembagian potongan (penyebut) terlebih dahulu pada daftar pilihan di sisi kiri; pada **Level 1** dan **Level 3**, hidangan otomatis terbagi.
  5. Klik potongan hidangan pada area makanan sesuai jumlah pembilang yang diinginkan, lalu tekan **Sajikan** untuk melihat umpan balik dan melanjutkan pesanan berikutnya.

## Rancangan

Solusi dipisahkan menjadi dua proyek dengan ketergantungan satu arah (`Aplikasi` mereferensikan `Logika`):

1. **`DapurPecahan.Logika` (`src/Logika`, target `net8.0`):** Pustaka kelas murni (*Class Library*) yang memuat seluruh model domain, validasi pecahan, evaluasi pesanan, manajemen ronde, dan persistensi data tanpa referensi ke `System.Windows.Forms` maupun `System.Drawing`.
2. **`DapurPecahan.UI` (`src/Aplikasi`, target `net8.0-windows`):** Aplikasi desktop Windows Forms yang bertugas merender tampilan antarmuka (`FormUtama`, `FormPilihLevel`, `FormDapur`, `FormCaraMain`, `FormHasil`), menggambar potongan hidangan secara interaktif menggunakan GDI+, dan meneruskan aksi pengguna ke `DapurManager`.

**Pola desain dan prinsip OOP yang diterapkan:**
- **Strategy & Dependency Injection (*Constructor Injection*):** Interface `IPenyimpanan` diimplementasikan oleh `PenyimpananJson` (menyimpan progres ke `%AppData%\DapurPecahan\progres.json`) dan `PenyimpananMemori` (penyimpanan sementara di RAM untuk pengujian), lalu disuntikkan melalui konstruktor `DapurManager`.
- **Simple Factory:** Method `DapurManager.PilihHidangan(JenisHidangan)` memusatkan pembuatan objek konkret `Pizza`, `Cokelat`, dan `KueBolu`.
- **Pewarisan & Polimorfisme:** Kelas abstrak `Makanan` menyimpan state umum (`_jumlahBagian`, `_potonganTerpilih`) dan mendefinisikan perilaku polimorfik `PotongHidangan()` (di-override oleh `Cokelat` untuk mengatur dimensi kisi baris-kolom) serta `BuatPenjelasanVisual()` (di-override oleh ketiga subkelas).
- **Value Object:** Kelas `Pecahan` mengimplementasikan `IEquatable<Pecahan>` dengan validasi di konstruktor dan pemeriksaan kesetaraan berbasis perkalian silang bilangan bulat (`IsSenilaiDengan`) agar bebas galat presisi desimal.

```mermaid
classDiagram
    direction TB

    class IDisposable {
        <<interface>>
        +Dispose() void
    }

    class IEquatable~Pecahan~ {
        <<interface>>
        +Equals(Pecahan? other) bool
    }

    class IPenyimpanan {
        <<interface>>
        +SimpanProgres(ProgresPemain progres) void
        +MuatProgres() ProgresPemain?
    }

    class ProgresPemain {
        +int SkorTertinggi
        +int LevelTertinggiTerbuka
        +int TotalSoalSelesai
        +Dictionary~int, HashSet~int~~ PesananBerhasilPerLevel
    }

    class PenyimpananJson {
        -readonly string _lokasiFile
        +PenyimpananJson()
        +PenyimpananJson(string lokasiFile)
        +SimpanProgres(ProgresPemain progres) void
        +MuatProgres() ProgresPemain?
    }

    class PenyimpananMemori {
        -ProgresPemain? _progresTersimpan
        +SimpanProgres(ProgresPemain progres) void
        +MuatProgres() ProgresPemain?
    }

    class DapurManager {
        -readonly List~Pesanan~ _daftarPesanan
        -Makanan? _hidanganAktif
        -readonly IPenyimpanan _penyimpanan
        -readonly int _nyawaAwal
        -int _indeksPesananAktif
        -bool _disposed
        -bool _sedangMainLagi
        +int Skor
        +int LevelAktif
        +int Nyawa
        +Makanan? HidanganAktif
        +Pesanan? PesananAktif
        +event EventHandler~HasilEvaluasi~? PesananDievaluasi
        +event EventHandler~int~? SkorBerubah
        +event EventHandler~ProgresPemain~? RondeSelesai
        +DapurManager(IPenyimpanan penyimpanan)
        +DapurManager(IPenyimpanan penyimpanan, int nyawaAwal)
        +MuatDaftarPesanan(IEnumerable~Pesanan~ daftarPesanan) void
        +MulaiRonde(int level, bool mainLagi) void
        +PilihHidangan(JenisHidangan jenis) void
        +PotongHidanganDiMeja(int bagian) void
        +PilihPotonganDiMeja(int indeks) void
        +ResetPilihanDiMeja() void
        +SajikanPesanan() HasilEvaluasi
        +Dispose() void
    }

    class BankPesanan {
        -readonly List~Pesanan~ _semuaPesanan
        +IReadOnlyList~Pesanan~ SemuaPesanan
        +BankPesanan()
        +AmbilBerdasarkanLevel(int level) IReadOnlyList~Pesanan~
    }

    class JenisHidangan {
        <<enumeration>>
        Pizza
        Cokelat
        KueBolu
    }

    class HasilEvaluasi {
        +bool ApakahBenar
        +int PoinDidapat
        +string Penjelasan
        +HasilEvaluasi(bool apakahBenar, int poinDidapat, string penjelasan)
    }

    class Pesanan {
        +JenisHidangan Jenis
        +Pecahan TargetPecahan
        +int Level
        +string Petunjuk
        +Pesanan(JenisHidangan jenis, Pecahan targetPecahan, int level, string petunjuk)
        +Evaluasi(Pecahan pilihanPemain) HasilEvaluasi
    }

    class Pecahan {
        -int _pembilang
        -int _penyebut
        +int Pembilang
        +int Penyebut
        +Pecahan(int pembilang, int penyebut)
        +Sederhanakan() Pecahan
        +IsSenilaiDengan(Pecahan other) bool
        +BandingkanDengan(Pecahan other) int
        +ToString() string
        +Equals(Pecahan? other) bool
        +GetHashCode() int
    }

    class Makanan {
        <<abstract>>
        #int _jumlahBagian
        #bool[] _potonganTerpilih
        +string NamaHidangan
        +int JumlahBagian
        +int JumlahTerpilih
        #Makanan(string namaHidangan)
        #Makanan(string namaHidangan, int jumlahBagianAwal)
        +PotongHidangan(int bagian) void
        +PilihPotongan(int indeks) void
        +ApakahPotonganTerpilih(int indeks) bool
        +ResetPilihan() void
        +HitungPecahanTerpilih() Pecahan
        +BuatPenjelasanVisual()* string
    }

    class Pizza {
        +string Bentuk
        +int MaksPotongan
        +Pizza(int jumlahBagianAwal, int maksPotongan)
        +BagiJuring(int bagian) void
        +HitungSudutJuring() float
        +BuatPenjelasanVisual() string
    }

    class Cokelat {
        +int Baris
        +int Kolom
        +Cokelat(int jumlahBagianAwal)
        +BagiKisi(int baris, int kolom) void
        +PotongHidangan(int bagian) void
        +BuatPenjelasanVisual() string
    }

    class KueBolu {
        +string Bentuk
        +int MaksIrisan
        +KueBolu(int jumlahBagianAwal, int maksIrisan)
        +PotongIrisan(int irisan) void
        +BuatPenjelasanVisual() string
    }

    class DapurException {
        <<abstract>>
        +string PesanRamah
        #DapurException(string pesanTeknis, string pesanRamah)
    }

    class OperasiDapurTidakValidException {
        +OperasiDapurTidakValidException(string pesanTeknis, string pesanRamah)
    }

    class PecahanTidakValidException {
        +PecahanTidakValidException(string pesanTeknis, string pesanRamah)
    }

    IDisposable <|.. DapurManager
    IEquatable~Pecahan~ <|.. Pecahan
    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananMemori

    Makanan <|-- Pizza
    Makanan <|-- Cokelat
    Makanan <|-- KueBolu

    DapurException <|-- OperasiDapurTidakValidException
    DapurException <|-- PecahanTidakValidException

    DapurManager --> IPenyimpanan : memakai (DI)
    DapurManager *-- "0..*" Pesanan : memiliki
    DapurManager o-- "0..1" Makanan : hidangan aktif
    DapurManager ..> HasilEvaluasi : mengevaluasi
    DapurManager ..> ProgresPemain : menyimpan/memuat

    BankPesanan *-- "1..*" Pesanan : mengelola
    Pesanan *-- "1" Pecahan : TargetPecahan
    Pesanan --> JenisHidangan : jenis
    Pesanan ..> HasilEvaluasi : menghasilkan
    Makanan ..> Pecahan : menghitung
    IPenyimpanan ..> ProgresPemain : menyimpan/memuat
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab **Releases** > **Draft a new release**).

## Status persyaratan

| ID | Persyaratan | Status | Catatan |
| :--- | :--- | :--- | :--- |
| **P1-P7** | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | **selesai** | Aplikasi Windows Forms (.NET 8) berjalan luring tanpa akun/iklan, memiliki 3 level pembelajaran di `BankPesanan.cs`, panduan visual (`FormCaraMain.cs`), umpan balik korektif langsung, penyimpanan progres JSON (`PenyimpananJson.cs`), serta telah diuji pada siswa sasaran. |
| **K1-K5** | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | **selesai** | Enkapsulasi tanpa field `public` (`Pecahan`, `Makanan`, `DapurManager`); pewarisan 3 subkelas `Makanan` dan 2 `DapurException` dengan `: base(...)`; komposisi pada `DapurManager` dan `Pesanan`; polimorfisme (`PotongHidangan`, `BuatPenjelasanVisual`, `ToString`); `abstract class` dan interface `IPenyimpanan` dengan *Constructor Injection*; `IDisposable` dan konstruktor berantai (`: this(...)`). |
| **K6** | Event | **sebagian** | Tiga event (`PesananDievaluasi`, `SkorBerubah`, `RondeSelesai`) telah dideklarasikan dan dipicu pada `DapurManager.cs`, namun `FormDapur.cs` belum mendaftarkan langganan (`+=`) karena UI masih membaca hasil evaluasi secara langsung dari nilai kembalian `SajikanPesanan()`. |
| **K7** | Logika murni | **selesai** | Seluruh proyek `Logika` (`net8.0`) bebas dari referensi `System.Windows.Forms` maupun `System.Drawing`, dan berkomunikasi dengan proyek UI melalui interface `IPenyimpanan` serta model data domain murni. |

## Yang belum selesai

- Penambahan langganan event (`+=`) di `FormDapur.cs` terhadap `PesananDievaluasi`, `SkorBerubah`, dan `RondeSelesai` milik `DapurManager`.
- Dialog khusus ketika nyawa pemain habis (`Nyawa == 0`) di `FormDapur.cs` agar pemain dapat langsung mengulang ronde tanpa menekan tombol `Kembali` secara manual.
- Penyesuaian rumus perhitungan bintang pada `TampilanBintang.cs` agar proporsional terhadap 10 soal per level serta rentang pilihan pembagian hingga 12 bagian di `FormDapur.cs`.