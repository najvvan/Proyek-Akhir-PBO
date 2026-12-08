using System;
using System.Collections.Generic;

namespace DapurPecahan.Logika
{

    public class DapurManager : IDisposable
    {
        private readonly List<Pesanan> _daftarPesanan;
        private Makanan? _hidanganAktif;
        private readonly IPenyimpanan _penyimpanan;
        private readonly int _nyawaAwal;
        private int _indeksPesananAktif;
        private bool _disposed;
        private bool _sedangMainLagi;

        public int Skor { get; private set; }
        public int LevelAktif { get; private set; }
        public int Nyawa { get; private set; }
        public Makanan? HidanganAktif => _hidanganAktif;
        public Pesanan? PesananAktif =>
            (_indeksPesananAktif >= 0 && _indeksPesananAktif < _daftarPesanan.Count)
                ? _daftarPesanan[_indeksPesananAktif]
                : null;

        public event EventHandler<HasilEvaluasi>? PesananDievaluasi;
        public event EventHandler<int>? SkorBerubah;
        public event EventHandler<ProgresPemain>? RondeSelesai;

        public DapurManager(IPenyimpanan penyimpanan)
            : this(penyimpanan, nyawaAwal: 3)
        {
        }

        public DapurManager(IPenyimpanan penyimpanan, int nyawaAwal)
        {
            _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));

            if (nyawaAwal <= 0)
                throw new ArgumentOutOfRangeException(nameof(nyawaAwal), "Nyawa awal harus lebih dari 0.");

