using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YMH219_FlappyBird
{
    /// <summary>
    /// Her zorluk seviyesinin en yüksek skorunu bir metin dosyasında saklar.
    /// Dosyanın her satırı "Seviye=Skor" biçimindedir, örneğin: Normal=14
    /// </summary>
    public class RekorDeposu
    {
        private readonly Dictionary<string, int> rekorlar =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public RekorDeposu(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        public string DosyaYolu { get; }

        /// <summary>Kullanıcının AppData klasöründe YMH219-FlappyBird\rekorlar.txt</summary>
        public static string VarsayilanDosyaYolu()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "YMH219-FlappyBird", "rekorlar.txt");
        }

        /// <summary>
        /// Rekorları dosyadan okur. Dosya yoksa bütün rekorlar 0 kabul edilir; biçimi bozuk satırlar atlanır.
        /// Dosya okunamazsa IOException veya UnauthorizedAccessException fırlatır.
        /// </summary>
        public void Yukle()
        {
            rekorlar.Clear();

            if (!File.Exists(DosyaYolu))
                return;

            using (StreamReader okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8))
            {
                string? satir;
                while ((satir = okuyucu.ReadLine()) != null)
                {
                    string[] parcalar = satir.Split('=');
                    if (parcalar.Length != 2)
                        continue;

                    string seviye = parcalar[0].Trim();
                    if (seviye.Length > 0 && int.TryParse(parcalar[1].Trim(), out int skor) && skor >= 0)
                        rekorlar[seviye] = Math.Max(skor, RekoruGetir(seviye));
                }
            }
        }

        public int RekoruGetir(ZorlukAyari zorluk)
        {
            return RekoruGetir(zorluk.Ad);
        }

        /// <summary>Skor o seviyenin rekorunu geçiyor mu?</summary>
        public bool RekorMu(ZorlukAyari zorluk, int skor)
        {
            return skor > RekoruGetir(zorluk);
        }

        /// <summary>
        /// Yeni rekoru bellekte günceller ve bütün rekorları dosyaya yazar.
        /// Yazılamazsa IOException veya UnauthorizedAccessException fırlatır; bellekteki rekor yine de güncellenmiş olur.
        /// </summary>
        public void RekoruKaydet(ZorlukAyari zorluk, int skor)
        {
            rekorlar[zorluk.Ad] = skor;

            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            using (StreamWriter yazici = new StreamWriter(DosyaYolu, false, Encoding.UTF8))
            {
                foreach (KeyValuePair<string, int> rekor in rekorlar)
                    yazici.WriteLine(rekor.Key + "=" + rekor.Value);
            }
        }

        private int RekoruGetir(string seviye)
        {
            return rekorlar.TryGetValue(seviye, out int rekor) ? rekor : 0;
        }
    }
}
