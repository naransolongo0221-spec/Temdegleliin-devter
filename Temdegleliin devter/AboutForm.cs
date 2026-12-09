using System;
using System.Drawing;
using System.Windows.Forms;

namespace Temdegleliin_devter
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();

            this.Text = "About";
            this.ClientSize = new Size(375, 345);
            this.BackColor = Color.FromArgb(0, 128, 128);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            this.Load += AboutForm_Load;
        }

        private void AboutForm_Load(object? sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Location = new Point(
                    this.Owner.Left + (this.Owner.Width - this.Width) / 2,
                    this.Owner.Top + (this.Owner.Height - this.Height) / 2
                );
            }
            else
            {
                this.CenterToScreen();
            }

            this.Controls.Clear();

            string[] lines =
            {
                "Тэмдэглэлийн дэвтэр",
                "Version 1.0",
                "Copyright : © 2019 МЗБ-3 (МУБИС)",
                "All rights reserved",
                "Оюутан: О.Нарансолонго",
                "Оюутны код: M.IT24D002"
            };

            int leftX = 30;
            int topY = 24;
            int lineGap = 42;

            for (int i = 0; i < lines.Length; i++)
            {
                Label lbl = new Label
                {
                    Text = lines[i],
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 11.5f, FontStyle.Regular),
                    AutoSize = true,
                    Location = new Point(leftX, topY + i * lineGap)
                };
                this.Controls.Add(lbl);
            }

            Button btnOk = new Button
            {
                Text = "OK",
                Size = new Size(64, 28),
                Location = new Point(280, 290),
                BackColor = Color.FromArgb(0, 128, 128),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                FlatStyle = FlatStyle.Standard
            };
            btnOk.Click += button1_Click;

            this.Controls.Add(btnOk);
            this.AcceptButton = btnOk;
            this.CancelButton = btnOk;
            this.ActiveControl = btnOk;
        }

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}