using System.Drawing;
using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Arasında kuşun geçeceği bir boşluk bulunan üst ve alt boru ikilisi (engel).
    /// Sağdan sola kayar; ekranın solundan çıkınca yeniden sağa yerleştirilir.
    /// </summary>
    public class BoruCifti : OyunNesnesi
    {
        public const float BoruGenisligi = 72f;

        private const float KapakYuksekligi = 24f;
        private const float KapakTasmasi = 5f;

        /// <summary>Boşluğun üst kenarının Y koordinatı.</summary>
        public float BoslukUstu { get; private set; }

        public float BoslukYuksekligi { get; }

        /// <summary>Zeminin başladığı Y koordinatı; alt boru buraya kadar uzanır.</summary>
        public float ZeminUstu { get; }

        /// <summary>Kuş bu engeli geçti mi? Aynı engel için iki kez puan verilmesini önler.</summary>
        public bool Gecildi { get; private set; }

        public BoruCifti(float x, float boslukUstu, float boslukYuksekligi, float zeminUstu)
        {
            X = x;
            Y = 0;
            Genislik = BoruGenisligi;
            Yukseklik = zeminUstu;
            BoslukUstu = boslukUstu;
            BoslukYuksekligi = boslukYuksekligi;
            ZeminUstu = zeminUstu;
        }

        public RectangleF UstBoru
        {
            get { return new RectangleF(X, 0, Genislik, BoslukUstu); }
        }

        public RectangleF AltBoru
        {
            get
            {
                float ust = BoslukUstu + BoslukYuksekligi;
                return new RectangleF(X, ust, Genislik, ZeminUstu - ust);
            }
        }

        public float SagKenar
        {
            get { return X + Genislik; }
        }

        public void Kaydir(float hiz)
        {
            X -= hiz;
        }

        /// <summary>Ekrandan çıkan engeli yeni bir konuma ve yeni bir boşluk yüksekliğine taşır.</summary>
        public void YenidenKonumlandir(float yeniX, float yeniBoslukUstu)
        {
            X = yeniX;
            BoslukUstu = yeniBoslukUstu;
            Gecildi = false;
        }

        public void GecildiOlarakIsaretle()
        {
            Gecildi = true;
        }

        public bool CarpiyorMu(RectangleF alan)
        {
            return alan.IntersectsWith(UstBoru) || alan.IntersectsWith(AltBoru);
        }

        public override void Ciz(Graphics g)
        {
            BoruCiz(g, UstBoru, true);
            BoruCiz(g, AltBoru, false);
        }

        private static void BoruCiz(Graphics g, RectangleF boru, bool ustBoru)
        {
            if (boru.Height <= 0)
                return;

            using (LinearGradientBrush govde = new LinearGradientBrush(boru,
                       Color.FromArgb(129, 199, 132), Color.FromArgb(46, 125, 50), LinearGradientMode.Horizontal))
            using (Pen kontur = new Pen(Color.FromArgb(27, 94, 32), 2f))
            {
                g.FillRectangle(govde, boru);
                g.DrawRectangle(kontur, boru.X, boru.Y, boru.Width, boru.Height);

                // Borunun boşluğa bakan ucundaki geniş kapak
                float kapakY = ustBoru ? boru.Bottom - KapakYuksekligi : boru.Top;
                RectangleF kapak = new RectangleF(boru.X - KapakTasmasi, kapakY, boru.Width + 2 * KapakTasmasi, KapakYuksekligi);
                using (LinearGradientBrush kapakFircasi = new LinearGradientBrush(kapak,
                           Color.FromArgb(165, 214, 167), Color.FromArgb(56, 142, 60), LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(kapakFircasi, kapak);
                }
                g.DrawRectangle(kontur, kapak.X, kapak.Y, kapak.Width, kapak.Height);
            }

            // Parlama şeridi
            using (SolidBrush parlama = new SolidBrush(Color.FromArgb(70, 255, 255, 255)))
            {
                g.FillRectangle(parlama, boru.X + 10, boru.Y, 8, boru.Height);
            }
        }
    }
}
