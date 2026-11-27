using System.Drawing;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Ekranın altındaki kayan zemin. Kuş buraya değerse oyun biter.
    /// </summary>
    public class Zemin : OyunNesnesi
    {
        private const float SeritAraligi = 24f;

        /// <summary>Zemin desenini kaydırmak için kullanılan kayma miktarı.</summary>
        private float kayma;

        public Zemin(float ustKenar, float genislik, float yukseklik)
        {
            X = 0;
            Y = ustKenar;
            Genislik = genislik;
            Yukseklik = yukseklik;
        }

        public void Kaydir(float hiz)
        {
            kayma = (kayma + hiz) % SeritAraligi;
        }

        public override void Ciz(Graphics g)
        {
            using (SolidBrush toprak = new SolidBrush(Color.FromArgb(222, 196, 140)))
            {
                g.FillRectangle(toprak, X, Y, Genislik, Yukseklik);
            }

            // Çimen bandı ve kayan çapraz şeritler hareket hissi verir.
            using (SolidBrush cimen = new SolidBrush(Color.FromArgb(124, 179, 66)))
            using (SolidBrush koyuCimen = new SolidBrush(Color.FromArgb(104, 159, 56)))
            {
                g.FillRectangle(cimen, X, Y, Genislik, 18);
                for (float x = -kayma - SeritAraligi; x < Genislik + SeritAraligi; x += SeritAraligi)
                {
                    PointF[] serit =
                    {
                        new PointF(x, Y + 18),
                        new PointF(x + 12, Y),
                        new PointF(x + 20, Y),
                        new PointF(x + 8, Y + 18)
                    };
                    g.FillPolygon(koyuCimen, serit);
                }
            }

            using (Pen ayirici = new Pen(Color.FromArgb(85, 139, 47), 3f))
            {
                g.DrawLine(ayirici, X, Y + 18, X + Genislik, Y + 18);
            }
        }
    }
}
