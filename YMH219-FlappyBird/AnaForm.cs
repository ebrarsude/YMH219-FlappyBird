using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Ana pencere: oyun alanını, skor panelini ve kontrolleri bir araya getirir.
    /// Klavye olaylarını OyunMotoru'na iletir, motordaki değişiklikleri ekrana yansıtır.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly OyunMotoru motor = new OyunMotoru();
        private readonly RekorDeposu rekorDeposu = new RekorDeposu(RekorDeposu.VarsayilanDosyaYolu());

        /// <summary>
        /// Zıplama tuşu basılı mı? Tuşu basılı tutmak art arda zıplatmasın diye
        /// KeyDown'da işaretlenir, KeyUp'ta kaldırılır.
        /// </summary>
        private bool ziplamaTusuBasili;

        public AnaForm()
        {
            InitializeComponent();

            motor.SkorDegisti += Motor_SkorDegisti;
            motor.SeviyeDegisti += Motor_SeviyeDegisti;
            motor.DurumDegisti += Motor_DurumDegisti;
            oyunAlani.MotoruBagla(motor);

            foreach (ZorlukAyari zorluk in ZorlukAyari.Tumu)
                cmbZorluk.Items.Add(zorluk);
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            RekorlariYukle();

            // Seçim değişince cmbZorluk_SelectedIndexChanged yeni oyunu kurar.
            cmbZorluk.SelectedItem = ZorlukAyari.Normal;

            oyunZamanlayicisi.Start();
            oyunAlani.Focus();
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            oyunZamanlayicisi.Stop();
        }

        // ------------------------------------------------------------------
        //  Oyun döngüsü
        // ------------------------------------------------------------------

        private void oyunZamanlayicisi_Tick(object sender, EventArgs e)
        {
            motor.Adim();
            oyunAlani.Invalidate();
        }

        private void YeniOyunBaslat()
        {
            ZorlukAyari zorluk = SeciliZorluk();
            motor.YeniOyun(zorluk);

            oyunAlani.RekorBilgisiniAyarla(rekorDeposu.RekoruGetir(zorluk), false);
            RekorEtiketiniGuncelle();
            oyunAlani.Focus();
        }

        private ZorlukAyari SeciliZorluk()
        {
            return cmbZorluk.SelectedItem as ZorlukAyari ?? ZorlukAyari.Normal;
        }

        // ------------------------------------------------------------------
        //  Klavye, fare ve düğmeler
        // ------------------------------------------------------------------

        private void AnaForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Space:
                case Keys.Up:
                    if (!ziplamaTusuBasili)
                    {
                        ziplamaTusuBasili = true;
                        motor.Zipla();
                    }
                    TusuTuket(e);
                    break;

                case Keys.P:
                case Keys.Escape:
                    motor.DuraklatVeyaSurdur();
                    TusuTuket(e);
                    break;

                case Keys.Enter:
                    if (motor.Durum == OyunDurumu.Bitti)
                        YeniOyunBaslat();
                    TusuTuket(e);
                    break;
            }
        }

        private void AnaForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                ziplamaTusuBasili = false;
                e.Handled = true;
            }
        }

        /// <summary>Oyun tuşları başka bir kontrole (ör. açılır liste) ulaşmasın.</summary>
        private static void TusuTuket(KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void oyunAlani_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                motor.Zipla();
        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            YeniOyunBaslat();
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            motor.DuraklatVeyaSurdur();
            oyunAlani.Focus();
        }

        private void cmbZorluk_SelectedIndexChanged(object sender, EventArgs e)
        {
            YeniOyunBaslat();
        }

        private void AnaForm_Deactivate(object sender, EventArgs e)
        {
            // Pencere arka plana geçince oyun kendiliğinden duraklar.
            motor.Duraklat();
        }

        // ------------------------------------------------------------------
        //  Motordan gelen olaylar
        // ------------------------------------------------------------------

        private void Motor_SkorDegisti(object? sender, EventArgs e)
        {
            lblSkor.Text = motor.Skor.ToString();
        }

        private void Motor_SeviyeDegisti(object? sender, EventArgs e)
        {
            lblSeviye.Text = "Seviye: " + motor.Seviye;
            lblHiz.Text = "Hız: " + motor.Hiz.ToString("0.0") + " px/adım";
        }

        private void Motor_DurumDegisti(object? sender, EventArgs e)
        {
            switch (motor.Durum)
            {
                case OyunDurumu.Hazir:
                    DurumGoster("HAZIR", Color.FromArgb(33, 150, 243));
                    break;
                case OyunDurumu.Oynaniyor:
                    DurumGoster("OYUNDA", Color.FromArgb(67, 160, 71));
                    break;
                case OyunDurumu.Duraklatildi:
                    DurumGoster("DURAKLATILDI", Color.FromArgb(251, 140, 0));
                    break;
                case OyunDurumu.Bitti:
                    DurumGoster("OYUN BİTTİ", Color.FromArgb(229, 57, 53));
                    OyunBitti();
                    break;
            }

            bool oyunSuruyor = motor.Durum == OyunDurumu.Oynaniyor || motor.Durum == OyunDurumu.Duraklatildi;
            btnDuraklat.Enabled = oyunSuruyor;
            btnDuraklat.Text = motor.Durum == OyunDurumu.Duraklatildi ? "Devam Et (P)" : "Duraklat (P)";

            // Oyun sürerken zorluk değiştirilemez.
            cmbZorluk.Enabled = !oyunSuruyor;

            oyunAlani.Invalidate();
        }

        private void DurumGoster(string metin, Color renk)
        {
            lblDurum.Text = metin;
            lblDurum.BackColor = renk;
        }

        /// <summary>Oyun bittiğinde skor rekoru geçtiyse rekor dosyaya kaydedilir.</summary>
        private void OyunBitti()
        {
            ZorlukAyari zorluk = motor.Zorluk;
            bool yeniRekor = rekorDeposu.RekorMu(zorluk, motor.Skor);

            if (yeniRekor)
            {
                try
                {
                    rekorDeposu.RekoruKaydet(zorluk, motor.Skor);
                    lblBilgi.Text = "";
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    lblBilgi.Text = "Rekor dosyaya kaydedilemedi:\n" + ex.Message;
                }
            }

            oyunAlani.RekorBilgisiniAyarla(rekorDeposu.RekoruGetir(zorluk), yeniRekor);
            RekorEtiketiniGuncelle();
        }

        // ------------------------------------------------------------------
        //  Rekorlar
        // ------------------------------------------------------------------

        private void RekorlariYukle()
        {
            try
            {
                rekorDeposu.Yukle();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                lblBilgi.Text = "Rekor dosyası okunamadı:\n" + ex.Message;
            }
        }

        private void RekorEtiketiniGuncelle()
        {
            ZorlukAyari zorluk = SeciliZorluk();
            lblRekor.Text = "Rekor (" + zorluk.Ad + "): " + rekorDeposu.RekoruGetir(zorluk);
        }
    }
}
