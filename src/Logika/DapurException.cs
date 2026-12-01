using System;

namespace DapurPecahan.Logika
{
    public class Cokelat : Makanan
    {
        public int Baris { get; private set; }
        public int Kolom { get; private set; }

        public Cokelat(int jumlahBagianAwal = 1)
            : base("Cokelat", jumlahBagianAwal)
        {
            AturDimensiOtomatis(jumlahBagianAwal);
        }

        public void BagiKisi(int baris, int kolom)
        {
            int totalPetak = baris * kolom;
            if (baris < 1 || kolom < 1 || totalPetak < 2 || totalPetak > 12)
            {
                throw new OperasiDapurTidakValidException(
                    $"Ukuran kisi cokelat tidak valid: {baris}x{kolom}.",
                    "Batang cokelat hanya dapat dibagi menjadi 2 sampai 12 petak persegi panjang."
                );
            }

            Baris = baris;
            Kolom = kolom;
            base.PotongHidangan(totalPetak);
        }

        public override void PotongHidangan(int bagian)
        {
            base.PotongHidangan(bagian);
            AturDimensiOtomatis(bagian);
        }

        private void AturDimensiOtomatis(int totalBagian)
        {
            int barisTerbaik = 1;
            for (int i = (int)Math.Sqrt(totalBagian); i >= 1; i--)
            {
                if (totalBagian % i == 0)
                {
                    barisTerbaik = i;
                    break;
                }
            }

            Baris = barisTerbaik;
            Kolom = totalBagian / barisTerbaik;
        }

        public override string BuatPenjelasanVisual()
        {
            return $"{NamaHidangan} batang dibagi dalam kisi {Baris}x{Kolom} ({_jumlahBagian} petak), " +
                   $"terpilih {JumlahTerpilih} petak ({HitungPecahanTerpilih()}).";
        }
    }
}