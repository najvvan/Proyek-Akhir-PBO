using System.Linq;

namespace DapurPecahan.Logika
{
    public abstract class Makanan
    {
        protected int _jumlahBagian;
        protected bool[] _potonganTerpilih;

        public string NamaHidangan { get; protected set; }
        public int JumlahBagian => _jumlahBagian;
        public int JumlahTerpilih => _potonganTerpilih.Count(terpilih => terpilih);

        protected Makanan(string namaHidangan) : this(namaHidangan, 1)
        {
        }

        protected Makanan(string namaHidangan, int jumlahBagianAwal)
        {
            if (jumlahBagianAwal < 1 || jumlahBagianAwal > 12)
            {
                throw new OperasiDapurTidakValidException(
                    $"Jumlah bagian awal tidak valid: {jumlahBagianAwal}.",
                    "Hidangan hanya dapat dibagi antara 1 sampai 12 bagian sama besar."
                );
            }

            NamaHidangan = namaHidangan;
            _jumlahBagian = jumlahBagianAwal;
            _potonganTerpilih = new bool[jumlahBagianAwal];
        }

        public virtual void PotongHidangan(int bagian)
        {
            if (bagian < 2 || bagian > 12)
            {
                throw new OperasiDapurTidakValidException(
                    $"Jumlah bagian potongan tidak valid: {bagian}.",
                    "Gunakan alat potong untuk membagi hidangan menjadi 2 sampai 12 bagian sama besar."
                );
            }

            _jumlahBagian = bagian;
            _potonganTerpilih = new bool[bagian];
        }

        public void PilihPotongan(int indeks)
        {
            if (indeks < 0 || indeks >= _potonganTerpilih.Length)
            {
                throw new OperasiDapurTidakValidException(
                    $"Indeks potongan di luar batas: {indeks}.",
                    "Potongan hidangan yang diklik tidak tersedia di atas talenan."
                );
            }

            _potonganTerpilih[indeks] = !_potonganTerpilih[indeks];
        }

        public bool ApakahPotonganTerpilih(int indeks)
        {
            if (indeks < 0 || indeks >= _potonganTerpilih.Length) return false;
            return _potonganTerpilih[indeks];
        }

        public void ResetPilihan()
        {
            for (int i = 0; i < _potonganTerpilih.Length; i++)
            {
                _potonganTerpilih[i] = false;
            }
        }

        public Pecahan HitungPecahanTerpilih()
        {
            return new Pecahan(JumlahTerpilih, _jumlahBagian);
        }

        public abstract string BuatPenjelasanVisual();
    }
}