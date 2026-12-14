using System;
using System.Collections.Generic;
using System.Linq;

namespace DapurPecahan.Logika
{
    public class BankPesanan
    {
        private readonly List<Pesanan> _semuaPesanan;

        public IReadOnlyList<Pesanan> SemuaPesanan => _semuaPesanan.AsReadOnly();

        public BankPesanan()
        {
            _semuaPesanan = BuatDaftarAwal();
        }

        public IReadOnlyList<Pesanan> AmbilBerdasarkanLevel(int level)
        {
            if (level < 1 || level > 3)
                throw new ArgumentOutOfRangeException(nameof(level), "Level harus antara 1 sampai 3.");

            return _semuaPesanan
                .Where(p => p.Level == level)
                .ToList()
                .AsReadOnly();
        }

        private static List<Pesanan> BuatDaftarAwal()
        {
            return new List<Pesanan>
            {
                // Level 1 (10 soal)
                new Pesanan(JenisHidangan.Pizza, new Pecahan(1, 2), level: 1, petunjuk: "Sajikan 1/2 pizza."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(1, 4), level: 1, petunjuk: "Sajikan 1/4 cokelat."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(3, 4), level: 1, petunjuk: "Sajikan 3/4 kue bolu."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(1, 2), level: 1, petunjuk: "Ambil 1/2 kue bolu."),
                new Pesanan(JenisHidangan.Pizza, new Pecahan(1, 4), level: 1, petunjuk: "Siapkan 1/4 pizza."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(1, 2), level: 1, petunjuk: "Sajikan 1/2 cokelat."),
                new Pesanan(JenisHidangan.Pizza, new Pecahan(1, 3), level: 1, petunjuk: "Sajikan 1/3 pizza."),
                new Pesanan(JenisHidangan.Pizza, new Pecahan(3, 4), level: 1, petunjuk: "Ambil 3/4 pizza."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(1, 5), level: 1, petunjuk: "Siapkan 1/5 cokelat."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(1, 4), level: 1, petunjuk: "Sajikan 1/4 kue bolu."),

                // Level 2 (10 soal)
                new Pesanan(JenisHidangan.Pizza, new Pecahan(2, 3), level: 2, petunjuk: "Potong pizza lalu sajikan 2/3 bagian."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(3, 5), level: 2, petunjuk: "Potong cokelat lalu sajikan 3/5 bagian."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(2, 5), level: 2, petunjuk: "Bagi kue bolu dan ambil 2/5."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(3, 4), level: 2, petunjuk: "Potong cokelat lalu sajikan 3/4."),
                new Pesanan(JenisHidangan.Pizza, new Pecahan(3, 5), level: 2, petunjuk: "Siapkan 3/5 dari pizza yang dipotong."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(4, 5), level: 2, petunjuk: "Ambil 4/5 bagian cokelat."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(3, 8), level: 2, petunjuk: "Potong kue bolu lalu ambil 3/8."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(5, 6), level: 2, petunjuk: "Sajikan 5/6 bagian kue bolu."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(2, 7), level: 2, petunjuk: "Ambil 2/7 cokelat."),
                new Pesanan(JenisHidangan.Pizza, new Pecahan(5, 8), level: 2, petunjuk: "Siapkan 5/8 pizza."),

                // Level 3 (10 soal)
                new Pesanan(JenisHidangan.Pizza, new Pecahan(1, 2), level: 3, petunjuk: "Pilih potongan yang senilai dengan 1/2 pizza."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(2, 3), level: 3, petunjuk: "Pilih potongan yang senilai dengan 2/3 kue bolu."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(1, 4), level: 3, petunjuk: "Cari potongan yang nilainya sama kayak 1/4 cokelat."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(3, 4), level: 3, petunjuk: "Ambil potongan yang senilai 3/4 cokelat."),
                new Pesanan(JenisHidangan.Pizza, new Pecahan(2, 5), level: 3, petunjuk: "Pilih potongan yang sama nilai dengan 2/5 pizza."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(1, 3), level: 3, petunjuk: "Cari potongan yang senilai 1/3 kue bolu."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(3, 5), level: 3, petunjuk: "Pilih potongan yang senilai dengan 3/5 cokelat."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(2, 3), level: 3, petunjuk: "Ambil potongan yang nilainya sama kayak 2/3 cokelat."),
                new Pesanan(JenisHidangan.Pizza, new Pecahan(3, 4), level: 3, petunjuk: "Pilih potongan yang senilai 3/4 pizza."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(4, 5), level: 3, petunjuk: "Cari potongan yang senilai dengan 4/5 kue bolu.")
            };
        }
    }
}