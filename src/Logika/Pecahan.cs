using System;

namespace DapurPecahan.Logika
{
    public class Pecahan : IEquatable<Pecahan>
    {
        private int _pembilang;
        private int _penyebut;

        public int Pembilang => _pembilang;
        public int Penyebut => _penyebut;

        public Pecahan(int pembilang, int penyebut)
        {
            if (penyebut <= 0)
            {
                throw new PecahanTidakValidException(
                    $"Penyebut tidak valid: {penyebut}.",
                    "Penyebut harus lebih dari 0 karena satu makanan utuh tidak dapat dibagi menjadi nol bagian."
                );
            }

            if (pembilang < 0)
            {
                throw new PecahanTidakValidException(
                    $"Pembilang tidak valid: {pembilang}.",
                    "Jumlah potongan yang dipilih (pembilang) tidak boleh negatif."
                );
            }

            if (pembilang > penyebut)
            {
                throw new PecahanTidakValidException(
                    $"Pembilang ({pembilang}) melebihi penyebut ({penyebut}).",
                    "Pada pecahan dasar, potongan yang diambil tidak boleh melebihi total potongan satu hidangan utuh."
                );
            }

            _pembilang = pembilang;
            _penyebut = penyebut;
        }

        public Pecahan Sederhanakan()
        {
            if (_pembilang == 0) return new Pecahan(0, 1);

            int fpb = HitungFPB(_pembilang, _penyebut);
            return new Pecahan(_pembilang / fpb, _penyebut / fpb);
        }

        public bool IsSenilaiDengan(Pecahan other)
        {
            if (other is null) return false;
            return (long)_pembilang * other._penyebut == (long)other._pembilang * _penyebut;
        }

        public int BandingkanDengan(Pecahan other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other));

            long sisiKiri = (long)_pembilang * other._penyebut;
            long sisiKanan = (long)other._pembilang * _penyebut;

            if (sisiKiri < sisiKanan) return -1;
            if (sisiKiri > sisiKanan) return 1;
            return 0;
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

        public override string ToString() => $"{_pembilang}/{_penyebut}";

        public bool Equals(Pecahan? other) => other is not null && IsSenilaiDengan(other);

        public override bool Equals(object? obj) => obj is Pecahan p && Equals(p);

        public override int GetHashCode()
        {
            Pecahan sederhana = Sederhanakan();
            return HashCode.Combine(sederhana._pembilang, sederhana._penyebut);
        }
    }
}