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
                new Pesanan(JenisHidangan.Pizza, new Pecahan(1, 2), level: 1, petunjuk: "Sajikan 1/2 pizza."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(1, 4), level: 1, petunjuk: "Sajikan 1/4 cokelat."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(3, 4), level: 1, petunjuk: "Sajikan 3/4 kue bolu."),

                new Pesanan(JenisHidangan.Pizza, new Pecahan(2, 3), level: 2, petunjuk: "Potong pizza lalu sajikan 2/3 bagian."),
                new Pesanan(JenisHidangan.Cokelat, new Pecahan(3, 5), level: 2, petunjuk: "Potong cokelat lalu sajikan 3/5 bagian."),

                new Pesanan(JenisHidangan.Pizza, new Pecahan(1, 2), level: 3, petunjuk: "Pilih potongan yang senilai dengan 1/2 pizza."),
                new Pesanan(JenisHidangan.KueBolu, new Pecahan(2, 3), level: 3, petunjuk: "Pilih potongan yang senilai dengan 2/3 kue bolu.")
            };
        }
    }
}