using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Aplikasi;

public class FormCaraMain : Form
{
    public FormCaraMain()
    {
        Text = "Dapur Pecahan - Cara Main";
        ClientSize = new Size(1200, 680);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 252, 255);
        Font = new Font("Segoe UI", 14);

        Label lblJudul = new Label
        {
            Text = "Cara Main",
            Font = new Font("Segoe UI", 30, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(350, 35),
            Size = new Size(500, 65)
        };

        Label lblLangkah1 = BuatLangkah("1. Baca pesanan pelanggan", 115);
        PictureBox pbPelanggan = BuatGambar("pelanggan.png", new Point(240, 175), new Size(155, 155));
        Panel pnlBubble = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Location = new Point(430, 205),
            Size = new Size(430, 95)
        };

        Label lblPesanan = new Label
        {
            Text = "Aku mau 1/4 bagian pizza!",
            Font = new Font("Segoe UI", 17),
            ForeColor = Color.FromArgb(30, 65, 115),
            BackColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        };

        pnlBubble.Controls.Add(lblPesanan);

        Panel pnlEkorBubble = new Panel
        {
            Location = new Point(405, 235),
            Size = new Size(28, 28),
            BackColor = Color.Transparent
        };

        pnlEkorBubble.Paint += (sender, e) =>
        {
            Point[] titik =
            {
                new Point(28, 0),
                new Point(28, 28),
                new Point(0, 14)
            };

            using SolidBrush kuas = new SolidBrush(Color.White);
            using Pen pena = new Pen(Color.Gray);

            e.Graphics.FillPolygon(kuas, titik);
            e.Graphics.DrawPolygon(pena, titik);
        };

        Label lblLangkah2 = BuatLangkah("2. Pilih jumlah pembagian makanan", 350);
        lblLangkah2.Size = new Size(520, 55); 
        PictureBox pbPizza = BuatGambar("pizza_utuh.png", new Point(720, 375), new Size(140, 140));

        Label lblLangkah3 = BuatLangkah("3. Klik potongan, lalu sajikan", 500);
        Button btnMengerti = new Button
        {
            Text = "Mengerti",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(59, 135, 236),
            Location = new Point(480, 585),
            Size = new Size(240, 55),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        btnMengerti.FlatAppearance.BorderSize = 0;
        btnMengerti.Click += (sender, e) => Close();

        Controls.Add(lblJudul);
        Controls.Add(lblLangkah1);
        Controls.Add(pbPelanggan);
        Controls.Add(pnlEkorBubble);
        Controls.Add(pnlBubble);
        Controls.Add(lblLangkah2);
        Controls.Add(pbPizza);
        Controls.Add(lblLangkah3);
        Controls.Add(btnMengerti);
    }

    private Label BuatLangkah(string teks, int posisiY)
    {
        return new Label
        {
            Text = teks,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(220, posisiY),
            Size = new Size(850, 55),
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private PictureBox BuatGambar(
        string namaFile, Point posisi, Size ukuran)
    {
        string jalur = Path.Combine(AppContext.BaseDirectory, "Assets", namaFile);

        if (!File.Exists(jalur))
        {
            throw new FileNotFoundException($"Aset gambar tidak ditemukan: {namaFile}", jalur);
        }

        PictureBox gambar = new PictureBox
        {
            Location = posisi,
            Size = ukuran,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };

        using (Image sumber = Image.FromFile(jalur))
        {
            gambar.Image = new Bitmap(sumber);
        }

        gambar.Disposed += (sender, e) =>
        {
            gambar.Image?.Dispose();
        };

        return gambar;
    }
}