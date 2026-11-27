namespace YMH219_FlappyBird
{
    partial class AnaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.oyunAlani = new YMH219_FlappyBird.OyunAlani();
            this.pnlBilgi = new System.Windows.Forms.Panel();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.lblKisayollar = new System.Windows.Forms.Label();
            this.btnDuraklat = new System.Windows.Forms.Button();
            this.btnYeniOyun = new System.Windows.Forms.Button();
            this.cmbZorluk = new System.Windows.Forms.ComboBox();
            this.lblZorluk = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblHiz = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblRekor = new System.Windows.Forms.Label();
            this.lblSkor = new System.Windows.Forms.Label();
            this.lblSkorBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.oyunZamanlayicisi = new System.Windows.Forms.Timer(this.components);
            this.pnlBilgi.SuspendLayout();
            this.SuspendLayout();
            //
            // oyunAlani
            //
            this.oyunAlani.Location = new System.Drawing.Point(0, 0);
            this.oyunAlani.Name = "oyunAlani";
            this.oyunAlani.Size = new System.Drawing.Size(480, 640);
            this.oyunAlani.TabIndex = 0;
            this.oyunAlani.MouseDown += new System.Windows.Forms.MouseEventHandler(this.oyunAlani_MouseDown);
            //
            // pnlBilgi
            //
            this.pnlBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(51)))));
            this.pnlBilgi.Controls.Add(this.lblBilgi);
            this.pnlBilgi.Controls.Add(this.lblKisayollar);
            this.pnlBilgi.Controls.Add(this.btnDuraklat);
            this.pnlBilgi.Controls.Add(this.btnYeniOyun);
            this.pnlBilgi.Controls.Add(this.cmbZorluk);
            this.pnlBilgi.Controls.Add(this.lblZorluk);
            this.pnlBilgi.Controls.Add(this.lblDurum);
            this.pnlBilgi.Controls.Add(this.lblHiz);
            this.pnlBilgi.Controls.Add(this.lblSeviye);
            this.pnlBilgi.Controls.Add(this.lblRekor);
            this.pnlBilgi.Controls.Add(this.lblSkor);
            this.pnlBilgi.Controls.Add(this.lblSkorBaslik);
            this.pnlBilgi.Controls.Add(this.lblAltBaslik);
            this.pnlBilgi.Controls.Add(this.lblBaslik);
            this.pnlBilgi.Location = new System.Drawing.Point(480, 0);
            this.pnlBilgi.Name = "pnlBilgi";
            this.pnlBilgi.Size = new System.Drawing.Size(260, 640);
            this.pnlBilgi.TabIndex = 1;
            //
            // lblBilgi
            //
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(128)))));
            this.lblBilgi.Location = new System.Drawing.Point(21, 584);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(220, 48);
            this.lblBilgi.TabIndex = 13;
            //
            // lblKisayollar
            //
            this.lblKisayollar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(190)))), ((int)(((byte)(197)))));
            this.lblKisayollar.Location = new System.Drawing.Point(21, 498);
            this.lblKisayollar.Name = "lblKisayollar";
            this.lblKisayollar.Size = new System.Drawing.Size(220, 80);
            this.lblKisayollar.TabIndex = 12;
            this.lblKisayollar.Text = "Boşluk / ↑ : zıpla\r\nP / Esc : duraklat, devam et\r\nEnter : oyun bitince yeni oyun\r\nFare tıklaması : zıpla";
            //
            // btnDuraklat
            //
            this.btnDuraklat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.btnDuraklat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuraklat.Enabled = false;
            this.btnDuraklat.FlatAppearance.BorderSize = 0;
            this.btnDuraklat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuraklat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDuraklat.ForeColor = System.Drawing.Color.White;
            this.btnDuraklat.Location = new System.Drawing.Point(21, 442);
            this.btnDuraklat.Name = "btnDuraklat";
            this.btnDuraklat.Size = new System.Drawing.Size(220, 42);
            this.btnDuraklat.TabIndex = 11;
            this.btnDuraklat.TabStop = false;
            this.btnDuraklat.Text = "Duraklat (P)";
            this.btnDuraklat.UseVisualStyleBackColor = false;
            this.btnDuraklat.Click += new System.EventHandler(this.btnDuraklat_Click);
            //
            // btnYeniOyun
            //
            this.btnYeniOyun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnYeniOyun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeniOyun.FlatAppearance.BorderSize = 0;
            this.btnYeniOyun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniOyun.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnYeniOyun.ForeColor = System.Drawing.Color.White;
            this.btnYeniOyun.Location = new System.Drawing.Point(21, 392);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(220, 42);
            this.btnYeniOyun.TabIndex = 10;
            this.btnYeniOyun.TabStop = false;
            this.btnYeniOyun.Text = "Yeni Oyun";
            this.btnYeniOyun.UseVisualStyleBackColor = false;
            this.btnYeniOyun.Click += new System.EventHandler(this.btnYeniOyun_Click);
            //
            // cmbZorluk
            //
            this.cmbZorluk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbZorluk.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbZorluk.FormattingEnabled = true;
            this.cmbZorluk.Location = new System.Drawing.Point(21, 348);
            this.cmbZorluk.Name = "cmbZorluk";
            this.cmbZorluk.Size = new System.Drawing.Size(220, 25);
            this.cmbZorluk.TabIndex = 9;
            this.cmbZorluk.TabStop = false;
            this.cmbZorluk.SelectedIndexChanged += new System.EventHandler(this.cmbZorluk_SelectedIndexChanged);
            //
            // lblZorluk
            //
            this.lblZorluk.AutoSize = true;
            this.lblZorluk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblZorluk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(164)))), ((int)(((byte)(174)))));
            this.lblZorluk.Location = new System.Drawing.Point(21, 328);
            this.lblZorluk.Name = "lblZorluk";
            this.lblZorluk.Size = new System.Drawing.Size(52, 15);
            this.lblZorluk.TabIndex = 8;
            this.lblZorluk.Text = "ZORLUK";
            //
            // lblDurum
            //
            this.lblDurum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(21, 278);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(220, 30);
            this.lblDurum.TabIndex = 7;
            this.lblDurum.Text = "HAZIR";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblHiz
            //
            this.lblHiz.AutoSize = true;
            this.lblHiz.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHiz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(239)))), ((int)(((byte)(241)))));
            this.lblHiz.Location = new System.Drawing.Point(21, 242);
            this.lblHiz.Name = "lblHiz";
            this.lblHiz.Size = new System.Drawing.Size(113, 19);
            this.lblHiz.TabIndex = 6;
            this.lblHiz.Text = "Hız: 3,2 px/adım";
            //
            // lblSeviye
            //
            this.lblSeviye.AutoSize = true;
            this.lblSeviye.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSeviye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(239)))), ((int)(((byte)(241)))));
            this.lblSeviye.Location = new System.Drawing.Point(21, 216);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(62, 19);
            this.lblSeviye.TabIndex = 5;
            this.lblSeviye.Text = "Seviye: 1";
            //
            // lblRekor
            //
            this.lblRekor.AutoSize = true;
            this.lblRekor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRekor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(239)))), ((int)(((byte)(241)))));
            this.lblRekor.Location = new System.Drawing.Point(21, 190);
            this.lblRekor.Name = "lblRekor";
            this.lblRekor.Size = new System.Drawing.Size(117, 19);
            this.lblRekor.TabIndex = 4;
            this.lblRekor.Text = "Rekor (Normal): 0";
            //
            // lblSkor
            //
            this.lblSkor.AutoSize = true;
            this.lblSkor.Font = new System.Drawing.Font("Segoe UI", 40F, System.Drawing.FontStyle.Bold);
            this.lblSkor.ForeColor = System.Drawing.Color.White;
            this.lblSkor.Location = new System.Drawing.Point(14, 110);
            this.lblSkor.Name = "lblSkor";
            this.lblSkor.Size = new System.Drawing.Size(61, 72);
            this.lblSkor.TabIndex = 3;
            this.lblSkor.Text = "0";
            //
            // lblSkorBaslik
            //
            this.lblSkorBaslik.AutoSize = true;
            this.lblSkorBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSkorBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(164)))), ((int)(((byte)(174)))));
            this.lblSkorBaslik.Location = new System.Drawing.Point(21, 96);
            this.lblSkorBaslik.Name = "lblSkorBaslik";
            this.lblSkorBaslik.Size = new System.Drawing.Size(34, 15);
            this.lblSkorBaslik.TabIndex = 2;
            this.lblSkorBaslik.Text = "SKOR";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(164)))), ((int)(((byte)(174)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(22, 58);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(178, 13);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "YMH 219 · Nesne Tabanlı Programlama";
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.lblBaslik.Location = new System.Drawing.Point(18, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(160, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "FLAPPY KUŞ";
            //
            // oyunZamanlayicisi
            //
            this.oyunZamanlayicisi.Interval = 16;
            this.oyunZamanlayicisi.Tick += new System.EventHandler(this.oyunZamanlayicisi_Tick);
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(51)))));
            this.ClientSize = new System.Drawing.Size(740, 640);
            this.Controls.Add(this.pnlBilgi);
            this.Controls.Add(this.oyunAlani);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Kuş - YMH219";
            this.Deactivate += new System.EventHandler(this.AnaForm_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnaForm_FormClosing);
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AnaForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.AnaForm_KeyUp);
            this.pnlBilgi.ResumeLayout(false);
            this.pnlBilgi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private YMH219_FlappyBird.OyunAlani oyunAlani;
        private System.Windows.Forms.Panel pnlBilgi;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblSkorBaslik;
        private System.Windows.Forms.Label lblSkor;
        private System.Windows.Forms.Label lblRekor;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblHiz;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblZorluk;
        private System.Windows.Forms.ComboBox cmbZorluk;
        private System.Windows.Forms.Button btnYeniOyun;
        private System.Windows.Forms.Button btnDuraklat;
        private System.Windows.Forms.Label lblKisayollar;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Timer oyunZamanlayicisi;
    }
}
