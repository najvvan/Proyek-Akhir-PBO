using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormUtama : Form
{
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
            Size = new Size(800,80),
            Location = new Point(200, 130),
            AutoSize = false;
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
    }
}
