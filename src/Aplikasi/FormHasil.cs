using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormHasil : Form

{
    public bool LanjutKeLevelBerikutnya { get; private set; }

    public FormHasil(int level, int jumlahBerhasil, int totalPesanan)
    {
        Text = "Dapur Pecahan - Hasil Permainan";
        ClientSize = new Size(1200, 680);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 252, 255);
        Font = new Font("Segoe UI", 14);

        Label lblJudul = new Label
        {
            Text = "Hasil Permainan",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(250, 45),
            Size = new Size(700, 70),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Label lblLevel = new Label
        {
            Text = $"Level {level} Selesai!",
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 100, 155),
            Location = new Point(300, 130),
            Size = new Size(600, 50),
            TextAlign = ContentAlignment.MiddleCenter
        };

        int jumlahBintang = Math.Clamp(
            jumlahBerhasil, 0, totalPesanan);

        Label lblBintang = new Label
        {
            Text = new string('★', jumlahBintang) + new string('☆', totalPesanan - jumlahBintang),
            Font = new Font("Segoe UI Symbol", 48),
            ForeColor = Color.FromArgb(230, 165, 35),
            Location = new Point(250, 180),
            Size = new Size(700, 95),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        };

        Label lblSkor = new Label
        {
            Text = $"{jumlahBerhasil} / {totalPesanan}",
            Font = new Font("Segoe UI", 32, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(350, 290),
            Size = new Size(500, 75),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Label lblKeterangan = new Label
        {
            Text = "Pesanan berhasil diselesaikan",
            Font = new Font("Segoe UI", 15),
            ForeColor = Color.FromArgb(95, 115, 145),
            Location = new Point(300, 370),
            Size = new Size(600, 45),
            TextAlign = ContentAlignment.MiddleCenter
        };

        bool semuaBerhasil = totalPesanan > 0 && jumlahBerhasil == totalPesanan;

        Label lblPesan = new Label
        {
            Text = semuaBerhasil ? "Bagus! Semua pesanan telah diselesaikan." : "Terus berlatih agar hasilmu semakin baik.",
            Font = new Font("Segoe UI", 15),
            ForeColor = Color.FromArgb(35, 115, 60),
            BackColor = Color.FromArgb(220, 245, 225),
            Location = new Point(200, 455),
            Size = new Size(800, 55),
            TextAlign = ContentAlignment.MiddleCenter
        };

        bool bisaLanjut = semuaBerhasil && level < 3;

        Button btnKembali = new Button
        {
            Text = "Kembali ke Level",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = bisaLanjut ? Color.FromArgb(30, 65, 115) : Color.White,
            BackColor = bisaLanjut ? Color.FromArgb(223, 235, 252) : Color.FromArgb(59, 135, 236),
            Location = new Point(bisaLanjut ? 260 : 440, 555),
            Size = new Size(320, 65),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btnKembali.FlatAppearance.BorderSize = 0;
        btnKembali.Click += (sender, e) => Close();

        Controls.Add(lblJudul);
        Controls.Add(lblLevel);
        Controls.Add(lblBintang);
        Controls.Add(lblSkor);
        Controls.Add(lblKeterangan);
        Controls.Add(lblPesan);
        Controls.Add(btnKembali);

        if (bisaLanjut)
        {
            Button btnLanjut = new Button
            {
                Text = $"Lanjut Level {level + 1}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(59, 135, 236),
                Location = new Point(620, 555),
                Size = new Size(320, 65),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnLanjut.FlatAppearance.BorderSize = 0;
            btnLanjut.Click += (sender, e) =>
            {
                LanjutKeLevelBerikutnya = true;
                Close();
            };
            Controls.Add(btnLanjut);
        }
    }
}