# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 (akun GitHub: ...)

TULIS_DI_SINI

## Anggota 2 (akun GitHub: sayyydh)

- Prompt (ringkas): Meminta bantuan menyusun struktur modul `Logika` (`Logika.csproj`, `Pesanan.cs`, `DapurManager.cs`, `BankPesanan.cs`), memperbaiki `DapurException.cs`, serta menuntun alur pull request ke branch `sayy`.
- Bagian yang dipakai: Kerangka kelas pada `Pesanan.cs` dan `BankPesanan.cs`, struktur konfigurasi proyek `Logika.csproj`, pembersihan `DapurException.cs`, serta urutan perintah Git untuk commit bertahap dan pembuatan PR ke `main`.
- Apa yang diubah dari hasil AI: membagi perubahan ke beberapa _commit_ terpisah di _branch_ `sayy` sesuai alur kerja tim, serta memverifikasi langsung hasil build dan status PR di GitHub.

## Anggota 3 (akun GitHub: znbzahra)

| No. | Prompt | Bagian yang Dipakai | Apa yang Diubah dari Hasil AI |
|---|---|---|---|
| 1 | Bagaimana mengatur tampilan dasar Windows Forms agar memiliki ukuran yang sesuai dengan resolusi layar, posisi yang proporsional, dan desain yang konsisten untuk pengembangan UI selanjutnya? | Konfigurasi dasar `FormUtama.cs`, meliputi pengaturan ukuran jendela, posisi, warna latar, dan font menggunakan properti Windows Forms. | Menerapkan konfigurasi pada `FormUtama.cs` dengan ukuran 1200 × 680 px, posisi jendela di tengah layar, serta warna latar putih kebiruan sesuai rancangan tampilan aplikasi. |
| 2 | Bagaimana mengatur judul dan subjudul pada Windows Forms agar memiliki hierarki visual yang jelas, posisi yang seimbang, serta mudah dibaca pada ukuran jendela yang digunakan? | Penggunaan komponen `Label` dengan properti `Font`, `ForeColor`, `TextAlign`, `Size`, dan `Location` untuk mengatur tampilan teks pada `FormUtama.cs`. | Menerapkan pengaturan label pada judul dan subjudul Dapur Pecahan dengan ukuran font berbeda serta posisi yang disesuaikan terhadap lebar form. |
| 3 | Bagaimana membuat komponen tombol navigasi Windows Forms dengan konfigurasi yang konsisten dan mudah digunakan kembali tanpa menuliskan properti yang sama secara berulang? | Penggunaan method `BuatTombol()` untuk mengatur properti `Button`, seperti ukuran, posisi, warna, font, dan tampilan tombol. | Menerapkan method pembantu untuk membuat tombol Mulai, Level, dan Cara Main dengan posisi horizontal dan warna yang disesuaikan dengan rancangan antarmuka Dapur Pecahan. |
| 4 | Bagaimana menerapkan event handling pada tombol navigasi Windows Forms agar setiap tombol dapat merespons interaksi pengguna dan diuji sebelum halaman tujuan selesai dikembangkan? | Penggunaan event `Click`, lambda expression, dan `MessageBox.Show()` untuk menguji respons tombol pada `FormUtama.cs`. | Menerapkan event pada tombol Mulai, Level, dan Cara Main dengan pesan berbeda sesuai fungsi masing-masing sebagai pengujian sementara sebelum integrasi navigasi antarmuka. |
| 5 | Bagaimana menampilkan informasi level yang tersedia dan indikator pencapaian berbentuk bintang pada Windows Forms dengan penempatan yang konsisten terhadap komponen menu utama? | Penggunaan komponen `Label` untuk menampilkan status level dan simbol bintang, beserta pengaturan `Font`, `ForeColor`, `Size`, dan `Location`. | Menambahkan informasi Level 1 Terbuka dan lima bintang kosong pada bagian bawah `FormUtama.cs` sebagai tampilan awal sebelum dihubungkan dengan sistem penyimpanan progres. |
| 6 | Bagaimana mengembangkan halaman pilihan level di Windows Forms dengan navigasi antarform yang sederhana dan tetap konsisten dengan tampilan menu utama? | Penggunaan class `Form`, komponen `Label` dan `Button`, event `Click`, serta `ShowDialog()` untuk membuka halaman pilihan level. | Membuat `FormPilihLevel.cs` dengan ukuran dan warna yang konsisten dengan menu utama, serta menghubungkan tombol Level dan Kembali agar perpindahan halaman dapat dilakukan. |
| 7 | Bagaimana menyusun beberapa pilihan level pada Windows Forms dengan tampilan yang konsisten, serta membedakan level yang dapat diakses dan yang masih terkunci? | Penggunaan `Panel`, `Label`, dan `Button` melalui method `BuatKartuLevel()` untuk membentuk kartu level yang dapat digunakan berulang dengan parameter berbeda. | Menerapkan tiga kartu untuk Level 1–3 dengan nama materi, posisi horizontal, dan tampilan tombol sesuai status level. Level 1 dibuat aktif, sedangkan Level 2 dan 3 ditampilkan terkunci sebagai kondisi awal sebelum integrasi data progres. |
