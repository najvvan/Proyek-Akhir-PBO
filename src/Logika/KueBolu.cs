namespace DapurPecahan.Logika
{
    public class KueBolu : Makanan
    {
        public string Bentuk { get; private set; }
        public int MaksIrisan { get; private set; }

        public KueBolu(int jumlahBagianAwal = 1, int maksIrisan = 12)
            : base("Kue Bolu", jumlahBagianAwal)
        {
            Bentuk = "Persegi Panjang";
            MaksIrisan = maksIrisan;
        }

        public void PotongIrisan(int irisan)
        {
            if (irisan < 2 || irisan > MaksIrisan)
            {
                throw new OperasiDapurTidakValidException(
                    $"Jumlah irisan kue bolu melebihi batas: {irisan} (maksimal {MaksIrisan}).",
                    $"Kue bolu hanya dapat diiris menjadi 2 sampai {MaksIrisan} bagian sama besar."
                );
            }

            PotongHidangan(irisan);
        }

        public override string BuatPenjelasanVisual()
        {
            return $"{NamaHidangan} berbentuk {Bentuk} dipotong menjadi {_jumlahBagian} irisan sejajar, " +
                   $"terpilih {JumlahTerpilih} irisan ({HitungPecahanTerpilih()}).";
        }
    }
}