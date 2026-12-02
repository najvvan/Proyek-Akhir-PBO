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
    }
}
