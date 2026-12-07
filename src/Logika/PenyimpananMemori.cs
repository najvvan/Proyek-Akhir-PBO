using System;

namespace DapurPecahan.Logika
{
    public class PenyimpananMemori : IPenyimpanan
    {
        private ProgresPemain? _progresTersimpan;

        public void SimpanProgres(ProgresPemain progres)
        {
            if (progres is null)
                throw new ArgumentNullException(nameof(progres));

            _progresTersimpan = new ProgresPemain
            {
                SkorTertinggi = progres.SkorTertinggi,
                LevelTertinggiTerbuka = progres.LevelTertinggiTerbuka,
                TotalSoalSelesai = progres.TotalSoalSelesai
            };
        }

        public ProgresPemain? MuatProgres()
        {
            if (_progresTersimpan is null)
                return null;

            return new ProgresPemain
            {
                SkorTertinggi = _progresTersimpan.SkorTertinggi,
                LevelTertinggiTerbuka = _progresTersimpan.LevelTertinggiTerbuka,
                TotalSoalSelesai = _progresTersimpan.TotalSoalSelesai
            };
        }
    }
}