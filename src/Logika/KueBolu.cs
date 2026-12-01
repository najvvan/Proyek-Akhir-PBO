namespace DapurPecahan.Logika
{
    public class KueBolu : Makanan
    {
        public string Rasa { get; private set; }

        public KueBolu(int jumlahPotongan = 1, string rasa = "Pandan")
            : base("Kue Bolu", jumlahPotongan)
        {
            Rasa = rasa;
        }

        public override int HitungBonusSkor() => 20;

        public override string DeskripsiVisual()
        {
            return $"Loyang Kue Bolu {Rasa} dibagi {TotalPotongan} iris ({JumlahTerpilih} dipilih).";
        }
    }
}