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
    }
}