using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Oyuncunun yönettiği kuş. Zıplayınca yukarı fırlar, her adımda yer çekimiyle hızlanarak aşağı iner.
    /// </summary>
    public class Kus : OyunNesnesi
    {
        /// <summary>Dikey hız (piksel/adım). Eksi değer yukarı, artı değer aşağı hareket demektir.</summary>
        public float DikeyHiz { get; private set; }

        /// <summary>Kanat çırpma animasyonu için adım sayacı.</summary>
        private int kanatSayaci;

        public Kus(float x, float y)
        {
            X = x;
            Y = y;
            Genislik = 40;
            Yukseklik = 30;
        }

        /// <summary>
        /// Çarpışma denetiminde kullanılan alan. Çizimden biraz küçüktür; böylece boruya
        /// gözle değmeyen bir temas oyunu bitirmez.
        /// </summary>
        public RectangleF CarpismaAlani
        {
            get { return new RectangleF(X + 5, Y + 4, Genislik - 10, Yukseklik - 8); }
        }

        public void Zipla(float ziplamaGucu)
        {
            DikeyHiz = -ziplamaGucu;
        }

        /// <summary>Bir oyun adımında yer çekimini uygular ve kuşu dikey hızı kadar hareket ettirir.</summary>
        public void YerCekiminiUygula(float yerCekimi, float azamiDususHizi)
        {
            DikeyHiz = Math.Min(DikeyHiz + yerCekimi, azamiDususHizi);
            Y += DikeyHiz;
            kanatSayaci++;
        }

        /// <summary>Oyun başlamadan önce kuşun bulunduğu yerde hafifçe yukarı aşağı salınması.</summary>
        public void Suzul(int adim, float merkezY)
        {
            Y = merkezY + (float)Math.Sin(adim / 9.0) * 6f;
            DikeyHiz = 0;
            kanatSayaci++;
        }

        /// <summary>Kuş bir yere çarptığında ya da tavana değdiğinde dikey hızı sıfırlanır.</summary>
        public void Durdur()
        {
            DikeyHiz = 0;
        }

        public override void Ciz(Graphics g)
        {
            GraphicsState onceki = g.Save();

            // Kuş yükselirken burnu yukarı, düşerken aşağı döner.
            float aci = Math.Max(-25f, Math.Min(70f, DikeyHiz * 6f));
            g.TranslateTransform(X + Genislik / 2f, Y + Yukseklik / 2f);
            g.RotateTransform(aci);

            float yariG = Genislik / 2f;
            float yariY = Yukseklik / 2f;
            RectangleF govde = new RectangleF(-yariG, -yariY, Genislik, Yukseklik);

            using (LinearGradientBrush govdeFircasi = new LinearGradientBrush(govde,
                       Color.FromArgb(255, 236, 120), Color.FromArgb(255, 179, 0), LinearGradientMode.Vertical))
            using (Pen kontur = new Pen(Color.FromArgb(120, 72, 0), 2f))
            {
                g.FillEllipse(govdeFircasi, govde);
                g.DrawEllipse(kontur, govde);
            }

            // Karın
            using (SolidBrush karin = new SolidBrush(Color.FromArgb(255, 248, 214)))
            {
                g.FillEllipse(karin, -yariG + 6, 1, Genislik * 0.55f, yariY - 3);
            }

            // Kanat: birkaç adımda bir yukarı ve aşağı çırpılır.
            bool kanatYukarida = (kanatSayaci / 5) % 2 == 0;
            RectangleF kanat = kanatYukarida
                ? new RectangleF(-yariG + 3, -yariY + 4, 18, 11)
                : new RectangleF(-yariG + 3, -1, 18, 11);
            using (SolidBrush kanatFircasi = new SolidBrush(Color.FromArgb(255, 210, 60)))
            using (Pen kanatKonturu = new Pen(Color.FromArgb(120, 72, 0), 1.5f))
            {
                g.FillEllipse(kanatFircasi, kanat);
                g.DrawEllipse(kanatKonturu, kanat);
            }

            // Göz
            g.FillEllipse(Brushes.White, yariG - 17, -yariY + 3, 13, 13);
            g.DrawEllipse(Pens.Black, yariG - 17, -yariY + 3, 13, 13);
            g.FillEllipse(Brushes.Black, yariG - 10, -yariY + 7, 5, 6);

            // Gaga
            PointF[] gaga =
            {
                new PointF(yariG - 6, -1),
                new PointF(yariG + 10, 4),
                new PointF(yariG - 6, 9)
            };
            using (SolidBrush gagaFircasi = new SolidBrush(Color.FromArgb(255, 112, 67)))
            using (Pen gagaKonturu = new Pen(Color.FromArgb(150, 50, 20), 1.5f))
            {
                g.FillPolygon(gagaFircasi, gaga);
                g.DrawPolygon(gagaKonturu, gaga);
            }

            g.Restore(onceki);
        }
    }
}
