using System;

namespace DapurPecahan.Logika
{
    public class Pecahan : IEquatable<Pecahan>
    {
        public int Pembilang { get; private set; }
        public int Penyebut { get; private set; }

        public double NilaiDesimal => (double)Pembilang / Penyebut;

        public Pecahan(int pembilang, int penyebut)
        {
            if (penyebut <= 0)
            {
                throw new PecahanTidakValidException(
                    $"Penyebut tidak valid: {penyebut}.",
                    "Penyebut harus lebih dari 0 karena satu makanan utuh tidak bisa dibagi menjadi nol bagian."
                );
            }

            if (pembilang < 0)
            {
                throw new PecahanTidakValidException(
                    $"Pembilang tidak valid: {pembilang}.",
                    "Jumlah potongan yang diambil (pembilang) tidak boleh negatif."
                );
            }

            if (pembilang > penyebut)
            {
                throw new PecahanTidakValidException(
                    $"Pembilang ({pembilang}) melebihi penyebut ({penyebut}).",
                    "Pada pecahan dasar, potongan yang diambil tidak boleh melebihi jumlah potongan satu hidangan utuh."
                );
            }

            Pembilang = pembilang;
            Penyebut = penyebut;
        }

        public bool SenilaiDengan(Pecahan lain)
        {
            if (lain is null) return false;
            return (long)Pembilang * lain.Penyebut == (long)lain.Pembilang * Penyebut;
        }

        public int BandingkanDengan(Pecahan target)
        {
            if (target is null)
                throw new ArgumentNullException(nameof(target));

            long sisiKiri = (long)Pembilang * target.Penyebut;
            long sisiKanan = (long)target.Pembilang * Penyebut;

            if (sisiKiri < sisiKanan) return -1;
            if (sisiKiri > sisiKanan) return 1;
            return 0;
        }

        public Pecahan Sederhanakan()
        {
            if (Pembilang == 0) return new Pecahan(0, 1);
            int fpb = HitungFPB(Pembilang, Penyebut);
            return new Pecahan(Pembilang / fpb, Penyebut / fpb);
        }

        private static int HitungFPB(int a, int b)
        {
            while (b != 0)
            {
                int sisa = a % b;
                a = b;
                b = sisa;
            }
            return a;
        }

        public override string ToString() => $"{Pembilang}/{Penyebut}";

        public bool Equals(Pecahan? other) => other is not null && SenilaiDengan(other);

        public override bool Equals(object? obj) => obj is Pecahan p && Equals(p);

        public override int GetHashCode()
        {
            Pecahan sederhana = Sederhanakan();
            return HashCode.Combine(sederhana.Pembilang, sederhana.Penyebut);
        }
    }
}