namespace DapurPecahan.Logika
{
    public class Cokelat : Makanan
    {
        public string Varian { get; private set; }

        public Cokelat(int jumlahPotongan = 1, string varian = "Susu Kacang")
            : base("Cokelat", jumlahPotongan)
        {
            Varian = varian;
        }

        public override int HitungBonusSkor() => 10;

        public override string DeskripsiVisual()
        {
            return $"Batang Cokelat {Varian} berbentuk persegi panjang dibagi {TotalPotongan} petak ({JumlahTerpilih} dipilih).";
        }
    }
}