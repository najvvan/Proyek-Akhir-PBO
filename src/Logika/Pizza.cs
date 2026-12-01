namespace DapurPecahan.Logika
{
    public class Pizza : Makanan
    {
        public string Topping { get; private set; }

        public Pizza(int jumlahPotongan = 1, string topping = "Keju Pepperoni")
            : base("Pizza", jumlahPotongan)
        {
            Topping = topping;
        }

        public override int HitungBonusSkor() => 15;

        public override string DeskripsiVisual()
        {
            return $"Loyang Pizza {Topping} berbentuk lingkaran dibagi {TotalPotongan} juring ({JumlahTerpilih} dipilih).";
        }
    }
}