            _nyawaAwal = nyawaAwal;
            _daftarPesanan = new List<Pesanan>();
            Skor = 0;
            LevelAktif = 1;
            Nyawa = nyawaAwal;
            _indeksPesananAktif = -1;
        }

        public void MuatDaftarPesanan(IEnumerable<Pesanan> daftarPesanan)
        {
            if (daftarPesanan is null)
                throw new ArgumentNullException(nameof(daftarPesanan));

            _daftarPesanan.Clear();
            _daftarPesanan.AddRange(daftarPesanan);
        }

        public void MulaiRonde(int level, bool mainLagi = false)
        {
            PastikanBelumDisposed();

            if (level < 1 || level > 3)
            {
                throw new OperasiDapurTidakValidException(
                    $"Level tidak valid: {level}.",
                    "Level permainan hanya tersedia dari Level 1 sampai Level 3."
                );
            }

            if (_daftarPesanan.Count == 0)
            {
                throw new OperasiDapurTidakValidException(
                    "Daftar pesanan masih kosong saat memulai ronde.",
                    "Belum ada daftar pesanan yang dimuat untuk level ini."
                );
            }

            LevelAktif = level;
            _sedangMainLagi = mainLagi;
            Skor = 0;
            Nyawa = _nyawaAwal;
            _indeksPesananAktif = 0;

            if (!mainLagi)
                LewatiPesananYangSudahSelesai();

            SiapkanHidanganUntukPesananAktif();
            SkorBerubah?.Invoke(this, Skor);
        }

        public void PilihHidangan(JenisHidangan jenis)
        {
            PastikanBelumDisposed();

            _hidanganAktif = jenis switch
            {
                JenisHidangan.Pizza => new Pizza(),
                JenisHidangan.Cokelat => new Cokelat(),
                JenisHidangan.KueBolu => new KueBolu(),
                _ => throw new OperasiDapurTidakValidException(
                    $"Jenis hidangan tidak dikenal: {jenis}.",
                    "Jenis hidangan tersebut belum tersedia di dapur."
                )
            };
        }

        public void PotongHidanganDiMeja(int bagian)
        {
            PastikanHidanganSiap();
            _hidanganAktif!.PotongHidangan(bagian);
        }

        public void PilihPotonganDiMeja(int indeks)
        {
            PastikanHidanganSiap();
            _hidanganAktif!.PilihPotongan(indeks);
        }

        public void ResetPilihanDiMeja()
        {
            PastikanHidanganSiap();
            _hidanganAktif!.ResetPilihan();
        }

        public HasilEvaluasi SajikanPesanan()
        {
            PastikanHidanganSiap();

            Pesanan pesananSaatIni = PesananAktif!;
            Pecahan pilihanPemain = _hidanganAktif!.HitungPecahanTerpilih();
            HasilEvaluasi hasil = pesananSaatIni.Evaluasi(pilihanPemain);

            if (hasil.ApakahBenar)
            {
                int tambahanSkor = hasil.PoinDidapat > 0 ? hasil.PoinDidapat : 100;
                Skor += tambahanSkor;
                SimpanPesananBerhasil(_indeksPesananAktif + 1);
                SkorBerubah?.Invoke(this, Skor);
                PesananDievaluasi?.Invoke(this, hasil);

                _indeksPesananAktif++;
                if (!_sedangMainLagi)
                    LewatiPesananYangSudahSelesai();

                if (_indeksPesananAktif < _daftarPesanan.Count)
                {
                    SiapkanHidanganUntukPesananAktif();
                }
                else
                {
                    SelesaikanRonde();
                }

                if (_indeksPesananAktif < _daftarPesanan.Count)
                {
                    SiapkanHidanganUntukPesananAktif();
                }
                else
                {
                    SelesaikanRonde();
                }
            }
            else
            {
                if (pilihanPemain.Pembilang > 0)
                {
                    Nyawa = Math.Max(0, Nyawa - 1);
                }

                PesananDievaluasi?.Invoke(this, hasil);

                if (Nyawa == 0)
                {
                    SelesaikanRonde();
                }
            }

            return hasil;
        }

        private void LewatiPesananYangSudahSelesai()
        {
            ProgresPemain progres = _penyimpanan.MuatProgres() ?? new ProgresPemain();

            if (progres.PesananBerhasilPerLevel == null ||
                !progres.PesananBerhasilPerLevel.TryGetValue(
                    LevelAktif, out HashSet<int>? daftarBerhasil) ||
                daftarBerhasil == null)
            {
                return;
            }

            while (_indeksPesananAktif < _daftarPesanan.Count && daftarBerhasil.Contains(_indeksPesananAktif + 1))
            {
                _indeksPesananAktif++;
            }
        }

        private void SiapkanHidanganUntukPesananAktif()
        {
            Pesanan? pesanan = PesananAktif;
            if (pesanan is null) return;

            PilihHidangan(pesanan.Jenis);

            int penyebutTarget = pesanan.TargetPecahan.Penyebut;
            if (LevelAktif == 1)
            {
                _hidanganAktif!.PotongHidangan(penyebutTarget);
            }
            else if (LevelAktif == 3)
            {
                int potonganSenilai = penyebutTarget * 2 <= 12 ? penyebutTarget * 2 : penyebutTarget;
                _hidanganAktif!.PotongHidangan(potonganSenilai);
            }
            // Pada Level 2, hidangan dibiarkan utuh (1 bagian) agar pemain memotong sendiri
        }

        private void SimpanPesananBerhasil(int nomorPesanan)
        {
            ProgresPemain progres = _penyimpanan.MuatProgres() ?? new ProgresPemain();

            if (!progres.PesananBerhasilPerLevel.TryGetValue(
                LevelAktif, out HashSet<int>? daftarBerhasil))
            {
                daftarBerhasil = new HashSet<int>();

                progres.PesananBerhasilPerLevel[LevelAktif] = daftarBerhasil;
            }

            daftarBerhasil.Add(nomorPesanan);

            int totalBerhasil = 0;

            foreach (HashSet<int> daftar in progres.PesananBerhasilPerLevel.Values)
            {
                totalBerhasil += daftar.Count;
            }

            progres.TotalSoalSelesai = totalBerhasil;
            progres.SkorTertinggi = Math.Max(progres.SkorTertinggi, Skor);

            _penyimpanan.SimpanProgres(progres);
        }

        private void SelesaikanRonde()
        {
            ProgresPemain progres = _penyimpanan.MuatProgres() ?? new ProgresPemain();

            if (Skor > progres.SkorTertinggi)
                progres.SkorTertinggi = Skor;

            if (_indeksPesananAktif == _daftarPesanan.Count && Nyawa > 0 && LevelAktif < 3)
                progres.LevelTertinggiTerbuka = Math.Max( progres.LevelTertinggiTerbuka, LevelAktif + 1);

            _penyimpanan.SimpanProgres(progres);
            RondeSelesai?.Invoke(this, progres);
        }

        private void PastikanHidanganSiap()
        {
            PastikanBelumDisposed();

            if (PesananAktif is null || _hidanganAktif is null)
            {
                throw new OperasiDapurTidakValidException(
                    "Belum ada pesanan atau hidangan aktif di meja.",
                    "Mulai ronde permainan terlebih dahulu sebelum menyiapkan hidangan."
                );
            }
        }

        private void PastikanBelumDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(DapurManager), "Sesi DapurManager sudah ditutup.");
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _daftarPesanan.Clear();
            _hidanganAktif = null;
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}