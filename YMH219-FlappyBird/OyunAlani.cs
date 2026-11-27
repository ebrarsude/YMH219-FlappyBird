using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Oyunun çizildiği kontrol. Titremeyi önlemek için çift tamponlu çizim yapar ve
    /// OyunMotoru'ndaki bilgilere göre gökyüzünü, engelleri, zemini, kuşu ve durum yazılarını çizer.
    /// </summary>
    public class OyunAlani : Control
    {
        private readonly Font skorFontu = new Font("Segoe UI", 40f, FontStyle.Bold);
        private readonly Font baslikFontu = new Font("Segoe UI", 24f, FontStyle.Bold);
        private readonly Font metinFontu = new Font("Segoe UI", 12f, FontStyle.Regular);
        private readonly Font kalinMetinFontu = new Font("Segoe UI", 13f, FontStyle.Bold);

        private OyunMotoru? motor;
        private int rekor;
        private bool yeniRekor;

        public OyunAlani()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            TabStop = true;
        }

        /// <summary>Çizilecek oyunu bağlar.</summary>
        public void MotoruBagla(OyunMotoru oyunMotoru)
        {
            motor = oyunMotoru;
            Invalidate();
        }

        /// <summary>"Oyun bitti" ekranında gösterilecek rekor bilgisini ayarlar.</summary>
        public void RekorBilgisiniAyarla(int rekorSkoru, bool yeniRekorMu)
        {
            rekor = rekorSkoru;
            yeniRekor = yeniRekorMu;
            Invalidate();
        }

        /// <summary>Ok tuşları ve boşluk odak değiştirmesin, tuş olayı olarak gelsin.</summary>
        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Up:
                case Keys.Down:
                case Keys.Left:
                case Keys.Right:
                case Keys.Space:
                    return true;
                default:
                    return base.IsInputKey(keyData);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            // Oyun 480x640'lık mantıksal bir alanda çizilir. Ekran ölçeklemesi (ör. %125) kontrolü
            // büyütürse çizim de aynı oranda büyür.
            g.ScaleTransform(ClientSize.Width / OyunMotoru.AlanGenisligi,
                             ClientSize.Height / OyunMotoru.AlanYuksekligi);

            int adim = motor == null ? 0 : motor.AdimSayisi;
            GokyuzunuCiz(g, adim);

            if (motor == null)
                return;

            foreach (BoruCifti engel in motor.Engeller)
                engel.Ciz(g);

            motor.Zemin.Ciz(g);
            motor.Kus.Ciz(g);

            switch (motor.Durum)
            {
                case OyunDurumu.Hazir:
                    HazirEkraniniCiz(g);
                    break;
                case OyunDurumu.Oynaniyor:
                    SkoruCiz(g);
                    break;
                case OyunDurumu.Duraklatildi:
                    SkoruCiz(g);
                    KartCiz(g, new RectangleF(70, 220, 340, 130), "DURAKLATILDI",
                            "Devam etmek için P veya Esc tuşuna basın", Color.FromArgb(255, 183, 77));
                    break;
                case OyunDurumu.Bitti:
                    OyunBittiEkraniniCiz(g);
                    break;
            }
        }

        private static void GokyuzunuCiz(Graphics g, int adim)
        {
            RectangleF gokyuzu = new RectangleF(0, 0, OyunMotoru.AlanGenisligi, OyunMotoru.ZeminUstu + 2);
            using (LinearGradientBrush firca = new LinearGradientBrush(gokyuzu,
                       Color.FromArgb(79, 172, 254), Color.FromArgb(214, 240, 255), LinearGradientMode.Vertical))
            {
                g.FillRectangle(firca, gokyuzu);
            }

            // Güneş
            using (SolidBrush hale = new SolidBrush(Color.FromArgb(70, 255, 241, 118)))
            using (SolidBrush gunes = new SolidBrush(Color.FromArgb(255, 238, 88)))
            {
                g.FillEllipse(hale, 352, 42, 92, 92);
                g.FillEllipse(gunes, 368, 58, 60, 60);
            }

            // Yavaşça kayan bulutlar
            using (SolidBrush bulut = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
            {
                BulutCiz(g, bulut, Kaydir(40, adim * 0.25f), 110, 1.0f);
                BulutCiz(g, bulut, Kaydir(300, adim * 0.25f), 170, 0.8f);
                BulutCiz(g, bulut, Kaydir(170, adim * 0.15f), 60, 0.6f);
            }

            // Uzaktaki tepeler
            using (SolidBrush tepe = new SolidBrush(Color.FromArgb(129, 199, 132)))
            using (SolidBrush koyuTepe = new SolidBrush(Color.FromArgb(102, 187, 106)))
            {
                g.FillEllipse(tepe, -80, OyunMotoru.ZeminUstu - 70, 320, 180);
                g.FillEllipse(koyuTepe, 200, OyunMotoru.ZeminUstu - 50, 360, 170);
            }
        }

        /// <summary>Bulutun yatay konumunu kaydırır; ekranın solundan çıkan bulut sağdan geri gelir.</summary>
        private static float Kaydir(float baslangicX, float kayma)
        {
            float genislik = OyunMotoru.AlanGenisligi + 160;
            float x = (baslangicX - kayma) % genislik;
            if (x < -160)
                x += genislik;
            return x;
        }

        private static void BulutCiz(Graphics g, Brush firca, float x, float y, float olcek)
        {
            g.FillEllipse(firca, x, y + 10 * olcek, 60 * olcek, 34 * olcek);
            g.FillEllipse(firca, x + 28 * olcek, y, 62 * olcek, 44 * olcek);
            g.FillEllipse(firca, x + 66 * olcek, y + 12 * olcek, 56 * olcek, 32 * olcek);
        }

        private void SkoruCiz(Graphics g)
        {
            if (motor == null)
                return;

            using (GraphicsPath yol = new GraphicsPath())
            using (StringFormat bicim = new StringFormat { Alignment = StringAlignment.Center })
            using (Pen kontur = new Pen(Color.FromArgb(60, 40, 0), 6f) { LineJoin = LineJoin.Round })
            {
                yol.AddString(motor.Skor.ToString(), skorFontu.FontFamily, (int)FontStyle.Bold,
                              56f, new RectangleF(0, 26, OyunMotoru.AlanGenisligi, 80), bicim);
                g.DrawPath(kontur, yol);
                g.FillPath(Brushes.White, yol);
            }
        }

        private void HazirEkraniniCiz(Graphics g)
        {
            if (motor == null)
                return;

            KartCiz(g, new RectangleF(60, 330, 360, 150), "HAZIR MISIN?",
                    "Başlamak için BOŞLUK ya da ↑ tuşuna bas\nZorluk: " + motor.Zorluk.Ad,
                    Color.FromArgb(255, 213, 79));
        }

        private void OyunBittiEkraniniCiz(Graphics g)
        {
            if (motor == null)
                return;

            RectangleF kart = new RectangleF(60, 170, 360, 250);
            YuvarlakKutuCiz(g, kart, Color.FromArgb(215, 33, 33, 48));

            using (StringFormat orta = new StringFormat { Alignment = StringAlignment.Center })
            using (SolidBrush kirmizi = new SolidBrush(Color.FromArgb(255, 138, 128)))
            using (SolidBrush sari = new SolidBrush(Color.FromArgb(255, 213, 79)))
            using (SolidBrush acikGri = new SolidBrush(Color.FromArgb(207, 216, 220)))
            {
                g.DrawString("OYUN BİTTİ", baslikFontu, kirmizi, new RectangleF(kart.X, kart.Y + 18, kart.Width, 50), orta);
                g.DrawString("Skor: " + motor.Skor, kalinMetinFontu, Brushes.White,
                             new RectangleF(kart.X, kart.Y + 80, kart.Width, 30), orta);
                g.DrawString("Rekor (" + motor.Zorluk.Ad + "): " + rekor, metinFontu, acikGri,
                             new RectangleF(kart.X, kart.Y + 114, kart.Width, 30), orta);

                if (yeniRekor)
                    g.DrawString("★ YENİ REKOR! ★", kalinMetinFontu, sari,
                                 new RectangleF(kart.X, kart.Y + 150, kart.Width, 30), orta);

                g.DrawString("Yeni oyun için Enter'a basın", metinFontu, acikGri,
                             new RectangleF(kart.X, kart.Y + 200, kart.Width, 30), orta);
            }
        }

        /// <summary>Yarı saydam, köşeleri yuvarlak bir bilgi kartı çizer.</summary>
        private void KartCiz(Graphics g, RectangleF kart, string baslik, string aciklama, Color baslikRengi)
        {
            YuvarlakKutuCiz(g, kart, Color.FromArgb(200, 33, 33, 48));

            using (StringFormat orta = new StringFormat { Alignment = StringAlignment.Center })
            using (SolidBrush baslikFircasi = new SolidBrush(baslikRengi))
            using (SolidBrush aciklamaFircasi = new SolidBrush(Color.FromArgb(236, 239, 241)))
            {
                g.DrawString(baslik, baslikFontu, baslikFircasi, new RectangleF(kart.X, kart.Y + 18, kart.Width, 50), orta);
                g.DrawString(aciklama, metinFontu, aciklamaFircasi,
                             new RectangleF(kart.X + 10, kart.Y + 72, kart.Width - 20, kart.Height - 76), orta);
            }
        }

        private static void YuvarlakKutuCiz(Graphics g, RectangleF kutu, Color renk)
        {
            const float yaricap = 18f;
            using (GraphicsPath yol = new GraphicsPath())
            using (SolidBrush firca = new SolidBrush(renk))
            {
                yol.AddArc(kutu.X, kutu.Y, yaricap * 2, yaricap * 2, 180, 90);
                yol.AddArc(kutu.Right - yaricap * 2, kutu.Y, yaricap * 2, yaricap * 2, 270, 90);
                yol.AddArc(kutu.Right - yaricap * 2, kutu.Bottom - yaricap * 2, yaricap * 2, yaricap * 2, 0, 90);
                yol.AddArc(kutu.X, kutu.Bottom - yaricap * 2, yaricap * 2, yaricap * 2, 90, 90);
                yol.CloseFigure();
                g.FillPath(firca, yol);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                skorFontu.Dispose();
                baslikFontu.Dispose();
                metinFontu.Dispose();
                kalinMetinFontu.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
