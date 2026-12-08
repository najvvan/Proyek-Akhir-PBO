using System;
using System.Drawing;
using System.Windows.Forms;
using DapurPecahan.Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly IPenyimpanan _penyimpanan = new PenyimpananJson();
    private readonly Label _lblLevel;
    private readonly Label _lblBintang;

    public FormUtama()
    {
        Text = "Dapur Pecahan";
        ClientSize = new Size(1200, 680);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 252, 255);
        Font = new Font("Segoe UI", 14);

        Label lblJudul = new Label
        {
            Text = "Dapur Pecahan",
            Font = new Font("Segoe UI", 34, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(800, 80),
            Location = new Point(200, 130),
            AutoSize = false
        };

        Label lblSubjudul = new Label
        {
            Text = "Belajar Pecahan Sambil Memasak!",
            Font = new Font("Segoe UI", 17),
            ForeColor = Color.FromArgb(105, 125, 150),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(800, 45),
            Location = new Point(200, 215),
            AutoSize = false
        };

        Controls.Add(lblJudul);
        Controls.Add(lblSubjudul);

        Button btnMulai = BuatTombol("Mulai", 90, Color.FromArgb(49, 137, 232));
        Button btnLevel = BuatTombol("Level", 440, Color.FromArgb(223, 235, 252));
        Button btnCaraMain = BuatTombol("Cara Main", 790, Color.FromArgb(223, 235, 252));

        btnMulai.ForeColor = Color.White;

        Controls.Add(btnMulai);
        Controls.Add(btnLevel);
        Controls.Add(btnCaraMain);

        _lblLevel = new Label
        {
            Text = "Level 1 Terbuka",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(250, 50),
            Location = new Point(320, 520),
            AutoSize = false
        };

        _lblBintang = new Label
        {
            Text = TampilanBintang.BuatTeks(0),
            Font = new Font("Segoe UI", 27),
            ForeColor = Color.FromArgb(220, 160, 30),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(280, 55),
            Location = new Point(590, 515),
            AutoSize = false
        };

        Controls.Add(_lblLevel);
        Controls.Add(_lblBintang);

        btnMulai.Click += (sender, e) =>
        {
            int levelAktif = _penyimpanan.MuatProgres()?.LevelTertinggiTerbuka ?? 1;
            while (levelAktif <= 3)
            {
                using FormDapur formDapur = new FormDapur(levelAktif);
                formDapur.ShowDialog(this);

                if (formDapur.LanjutLevelBerikutnya)
                    levelAktif++;
                else
                    break;
            }
            PerbaruiTampilanProgres();
        };

        btnLevel.Click += (sender, e) =>
        {
            using FormPilihLevel formLevel = new FormPilihLevel();
            formLevel.ShowDialog(this);
            PerbaruiTampilanProgres();
        };

        btnCaraMain.Click += (sender, e) =>
        {
            using FormCaraMain formCaraMain = new FormCaraMain();
            formCaraMain.ShowDialog(this);
        };

        PerbaruiTampilanProgres();
    }

    private void PerbaruiTampilanProgres()
    {
        ProgresPemain progres = _penyimpanan.MuatProgres() ?? new ProgresPemain();
        int levelTerbuka = Math.Clamp(progres.LevelTertinggiTerbuka, 1, 3);
        _lblLevel.Text = $"Level {levelTerbuka} Terbuka";

        int jumlahBerhasil = 0;

        if (progres.PesananBerhasilPerLevel != null &&
            progres.PesananBerhasilPerLevel.TryGetValue(
                levelTerbuka, out var daftarBerhasil))
        {
            jumlahBerhasil = daftarBerhasil.Count;
        }

        int jumlahBintang = TampilanBintang.Hitung(jumlahBerhasil);
        _lblBintang.Text = TampilanBintang.BuatTeks(jumlahBintang);
    }

    private Button BuatTombol(string teks, int posisiX, Color warna)
    {
        Button tombol = new Button
        {
            Text = teks,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            BackColor = warna,
            Size = new Size(320, 75),
            Location = new Point(posisiX, 350),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        tombol.FlatAppearance.BorderSize = 0;

        return tombol;
    }
}