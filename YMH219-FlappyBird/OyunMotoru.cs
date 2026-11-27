using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Oyunun kurallarını işleten sınıf: kuşun hareketi, engellerin kayması, skor, seviye ve çarpışma.
    /// Arayüzden bağımsızdır; form zamanlayıcının her tikinde Adim() metodunu çağırır ve sonucu çizer.
    /// </summary>
    public class OyunMotoru
    {
        // Mantıksal oyun alanının ölçüleri (piksel)
        public const float AlanGenisligi = 480f;
        public const float AlanYuksekligi = 640f;
        public const float ZeminYuksekligi = 90f;
        public const float ZeminUstu = AlanYuksekligi - ZeminYuksekligi;

        public const int EngelSayisi = 3;
        public const int SeviyeBasinaSkor = 5;
        public const float SeviyeBasinaHizArtisi = 0.4f;
        public const float AzamiHiz = 6.0f;
        public const float AzamiDususHizi = 10f;

        private const float KusBaslangicX = 110f;
        private const float KusBaslangicY = 250f;

        /// <summary>Boşluk ekranın tepesine ya da zemine bu mesafeden fazla yaklaşmaz.</summary>
        private const float BoslukKenarPayi = 60f;

        /// <summary>İlk engel ekranın sağ kenarından bu kadar uzakta başlar.</summary>
        private const float IlkEngelUzakligi = 120f;

        /// <summary>
        /// Art arda iki engelin boşlukları arasındaki en büyük yükseklik farkı.
        /// Böylece kuşun yetişemeyeceği kadar uzak bir boşluk çıkmaz.
        /// </summary>
        public const float AzamiBoslukFarki = 130f;

        private readonly Random rastgele;
        private readonly List<BoruCifti> engeller = new List<BoruCifti>();

        public OyunMotoru()
            : this(new Random())
        {
        }

        /// <summary>Rastgele sayı üreteci dışarıdan verilebilir; böylece testlerde engeller hep aynı yerde çıkar.</summary>
        public OyunMotoru(Random rastgele)
        {
            this.rastgele = rastgele;
            Zemin = new Zemin(ZeminUstu, AlanGenisligi, ZeminYuksekligi);
            Kus = new Kus(KusBaslangicX, KusBaslangicY);
            Zorluk = ZorlukAyari.Normal;
            YeniOyun(ZorlukAyari.Normal);
        }

        public event EventHandler? SkorDegisti;

        public event EventHandler? SeviyeDegisti;

        public event EventHandler? DurumDegisti;

        public Kus Kus { get; private set; }

        public Zemin Zemin { get; }

        public IReadOnlyList<BoruCifti> Engeller
        {
            get { return engeller; }
        }

        public ZorlukAyari Zorluk { get; private set; }

        public OyunDurumu Durum { get; private set; }

        public int Skor { get; private set; }

        public int Seviye { get; private set; }

        /// <summary>Engellerin şu anki kayma hızı (piksel/adım). Seviye arttıkça büyür.</summary>
        public float Hiz { get; private set; }

        /// <summary>Yeni oyundan beri işlenen adım sayısı; bulut ve salınma animasyonlarında kullanılır.</summary>
        public int AdimSayisi { get; private set; }

        /// <summary>Oyunu verilen zorlukla baştan kurar. İlk zıplamaya kadar oyun "Hazır" durumda bekler.</summary>
        public void YeniOyun(ZorlukAyari zorluk)
        {
            Zorluk = zorluk;
            Kus = new Kus(KusBaslangicX, KusBaslangicY);
            Skor = 0;
            Seviye = 1;
            Hiz = zorluk.BaslangicHizi;
            AdimSayisi = 0;

            engeller.Clear();
            float x = AlanGenisligi + IlkEngelUzakligi;
            float? oncekiBosluk = null;
            for (int i = 0; i < EngelSayisi; i++)
            {
                float bosluk = RastgeleBoslukUstu(oncekiBosluk);
                engeller.Add(new BoruCifti(x, bosluk, zorluk.BoslukYuksekligi, ZeminUstu));
                oncekiBosluk = bosluk;
                x += zorluk.BoruAraligi;
            }

            Durum = OyunDurumu.Hazir;
            SkorDegisti?.Invoke(this, EventArgs.Empty);
            SeviyeDegisti?.Invoke(this, EventArgs.Empty);
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Zıplama tuşuna basıldı. Oyun hazırsa başlatır; oynanıyorsa kuşu zıplatır.</summary>
        public void Zipla()
        {
            if (Durum == OyunDurumu.Hazir)
                DurumuDegistir(OyunDurumu.Oynaniyor);

            if (Durum == OyunDurumu.Oynaniyor)
                Kus.Zipla(Zorluk.ZiplamaGucu);
        }

        public void DuraklatVeyaSurdur()
        {
            if (Durum == OyunDurumu.Oynaniyor)
                DurumuDegistir(OyunDurumu.Duraklatildi);
            else if (Durum == OyunDurumu.Duraklatildi)
                DurumuDegistir(OyunDurumu.Oynaniyor);
        }

        /// <summary>Oyun sürüyorsa duraklatır (örneğin pencere arka plana geçtiğinde).</summary>
        public void Duraklat()
        {
            if (Durum == OyunDurumu.Oynaniyor)
                DurumuDegistir(OyunDurumu.Duraklatildi);
        }

        /// <summary>Oyun döngüsünün tek adımı: hareket, yeniden konumlandırma, skor ve çarpışma.</summary>
        public void Adim()
        {
            if (Durum == OyunDurumu.Hazir)
            {
                // Oyun başlamadan kuş yerinde salınır, zemin kayar.
                AdimSayisi++;
                Kus.Suzul(AdimSayisi, KusBaslangicY);
                Zemin.Kaydir(Zorluk.BaslangicHizi);
                return;
            }

            if (Durum != OyunDurumu.Oynaniyor)
                return;

            AdimSayisi++;

            Kus.YerCekiminiUygula(Zorluk.YerCekimi, AzamiDususHizi);
            if (Kus.Y < 0)
            {
                // Tavan oyunu bitirmez; kuş yalnızca daha yukarı çıkamaz.
                Kus.Y = 0;
                Kus.Durdur();
            }

            foreach (BoruCifti engel in engeller)
                engel.Kaydir(Hiz);
            Zemin.Kaydir(Hiz);

            EkrandanCikanlariYenidenKonumlandir();
            GecilenEngelleriSay();
            CarpismalariDenetle();
        }

        /// <summary>Solda ekrandan çıkan engel, en sağdaki engelin bir aralık ötesine taşınır.</summary>
        private void EkrandanCikanlariYenidenKonumlandir()
        {
            foreach (BoruCifti engel in engeller)
            {
                if (engel.SagKenar < 0)
                {
                    BoruCifti enSagdaki = engeller.OrderByDescending(e => e.X).First();
                    engel.YenidenKonumlandir(enSagdaki.X + Zorluk.BoruAraligi,
                                             RastgeleBoslukUstu(enSagdaki.BoslukUstu));
                }
            }
        }

        /// <summary>Kuşun tamamen geride bıraktığı her engel için bir puan verilir.</summary>
        private void GecilenEngelleriSay()
        {
            foreach (BoruCifti engel in engeller)
            {
                if (!engel.Gecildi && engel.SagKenar < Kus.X)
                {
                    engel.GecildiOlarakIsaretle();
                    Skor++;
                    SkorDegisti?.Invoke(this, EventArgs.Empty);

                    if (Skor % SeviyeBasinaSkor == 0)
                        SeviyeAtla();
                }
            }
        }

        private void SeviyeAtla()
        {
            Seviye++;
            Hiz = Math.Min(Zorluk.BaslangicHizi + (Seviye - 1) * SeviyeBasinaHizArtisi, AzamiHiz);
            SeviyeDegisti?.Invoke(this, EventArgs.Empty);
        }

        private void CarpismalariDenetle()
        {
            if (Kus.Sinirlar.Bottom >= ZeminUstu)
            {
                Kus.Y = ZeminUstu - Kus.Yukseklik;
                Kus.Durdur();
                DurumuDegistir(OyunDurumu.Bitti);
                return;
            }

            RectangleF kusAlani = Kus.CarpismaAlani;
            if (engeller.Any(e => e.CarpiyorMu(kusAlani)))
            {
                Kus.Durdur();
                DurumuDegistir(OyunDurumu.Bitti);
            }
        }

        /// <summary>
        /// Yeni bir boşluğun üst kenarını rastgele seçer. Önceki engelin boşluğu verilmişse
        /// yeni boşluk ondan en fazla AzamiBoslukFarki kadar uzak olur.
        /// </summary>
        private float RastgeleBoslukUstu(float? oncekiBoslukUstu)
        {
            float enAz = BoslukKenarPayi;
            float enCok = ZeminUstu - Zorluk.BoslukYuksekligi - BoslukKenarPayi;

            if (oncekiBoslukUstu.HasValue)
            {
                enAz = Math.Max(enAz, oncekiBoslukUstu.Value - AzamiBoslukFarki);
                enCok = Math.Min(enCok, oncekiBoslukUstu.Value + AzamiBoslukFarki);
            }

            return enAz + (float)rastgele.NextDouble() * (enCok - enAz);
        }

        private void DurumuDegistir(OyunDurumu yeniDurum)
        {
            if (Durum == yeniDurum)
                return;

            Durum = yeniDurum;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }
    }
}
