using System.Collections.Generic;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Bir zorluk seviyesinin oyun ayarları. Kolay, Normal ve Zor olmak üzere üç hazır ayar vardır.
    /// </summary>
    public sealed class ZorlukAyari
    {
        public static readonly ZorlukAyari Kolay = new ZorlukAyari("Kolay", 2.5f, 190f, 0.40f, 7.4f, 250f);
        public static readonly ZorlukAyari Normal = new ZorlukAyari("Normal", 3.0f, 165f, 0.45f, 7.8f, 235f);
        public static readonly ZorlukAyari Zor = new ZorlukAyari("Zor", 3.6f, 145f, 0.48f, 8.0f, 225f);

        private ZorlukAyari(string ad, float baslangicHizi, float boslukYuksekligi,
                            float yerCekimi, float ziplamaGucu, float boruAraligi)
        {
            Ad = ad;
            BaslangicHizi = baslangicHizi;
            BoslukYuksekligi = boslukYuksekligi;
            YerCekimi = yerCekimi;
            ZiplamaGucu = ziplamaGucu;
            BoruAraligi = boruAraligi;
        }

        public string Ad { get; }

        /// <summary>Boruların ilk seviyedeki kayma hızı (piksel/adım).</summary>
        public float BaslangicHizi { get; }

        /// <summary>Üst ve alt boru arasındaki boşluğun yüksekliği.</summary>
        public float BoslukYuksekligi { get; }

        /// <summary>Her adımda kuşun düşüş hızına eklenen değer.</summary>
        public float YerCekimi { get; }

        /// <summary>Zıplayınca kuşa verilen yukarı doğru hız.</summary>
        public float ZiplamaGucu { get; }

        /// <summary>Art arda gelen iki engel arasındaki yatay mesafe.</summary>
        public float BoruAraligi { get; }

        public static IReadOnlyList<ZorlukAyari> Tumu { get; } = new[] { Kolay, Normal, Zor };

        /// <summary>ComboBox seviyeyi bu metinle gösterir.</summary>
        public override string ToString()
        {
            return Ad;
        }
    }
}
