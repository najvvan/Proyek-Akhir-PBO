using System;

namespace DapurPecahan.Logika
{
    public enum JenisHidangan
    {
        Pizza,
        Cokelat,
        KueBolu
    }

    public class HasilEvaluasi
    {
        public bool ApakahBenar { get; }
        public int PoinDidapat { get; }
        public string Penjelasan { get; }

        public HasilEvaluasi(bool apakahBenar, int poinDidapat, string penjelasan)
        {
            ApakahBenar = apakahBenar;
            PoinDidapat = poinDidapat;
            Penjelasan = penjelasan;
        }
    }

    public class Pesanan
    {
        public JenisHidangan Jenis { get; }
        public Pecahan TargetPecahan { get; }
        public int Level { get; }
        public string Petunjuk { get; }

        public Pesanan(JenisHidangan jenis, Pecahan targetPecahan, int level = 1, string petunjuk = "")
        {
            TargetPecahan = targetPecahan ?? throw new ArgumentNullException(nameof(targetPecahan));
            if (level < 1 || level > 3)
                throw new ArgumentOutOfRangeException(nameof(level), "Level harus antara 1 sampai 3.");

            Jenis = jenis;
            Level = level;
            Petunjuk = petunjuk;
        }

        public HasilEvaluasi Evaluasi(Pecahan pilihanPemain)
        {
            if (pilihanPemain is null)
                throw new ArgumentNullException(nameof(pilihanPemain));

            bool benar = pilihanPemain.IsSenilaiDengan(TargetPecahan);
            if (benar)
            {
                return new HasilEvaluasi(
                    apakahBenar: true,
                    poinDidapat: 100,
                    penjelasan: $"Tepat! {pilihanPemain} senilai dengan target {TargetPecahan}."
                );
            }

            return new HasilEvaluasi(
                apakahBenar: false,
                poinDidapat: 0,
                penjelasan: $"Belum tepat. Kamu memilih {pilihanPemain}, sedangkan targetnya {TargetPecahan}."
            );
        }
    }
}