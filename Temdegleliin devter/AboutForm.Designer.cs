namespace Temdegleliin_devter
{
    partial class AboutForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            button1 = new Button();
            Оюутан = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Teal;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.ForeColor = SystemColors.Window;
            textBox1.Location = new Point(197, 96);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(340, 20);
            textBox1.TabIndex = 0;
            textBox1.Text = "Тэмдэглэлийн дэвтэр";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Teal;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.ForeColor = SystemColors.Window;
            textBox2.Location = new Point(195, 150);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(208, 20);
            textBox2.TabIndex = 1;
            textBox2.Text = "Version  1.0";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.Teal;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.ForeColor = SystemColors.Window;
            textBox3.Location = new Point(195, 201);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(342, 20);
            textBox3.TabIndex = 2;
            textBox3.Text = "Copyright : © 2019  МЗБ-3 (МУБИС)";
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.Teal;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.ForeColor = SystemColors.Window;
            textBox4.Location = new Point(195, 255);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(208, 20);
            textBox4.TabIndex = 3;
            textBox4.Text = "All rights reserved";
            // 
            // button1
            // 
            button1.Location = new Point(477, 360);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 4;
            button1.Text = "OK";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Оюутан
            // 
            Оюутан.BackColor = Color.Teal;
            Оюутан.BorderStyle = BorderStyle.None;
            Оюутан.Cursor = Cursors.SizeNS;
            Оюутан.ForeColor = SystemColors.Window;
            Оюутан.Location = new Point(197, 301);
            Оюутан.Name = "Оюутан";
            Оюутан.Size = new Size(125, 20);
            Оюутан.TabIndex = 5;
            Оюутан.Text = "Оюутан:";
            Оюутан.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(268, 301);
            label1.Name = "label1";
            label1.Size = new Size(125, 20);
            label1.TabIndex = 6;
            label1.Text = "О.Нарансолонго";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(195, 344);
            label2.Name = "label2";
            label2.Size = new Size(96, 20);
            label2.TabIndex = 7;
            label2.Text = "Оюутны код:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(297, 344);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 8;
            label3.Text = "M.IT24D002";
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(707, 416);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Оюутан);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "AboutForm";
            Text = "About";
            Load += AboutForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Button button1;
        private TextBox Оюутан;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}