using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormDapur : Form
{
    public FormDapur()
    {
        Text = "Dapur Pecahan - Meja Dapur";
        ClientSize = new Size(1200, 680);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 252, 255);
        Font = new Font("Segoe UI", 14);

        Label lblJudul = new Label
        {
            Text = "Meja Dapur",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(300, 35),
            Size = new Size(600, 85),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        };

        Label lblStatus = new Label
        {
            Text = "Level 1 | Pesanan 1",
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.FromArgb(100, 120, 150),
            Location = new Point(820, 100),
            Size = new Size(320, 40),
            TextAlign = ContentAlignment.MiddleRight
        };

        Panel pnlPesanan = new Panel
        {
            Location = new Point(50, 155),
            Size = new Size(320, 320),
            BackColor = Color.FromArgb(235, 243, 255),
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblPesanan = new Label
        {
            Text = "Pesanan Pelanggan",
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(10, 20),
            Size = new Size(298, 55),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        };

        Label lblIsiPesanan = new Label
        {
            Text = "Pesanan akan ditampilkan di sini.",
            Font = new Font("Segoe UI", 13),
            ForeColor = Color.FromArgb(75, 100, 135),
            Location = new Point(20, 115),
            Size = new Size(278, 110),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        };

        pnlPesanan.Controls.Add(lblPesanan);
        pnlPesanan.Controls.Add(lblIsiPesanan);

        Panel pnlMakanan = new Panel
        {
            Location = new Point(400, 155),
            Size = new Size(750, 320),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblAreaMakanan = new Label
        {
            Text = "Area Makanan",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(20, 15),
            Size = new Size(710, 50),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Label lblPlaceholder = new Label
        {
            Text = "Visual potongan makanan akan ditambahkan.",
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.Gray,
            Location = new Point(45, 125),
            Size = new Size(660, 65),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        };

        pnlMakanan.Controls.Add(lblAreaMakanan);
        pnlMakanan.Controls.Add(lblPlaceholder);

        Label lblUmpanBalik = new Label
        {
            Text = "Umpan balik akan muncul setelah pesanan disajikan.",
            Font = new Font("Segoe UI", 13),
            ForeColor = Color.FromArgb(75, 100, 135),
            BackColor = Color.FromArgb(235, 243, 255),
            Location = new Point(50, 495),
            Size = new Size(1100, 55),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        };

        Button btnKembali = new Button
        {
            Text = "Kembali",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            BackColor = Color.FromArgb(223, 235, 252),
            Location = new Point(50, 585),
            Size = new Size(190, 55),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        btnKembali.FlatAppearance.BorderSize = 0;
        btnKembali.Click += (sender, e) => Close();

        Button btnSajikan = new Button
        {
            Text = "Sajikan",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(59, 135, 236),
            Location = new Point(920, 585),
            Size = new Size(230, 55),
            FlatStyle = FlatStyle.Flat,
            Enabled = false,
            UseVisualStyleBackColor = false
        };

        btnSajikan.FlatAppearance.BorderSize = 0;

        Controls.Add(lblJudul);
        Controls.Add(lblStatus);
        Controls.Add(pnlPesanan);
        Controls.Add(pnlMakanan);
        Controls.Add(lblUmpanBalik);
        Controls.Add(btnKembali);
        Controls.Add(btnSajikan);
    }
}