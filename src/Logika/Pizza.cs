namespace DapurPecahan.Logika
{
    public class Pizza : Makanan
    {
        public string Bentuk { get; private set; }
        public int MaksPotongan { get; private set; }

        public Pizza(int jumlahBagianAwal = 1, int maksPotongan = 12)
            : base("Pizza", jumlahBagianAwal)
        {
            Bentuk = "Lingkaran";
            MaksPotongan = maksPotongan;
        }

        public void BagiJuring(int bagian)
        {
            if (bagian < 2 || bagian > MaksPotongan)
            {
                throw new OperasiDapurTidakValidException(
                    $"Jumlah juring pizza melebihi batas: {bagian} (maksimal {MaksPotongan}).",
                    $"Loyang pizza hanya dapat dipotong menjadi 2 sampai {MaksPotongan} juring sama besar."
                );
            }

            PotongHidangan(bagian);
        }

        public float HitungSudutJuring()
        {
            return 360f / _jumlahBagian;
        }

        public override string BuatPenjelasanVisual()
        {
            return $"{NamaHidangan} berbentuk {Bentuk} dipotong menjadi {_jumlahBagian} juring " +
                   $"(masing-masing {HitungSudutJuring():0.#}°), terpilih {JumlahTerpilih} juring ({HitungPecahanTerpilih()}).";
        }
    }
}