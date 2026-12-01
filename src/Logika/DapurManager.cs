using System;

namespace DapurPecahan.Logika
{
    public class DapurManager
    {
        public int Skor { get; private set; }
        public int Nyawa { get; private set; }
        public Pesanan? PesananAktif { get; private set; }
        public Makanan? MakananAktif { get; private set; }
        public bool ApakahPesananSelesai { get; private set; }

        public event EventHandler<Pesanan>? PesananBerubah;
        public event EventHandler<int>? SkorBerubah;
        public event EventHandler<HasilEvaluasi>? SajianDievaluasi;

        public DapurManager(int nyawaAwal = 3)
        {
            if (nyawaAwal <= 0)
                throw new ArgumentOutOfRangeException(nameof(nyawaAwal), "Nyawa awal harus lebih dari 0.");

            Skor = 0;
            Nyawa = nyawaAwal;
            ApakahPesananSelesai = false;
        }

        public void MulaiPesanan(Pesanan pesananBaru, int potonganAwalDiMeja = 1)
        {
            PesananAktif = pesananBaru ?? throw new ArgumentNullException(nameof(pesananBaru));
            MakananAktif = BuatObjekMakanan(pesananBaru.JenisMakanan, potonganAwalDiMeja);
            ApakahPesananSelesai = false;

            PesananBerubah?.Invoke(this, PesananAktif);
        }

        private static Makanan BuatObjekMakanan(string jenisMakanan, int jumlahPotongan)
        {
            return jenisMakanan.Trim().ToLowerInvariant() switch
            {
                "pizza" => new Pizza(jumlahPotongan),
                "cokelat" => new Cokelat(jumlahPotongan),
                "bolu" or "kue bolu" => new KueBolu(jumlahPotongan),
                _ => throw new OperasiDapurTidakValidException(
                    $"Jenis makanan tidak dikenal: {jenisMakanan}",
                    "Bahan makanan tersebut belum tersedia di dapur."
                )
            };
        }

        public void PotongMakananDiMeja(int jumlahBagian)
        {
            PastikanPesananAktif();
            MakananAktif!.PotongMenjadi(jumlahBagian);
        }

        public void PilihPotonganDiMeja(int indeks)
        {
            PastikanPesananAktif();
            MakananAktif!.KlikPotongan(indeks);
        }

        public void ResetPotonganDiMeja()
        {
            PastikanPesananAktif();
            MakananAktif!.ResetPilihan();
        }

        public HasilEvaluasi EvaluasiSajian()
        {
            PastikanPesananAktif();

            Pecahan jawabanPemain = MakananAktif!.HitungPecahanSaatIni();
            Pecahan targetPesanan = PesananAktif!.TargetPecahan;

            if (jawabanPemain.Pembilang == 0)
            {
                HasilEvaluasi hasilKosong = new HasilEvaluasi(
                    apakahBenar: false,
                    poinDidapat: 0,
                    jawaban: jawabanPemain,
                    target: targetPesanan,
                    pesanEdukatif: "Piring saji masih kosong! Klik minimal satu potongan makanan terlebih dahulu.",
                    sisaNyawa: Nyawa,
                    apakahPesananSelesai: false
                );

                SajianDievaluasi?.Invoke(this, hasilKosong);
                return hasilKosong;
            }

            int hasilPerbandingan = jawabanPemain.BandingkanDengan(targetPesanan);

            if (hasilPerbandingan == 0)
            {
                int poin = 100 + MakananAktif.HitungBonusSkor();
                Skor += poin;
                ApakahPesananSelesai = true;

                bool bentukSamaPersis = jawabanPemain.Pembilang == targetPesanan.Pembilang
                                        && jawabanPemain.Penyebut == targetPesanan.Penyebut;

                string pesan = bentukSamaPersis
                    ? $"Tepat sekali! Kamu menyajikan {jawabanPemain} {MakananAktif.Nama} sesuai pesanan (+{poin} poin)."
                    : $"Hebat! Kamu menyajikan {jawabanPemain} {MakananAktif.Nama} yang senilai dengan pesanan {targetPesanan} (+{poin} poin).";

                HasilEvaluasi hasilBenar = new HasilEvaluasi(
                    apakahBenar: true,
                    poinDidapat: poin,
                    jawaban: jawabanPemain,
                    target: targetPesanan,
                    pesanEdukatif: pesan,
                    sisaNyawa: Nyawa,
                    apakahPesananSelesai: true
                );

                SkorBerubah?.Invoke(this, Skor);
                SajianDievaluasi?.Invoke(this, hasilBenar);
                return hasilBenar;
            }

            Nyawa = Math.Max(0, Nyawa - 1);
            bool selesaiKarenaNyawaHabis = Nyawa == 0;
            ApakahPesananSelesai = selesaiKarenaNyawaHabis;

            string pesanSalah = hasilPerbandingan < 0
                ? $"Porsi masih kurang! Kamu menyajikan {jawabanPemain}, sedangkan pesanan pelanggan adalah {targetPesanan}."
                : $"Porsi terlalu banyak! Kamu menyajikan {jawabanPemain}, melebihi pesanan pelanggan yaitu {targetPesanan}.";

            HasilEvaluasi hasilSalah = new HasilEvaluasi(
                apakahBenar: false,
                poinDidapat: 0,
                jawaban: jawabanPemain,
                target: targetPesanan,
                pesanEdukatif: pesanSalah,
                sisaNyawa: Nyawa,
                apakahPesananSelesai: selesaiKarenaNyawaHabis
            );

            SajianDievaluasi?.Invoke(this, hasilSalah);
            return hasilSalah;
        }

        private void PastikanPesananAktif()
        {
            if (PesananAktif is null || MakananAktif is null)
            {
                throw new OperasiDapurTidakValidException(
                    "Belum ada pesanan aktif di DapurManager.",
                    "Mulai pesanan terlebih dahulu sebelum memotong atau menyajikan makanan."
                );
            }
        }
    }
}