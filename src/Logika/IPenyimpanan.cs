namespace DapurPecahan.Logika
{
    public class ProgresPemain
    {
        public int SkorTertinggi { get; set; }
        public int LevelTertinggiTerbuka { get; set; } = 1;
        public int TotalSoalSelesai { get; set; }
        public Dictionary<int, HashSet<int>> PesananBerhasilPerLevel { get; set; } = new();
    }

    public interface IPenyimpanan
    {
        void SimpanProgres(ProgresPemain progres);
        ProgresPemain? MuatProgres();
    }
}