
using System;

namespace Aplikasi;

public static class TampilanBintang
{
    private const int MaksimalBintang = 5;
    private const int SoalPerBintang = 2;

    public static int Hitung(int soalBerhasil)
    {
        int hasil = Math.Max(0, soalBerhasil);

        return Math.Clamp(hasil / SoalPerBintang, 0, MaksimalBintang);
    }

    public static string BuatTeks(int jumlahBintang)
    {
        int terisi = Math.Clamp(jumlahBintang, 0, MaksimalBintang);

        return new string('★', terisi) + new string('☆', MaksimalBintang - terisi);
    }
}
