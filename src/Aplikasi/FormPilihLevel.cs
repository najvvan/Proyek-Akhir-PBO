using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormPilihLevel : Form
{
    public FormPilihLevel()
    {
        Text = "Dapur Pecahan - Pilih Level";
        ClientSize = new Size(1200, 680);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 252, 255);
        Font = new Font("Segoe UI", 14);

        Label lblJudul = new Label
        {
            Text = "Pilih Level",
            Font = new Font("Segoe UI", 30, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(700, 75),
            Location = new Point(250, 75)
        };

        Button btnKembali = new Button
        {
            Text = "Kembali",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            BackColor = Color.FromArgb(223, 235, 252),
            Size = new Size(180, 55),
            Location = new Point(50, 575),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        btnKembali.FlatAppearance.BorderSize = 0;

        btnKembali.Click += (sender, e) =>
        {
            Close();
        };

        Controls.Add(lblJudul);
        Controls.Add(btnKembali);

        Panel level1 = BuatKartuLevel(1, "Pecahan Dasar", 80, true);
        Panel level2 = BuatKartuLevel(2, "Membandingkan Pecahan", 440, false);
        Panel level3 = BuatKartuLevel(3, "Pecahan Senilai", 800, false);

        Controls.Add(level1);
        Controls.Add(level2);
        Controls.Add(level3);
    }

    private Panel BuatKartuLevel(int nomor, string namaLevel, int posisiX, bool terbuka)
    {
        Color warnaTeks = terbuka ? Color.FromArgb(30, 65, 115) : Color.Gray;

        Panel kartu = new Panel
        {
            Size = new Size(320, 330),
            Location = new Point(posisiX, 210),
            BackColor = terbuka ? Color.FromArgb(234, 243, 255) : Color.FromArgb(242, 243, 246),
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblNomor = new Label
        {
            Text = $"Level {nomor}",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = warnaTeks,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 35),
            Size = new Size(278, 50)
        };

        Label lblNama = new Label
        {
            Text = namaLevel,
            Font = new Font("Segoe UI", 15),
            ForeColor = warnaTeks,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 100),
            Size = new Size(278, 85)
        };

        Button btnPilih = new Button
        {
            Text = terbuka ? "Pilih" : "Terkunci",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = terbuka ? Color.White : Color.Gray,
            BackColor = terbuka ? Color.FromArgb(59, 135, 236) : Color.FromArgb(215, 219, 228),
            Location = new Point(40, 240),
            Size = new Size(238, 55),
            FlatStyle = FlatStyle.Flat,
            Enabled = terbuka,
            Cursor = terbuka ? Cursors.Hand : Cursors.Default,
            UseVisualStyleBackColor = false
        };

        btnPilih.FlatAppearance.BorderSize = 0;

        kartu.Controls.Add(lblNomor);
        kartu.Controls.Add(lblNama);
        kartu.Controls.Add(btnPilih);

        return kartu;
    }
}