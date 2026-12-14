using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DapurPecahan.Logika;

namespace Aplikasi;

public class FormDapur : Form
{
    public bool LanjutLevelBerikutnya { get; private set; }

    public FormDapur(int level = 1)
    {
        Text = "Dapur Pecahan - Meja Dapur";
        ClientSize = new Size(1200, 680);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 252, 255);
        Font = new Font("Segoe UI", 14);

        BankPesanan bankPesanan = new BankPesanan();
        var daftarPesanan = bankPesanan.AmbilBerdasarkanLevel(level);
        JenisHidangan jenisDitampilkan = JenisHidangan.Pizza;

        DapurManager pengelola = new DapurManager(new PenyimpananJson());
        pengelola.MuatDaftarPesanan(daftarPesanan);
        pengelola.MulaiRonde(level);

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
            Text = $"Level {level} | Pesanan 1",
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.FromArgb(100, 120, 150),
            Location = new Point(820, 112),
            Size = new Size(320, 38),
            TextAlign = ContentAlignment.MiddleRight
        };

        Label lblNyawa = new Label
        {
            Text = "",
            Font = new Font("Segoe UI Symbol", 20),
            ForeColor = Color.FromArgb(230, 85, 100),
            Location = new Point(940, 70),
            Size = new Size(210, 45),
            TextAlign = ContentAlignment.MiddleRight,
            AutoSize = false
        };

        void PerbaruiNyawa()
        {
            int sisaNyawa = Math.Clamp(pengelola.Nyawa, 0, 3);
            lblNyawa.Text = new string('♥', sisaNyawa) + new string('♡', 3 - sisaNyawa);
        }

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
            Location = new Point(10, 10),
            Size = new Size(298, 42),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        };

        Panel pnlBubble = new Panel
        {
            Location = new Point(18, 58),
            Size = new Size(284, 118),
            BackColor = Color.Transparent
        };

        pnlBubble.Paint += (sender, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using Pen garis = new Pen(Color.Gray, 1);
            using SolidBrush putih = new SolidBrush(Color.White);

            Point[] titikBubble =
            {
                new Point(0, 0),
                new Point(283, 0),
                new Point(283, 95),
                new Point(157, 95),
                new Point(142, 114),
                new Point(127, 95),
                new Point(0, 95)
            };

            e.Graphics.FillPolygon(putih, titikBubble);
            e.Graphics.DrawPolygon(garis, titikBubble);
        };

        Label lblIsiPesanan = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(10, 6),
            Size = new Size(264, 83),
            AutoSize = false
        };

        string jalurPelanggan = Path.Combine(AppContext.BaseDirectory, "Assets", "pelanggan.png");

        PictureBox pbPelanggan = new PictureBox
        {
            Location = new Point(95, 182),
            Size = new Size(130, 115),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };

        if (File.Exists(jalurPelanggan))
        {
            using Image sumber = Image.FromFile(jalurPelanggan);
            pbPelanggan.Image = new Bitmap(sumber);
        }

        pnlBubble.Controls.Add(lblIsiPesanan);

        pnlPesanan.Controls.Add(lblPesanan);
        pnlPesanan.Controls.Add(pbPelanggan);
        pnlPesanan.Controls.Add(pnlBubble);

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

        PictureBox pbMakanan = new PictureBox
        {
            Location = new Point(275, 60),
            Size = new Size(200, 200),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };

        FormClosed += (sender, e) =>
        {
            pbPelanggan.Image?.Dispose();
            pbMakanan.Image?.Dispose();
            pengelola.Dispose();
        };

        Label lblTerpilih = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(225, 265),
            Size = new Size(300, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false,
            BackColor = Color.White
        };

        Label lblPembagian = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 115),
            Location = new Point(25, 95),
            Size = new Size(200, 35),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft
        };

        ComboBox cmbPembagian = new ComboBox
        {
            Location = new Point(25, 145),
            Size = new Size(165, 40),
            Font = new Font("Segoe UI", 13),
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        bool[] bagianTerpilih = Array.Empty<bool>();
        bool sedangSinkronCombo = false;

        void AturJumlahBagian(int jumlahBagian)
        {
            pengelola.PotongHidanganDiMeja(jumlahBagian);
            bagianTerpilih = new bool[jumlahBagian];
            lblTerpilih.Text = $"Terpilih: 0/{jumlahBagian} bagian";
            pbMakanan.Invalidate();
        }

        for (int b = 2; b <= 6; b++)
        {
            cmbPembagian.Items.Add($"{b} bagian");
        }

        cmbPembagian.SelectedIndexChanged += (sender, e) =>
        {
            if (sedangSinkronCombo || cmbPembagian.SelectedIndex < 0) return;

            int jumlahBagian = cmbPembagian.SelectedIndex + 2;
            AturJumlahBagian(jumlahBagian);
        };

        (int kolom, int baris) HitungKisi(int jumlahBagian)
        {
            if (jenisDitampilkan == JenisHidangan.Cokelat && pengelola.HidanganAktif is Cokelat cokelat)
                return (cokelat.Kolom, cokelat.Baris);

            return (jumlahBagian, 1);
        }

        pnlMakanan.Controls.Add(lblAreaMakanan);
        pnlMakanan.Controls.Add(pbMakanan);
        pnlMakanan.Controls.Add(lblTerpilih);
        pnlMakanan.Controls.Add(lblPembagian);
        pnlMakanan.Controls.Add(cmbPembagian);

        pbMakanan.MouseClick += (sender, e) =>
        {
            int jumlahBagian = bagianTerpilih.Length;
            if (jumlahBagian < 2) return;

            int indeks;

            if (jenisDitampilkan == JenisHidangan.Pizza)
            {
                float tengahX = pbMakanan.Width / 2f;
                float tengahY = pbMakanan.Height / 2f;

                float dx = e.X - tengahX;
                float dy = e.Y - tengahY;
                float radius = 78f;

                if (dx * dx + dy * dy > radius * radius)
                {
                    return;
                }

                double sudut = Math.Atan2(dy, dx) * 180 / Math.PI;
                sudut = (sudut + 450) % 360;

                indeks = (int)(sudut / (360.0 / jumlahBagian));
            }
            else
            {
                Rectangle areaMakanan = jenisDitampilkan == JenisHidangan.Cokelat
                    ? new Rectangle(19, 68, 160, 64)
                    : new Rectangle(28, 28, 144, 144);

                if (!areaMakanan.Contains(e.Location))
                {
                    return;
                }

                var (kolom, baris) = HitungKisi(jumlahBagian);
                int col = Math.Clamp((int)((e.X - areaMakanan.Left) / (areaMakanan.Width / (float)kolom)), 0, kolom - 1);
                int row = Math.Clamp((int)((e.Y - areaMakanan.Top) / (areaMakanan.Height / (float)baris)), 0, baris - 1);
                indeks = row * kolom + col;
            }

            bagianTerpilih[indeks] = !bagianTerpilih[indeks];

            int jumlahTerpilih = 0;
            foreach (bool dipilih in bagianTerpilih)
            {
                if (dipilih)
                {
                    jumlahTerpilih++;
                }
            }

            lblTerpilih.Text = $"Terpilih: {jumlahTerpilih}/{jumlahBagian} bagian";
            pbMakanan.Invalidate();
        };

        pbMakanan.Paint += (sender, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int jumlahBagian = bagianTerpilih.Length;
            if (jumlahBagian < 2) return;

            using SolidBrush warnaPilihan = new SolidBrush(Color.FromArgb(90, 50, 140, 240));
            using Pen garisPotongan = new Pen(Color.FromArgb(110, 65, 40), 2);

            if (jenisDitampilkan == JenisHidangan.Pizza)
            {
                Rectangle areaPizza = new Rectangle(22, 22, 156, 156);

                float tengahX = areaPizza.Left + areaPizza.Width / 2f;
                float tengahY = areaPizza.Top + areaPizza.Height / 2f;
                float radius = areaPizza.Width / 2f;

                float sudutPerBagian = 360f / jumlahBagian;

                for (int i = 0; i < jumlahBagian; i++)
                {
                    if (bagianTerpilih[i])
                    {
                        e.Graphics.FillPie(warnaPilihan, areaPizza, -90 + i * sudutPerBagian, sudutPerBagian);
                    }
                }

                for (int i = 0; i < jumlahBagian; i++)
                {
                    double sudut = (-90 + i * sudutPerBagian) * Math.PI / 180;

                    float ujungX = tengahX + (radius - 5) * (float)Math.Cos(sudut);
                    float ujungY = tengahY + (radius - 5) * (float)Math.Sin(sudut);

                    e.Graphics.DrawLine(garisPotongan, tengahX, tengahY, ujungX, ujungY);
                }
            }
            else
            {
                Rectangle areaMakanan = jenisDitampilkan == JenisHidangan.Cokelat
                    ? new Rectangle(19, 68, 160, 64)
                    : new Rectangle(28, 28, 144, 144);

                var (kolom, baris) = HitungKisi(jumlahBagian);
                float lebar = areaMakanan.Width / (float)kolom;
                float tinggi = areaMakanan.Height / (float)baris;

                for (int i = 0; i < jumlahBagian; i++)
                {
                    int posisiKolom = i % kolom;
                    int posisiBaris = i / kolom;

                    RectangleF potongan = new RectangleF(
                        areaMakanan.Left + posisiKolom * lebar,
                        areaMakanan.Top + posisiBaris * tinggi,
                        lebar,
                        tinggi);

                    if (bagianTerpilih[i])
                    {
                        e.Graphics.FillRectangle(warnaPilihan, potongan);
                    }
                }

                for (int c = 1; c < kolom; c++)
                {
                    float x = areaMakanan.Left + c * lebar;
                    e.Graphics.DrawLine(garisPotongan, x, areaMakanan.Top + 3, x, areaMakanan.Bottom - 3);
                }

                for (int r = 1; r < baris; r++)
                {
                    float y = areaMakanan.Top + r * tinggi;
                    e.Graphics.DrawLine(garisPotongan, areaMakanan.Left + 3, y, areaMakanan.Right - 3, y);
                }
            }
        };

        pbMakanan.Cursor = Cursors.Hand;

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
            Enabled = true,
            UseVisualStyleBackColor = false
        };

        btnSajikan.FlatAppearance.BorderSize = 0;

        bool menungguLanjut = false;

        ProgresPemain progresAwal = new PenyimpananJson().MuatProgres() ?? new ProgresPemain();

        int jumlahBerhasil = 0;

        if (progresAwal.PesananBerhasilPerLevel != null &&
            progresAwal.PesananBerhasilPerLevel.TryGetValue(
                level, out var pesananSelesai))
        {
            jumlahBerhasil = pesananSelesai.Count;
        }

        void TampilkanPesananAktif()
        {
            PerbaruiNyawa();
            Pesanan? pesanan = pengelola.PesananAktif;

            if (pesanan == null)
            {
                lblUmpanBalik.Text = $"Selamat! Semua pesanan Level {level} selesai.";

                btnSajikan.Text = "Selesai";
                btnSajikan.Enabled = false;
                pbMakanan.Enabled = false;
                cmbPembagian.Enabled = false;

                using FormHasil formHasil = new FormHasil(level, jumlahBerhasil, daftarPesanan.Count);
                formHasil.ShowDialog(this);
                LanjutLevelBerikutnya = formHasil.LanjutKeLevelBerikutnya;
                Close();

                return;
            }

            jenisDitampilkan = pesanan.Jenis;

            string teksPecahan = pesanan.TargetPecahan.ToString();
            lblIsiPesanan.Text = string.IsNullOrWhiteSpace(pesanan.Petunjuk)
                ? $"Sajikan {teksPecahan} bagian"
                : pesanan.Petunjuk.Contains(teksPecahan)
                    ? pesanan.Petunjuk
                    : $"{pesanan.Petunjuk}\nTarget: {teksPecahan}";

            int nomorPesananAktif = 0;

            foreach (Pesanan item in daftarPesanan)
            {
                nomorPesananAktif++;

                if (ReferenceEquals(item, pesanan))
                {
                    break;
                }
            }

            lblStatus.Text = $"Level {level} | Pesanan {nomorPesananAktif}";

            lblPembagian.Text = jenisDitampilkan switch
            {
                JenisHidangan.Pizza => "Bagi pizza:",
                JenisHidangan.Cokelat => "Bagi cokelat:",
                JenisHidangan.KueBolu => "Bagi bolu:",
                _ => "Bagi makanan:"
            };

            string namaGambarBaru = jenisDitampilkan switch
            {
                JenisHidangan.Pizza => "pizza_utuh.png",
                JenisHidangan.Cokelat => "cokelat_utuh.png",
                JenisHidangan.KueBolu => "bolu_utuh.png",
                _ => throw new NotSupportedException("Jenis makanan belum tersedia.")
            };

            string jalurGambarBaru = Path.Combine(AppContext.BaseDirectory, "Assets", namaGambarBaru);

            if (File.Exists(jalurGambarBaru))
            {
                using Image sumber = Image.FromFile(jalurGambarBaru);

                Image? gambarLama = pbMakanan.Image;
                pbMakanan.Image = new Bitmap(sumber);
                gambarLama?.Dispose();
            }
            else
            {
                MessageBox.Show($"Gambar tidak ditemukan: {namaGambarBaru}", "Dapur Pecahan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            int bagianAwal = pengelola.HidanganAktif!.JumlahBagian;
            sedangSinkronCombo = true;

            if (bagianAwal >= 2 && bagianAwal <= 6)
            {
                cmbPembagian.SelectedIndex = bagianAwal - 2;
                bagianTerpilih = new bool[bagianAwal];
                lblTerpilih.Text = $"Terpilih: 0/{bagianAwal} bagian";
            }
            else
            {
                cmbPembagian.SelectedIndex = -1;
                bagianTerpilih = Array.Empty<bool>();
                lblTerpilih.Text = "Pilih pembagian terlebih dahulu";
            }

            sedangSinkronCombo = false;

            menungguLanjut = false;

            btnSajikan.Text = "Sajikan";
            btnSajikan.Enabled = true;

            pbMakanan.Enabled = true;
            cmbPembagian.Enabled = true;

            lblUmpanBalik.Text = "Pilih potongan makanan sesuai pesanan.";
            lblUmpanBalik.BackColor = Color.FromArgb(235, 243, 255);
            lblUmpanBalik.ForeColor = Color.FromArgb(75, 100, 135);

            pbMakanan.Invalidate();
        }

        btnSajikan.Click += (sender, e) =>
        {
            if (menungguLanjut)
            {
                TampilkanPesananAktif();
                return;
            }

            if (bagianTerpilih.Length == 0)
            {
                lblUmpanBalik.Text = "Pilih jumlah pembagian makanan terlebih dahulu.";
                return;
            }

            int jumlahTerpilih = 0;
            foreach (bool dipilih in bagianTerpilih)
            {
                if (dipilih)
                {
                    jumlahTerpilih++;
                }
            }

            if (jumlahTerpilih == 0)
            {
                lblUmpanBalik.Text = "Pilih potongan makanan terlebih dahulu.";
                return;
            }

            pengelola.ResetPilihanDiMeja();

            for (int i = 0; i < bagianTerpilih.Length; i++)
            {
                if (bagianTerpilih[i])
                {
                    pengelola.PilihPotonganDiMeja(i);
                }
            }

            HasilEvaluasi hasil = pengelola.SajikanPesanan();

            PerbaruiNyawa();

            lblUmpanBalik.Text = hasil.Penjelasan;

            if (hasil.ApakahBenar)
            {
                ProgresPemain progresTerbaru = new PenyimpananJson().MuatProgres() ?? new ProgresPemain();

                if (progresTerbaru.PesananBerhasilPerLevel != null &&
                    progresTerbaru.PesananBerhasilPerLevel.TryGetValue(
                        level, out var daftarBerhasil))
                {
                    jumlahBerhasil = Math.Min(daftarBerhasil.Count, daftarPesanan.Count);
                }

                lblUmpanBalik.BackColor = Color.FromArgb(220, 245, 225);
                lblUmpanBalik.ForeColor = Color.FromArgb(35, 115, 60);

                if (pengelola.PesananAktif != null)
                {
                    menungguLanjut = true;

                    btnSajikan.Text = "Lanjut";
                    btnSajikan.Enabled = true;

                    pbMakanan.Enabled = false;
                    cmbPembagian.Enabled = false;
                }
                else
                {
                    TampilkanPesananAktif();
                }
            }
            else
            {
                lblUmpanBalik.BackColor = Color.FromArgb(255, 235, 230);
                lblUmpanBalik.ForeColor = Color.FromArgb(170, 65, 45);

                if (pengelola.Nyawa > 0)
                {
                    MessageBox.Show(
                        $"Jawabanmu belum tepat.\n\n" +
                        $"Nyawa berkurang 1.\n" +
                        $"Sisa nyawa: {pengelola.Nyawa}\n\n" +
                        "Tekan OK untuk mencoba lagi.",
                        "Nyawa Berkurang!",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                if (pengelola.Nyawa == 0)
                {
                    btnSajikan.Enabled = false;
                    pbMakanan.Enabled = false;
                    cmbPembagian.Enabled = false;

                    lblUmpanBalik.Text = "Nyawa habis! Kamu bisa melanjutkan lagi nanti.";

                    MessageBox.Show(
                        "Nyawa kamu sudah habis.\n\n" +
                        "Pesanan yang berhasil tetap tersimpan.\n" +
                        "Kamu bisa melanjutkan permainan saat masuk lagi.",
                        "Game Over",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                }
            }
        };

        Controls.Add(lblJudul);
        Controls.Add(lblStatus);
        Controls.Add(lblNyawa);
        Controls.Add(pnlPesanan);
        Controls.Add(pnlMakanan);
        Controls.Add(lblUmpanBalik);
        Controls.Add(btnKembali);
        Controls.Add(btnSajikan);

        Shown += (sender, e) =>
        {
            if (pengelola.PesananAktif == null)
            {
                DialogResult pilihan = MessageBox.Show($"Level {level} sudah selesai!\n\n" +
                    "Semua pesanan sudah kamu selesaikan.\n" + "Mau main lagi dari awal?",
                    "Level Selesai", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (pilihan == DialogResult.Yes)
                {
                    pengelola.MulaiRonde(level, mainLagi: true);
                    TampilkanPesananAktif();
                }
                else
                {
                    Close();
                }

                return;
            }

            TampilkanPesananAktif();
        };
    }
}