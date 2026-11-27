using System.Drawing;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Oyundaki görünür nesnelerin (kuş, boru, zemin) ortak atası.
    /// Her nesnenin bir konumu ve boyutu vardır ve kendini çizebilir.
    /// </summary>
    public abstract class OyunNesnesi
    {
        public float X { get; set; }

        public float Y { get; set; }

        public float Genislik { get; protected set; }

        public float Yukseklik { get; protected set; }

        /// <summary>Nesnenin ekranda kapladığı dikdörtgen.</summary>
        public RectangleF Sinirlar
        {
            get { return new RectangleF(X, Y, Genislik, Yukseklik); }
        }

        /// <summary>Alt sınıflar kendi görünüşlerini burada çizer (çok biçimlilik).</summary>
        public abstract void Ciz(Graphics g);
    }
}
