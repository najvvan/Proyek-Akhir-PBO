using System.Linq;

namespace DapurPecahan.Logika
{
    public abstract class Makanan
    {
        private bool[] _statusPotongan;

        public string Nama { get; protected set; }
        public int TotalPotongan => _statusPotongan.Length;
        public int JumlahTerpilih => _statusPotongan.Count(terpilih => terpilih);

        protected Makanan(string nama) : this(nama, 1)
        {
        }

        protected Makanan(string nama, int jumlahPotonganAwal)
        {
            if (jumlahPotonganAwal < 1 || jumlahPotonganAwal > 12)
            {
                throw new OperasiDapurTidakValidException(
                    $"Jumlah potongan awal tidak valid: {jumlahPotonganAwal}.",
                    "Makanan hanya dapat dibagi antara 1 sampai 12 bagian sama besar."
                );
            }

            Nama = nama;
            _statusPotongan = new bool[jumlahPotonganAwal];
        }

        public void PotongMenjadi(int jumlahBagian)
        {
            if (jumlahBagian < 2 || jumlahBagian > 12)
            {
                throw new OperasiDapurTidakValidException(
                    $"Jumlah potongan tidak valid: {jumlahBagian}.",
                    "Gunakan pisau untuk membagi makanan menjadi 2 sampai 12 bagian sama besar."
                );
            }

            _statusPotongan = new bool[jumlahBagian];
        }

        public void KlikPotongan(int indeks)
        {
            if (indeks < 0 || indeks >= _statusPotongan.Length)
            {
                throw new OperasiDapurTidakValidException(
                    $"Indeks potongan di luar batas: {indeks}.",
                    "Potongan makanan yang dipilih tidak tersedia di talenan."
                );
            }

            _statusPotongan[indeks] = !_statusPotongan[indeks];
        }

        public bool ApakahPotonganTerpilih(int indeks)
        {
            if (indeks < 0 || indeks >= _statusPotongan.Length) return false;
            return _statusPotongan[indeks];
        }

        public void ResetPilihan()
        {
            for (int i = 0; i < _statusPotongan.Length; i++)
            {
                _statusPotongan[i] = false;
            }
        }

        public Pecahan HitungPecahanSaatIni()
        {
            return new Pecahan(JumlahTerpilih, TotalPotongan);
        }

        public abstract int HitungBonusSkor();

        public virtual string DeskripsiVisual()
        {
            return $"{Nama} terbagi menjadi {TotalPotongan} bagian sama besar ({JumlahTerpilih} terpilih).";
        }
    }
}