# YMH219-FlappyBird

Klavyeyle yönetilen bir kuşun borular arasından geçmeye çalıştığı, Flappy Bird benzeri bir Windows Forms oyunu. Oyun döngüsü bir zamanlayıcı ile çalışır; kuş, engeller ve zemin ortak bir soyut sınıftan türeyen nesnelerdir ve oyunun bütün kuralları arayüzden ayrı bir `OyunMotoru` sınıfında toplanmıştır.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `System.Windows.Forms.Timer` ile yaklaşık 60 kare/sn oyun döngüsü
- GDI+ (`System.Drawing`) ile çift tamponlu, titremesiz çizim
- `System.IO` (`StreamReader` / `StreamWriter`) ile rekorların dosyada saklanması
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-FlappyBird.git
   ```
2. `YMH219-FlappyBird.sln` dosyasını Visual Studio ile açın.
3. **F5** ile derleyip çalıştırın.

Gereksinimler: Windows ve Visual Studio 2022 veya üstü (".NET masaüstü geliştirme" iş yükü, .NET 10 SDK).

## Nasıl Oynanır

| Tuş | İşlev |
|---|---|
| Boşluk veya ↑ | Zıpla (ilk basış oyunu başlatır) |
| Fare sol tıklaması | Zıpla |
| P veya Esc | Duraklat / devam et |
| Enter | Oyun bitince yeni oyun |

Tuşu basılı tutmak kuşu art arda zıplatmaz; her zıplama için tuşu bırakıp yeniden basmak gerekir (`KeyDown` ve `KeyUp` birlikte kullanılır).

## Özellikler

**Asgari gereksinimler**

- Kuş klavyeyle yukarı zıplar, yer çekimiyle hızlanarak aşağı düşer.
- Ekranda sağdan sola kayan üç engel (boru çifti) vardır; soldan çıkan engel, en sağdaki engelin arkasına yeni bir boşluk yüksekliğiyle yeniden yerleştirilir.
- Kuş boruya veya zemine çarpınca oyun durur ve "OYUN BİTTİ" ekranı skorla birlikte gösterilir.
- Geçilen her engel için skor bir artar.
- "Yeni Oyun" düğmesi ve Enter tuşuyla yeniden başlatma.
- Hız, skor, seviye ve oyun durumu `OyunMotoru` sınıfının özellikleriyle yönetilir.

**İsteğe bağlı geliştirmeler**

- Her zorluk seviyesinin rekoru `%AppData%\YMH219-FlappyBird\rekorlar.txt` dosyasında saklanır; yeni rekor oyun sonunda ayrıca belirtilir.
- Her 5 puanda seviye atlanır ve engellerin hızı artar.
- Kolay, Normal ve Zor seviyeleri: boşluk yüksekliği, başlangıç hızı ve yer çekimi seviyeye göre değişir.

**Ek ayrıntılar**

- Pencere arka plana geçince oyun kendiliğinden duraklar.
- Art arda iki boşluk arasındaki yükseklik farkı sınırlıdır, böylece her engel geçilebilir.
- Ekran ölçeklemesi (%125, %150) açıkken oyun alanı orantılı olarak büyür.

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `OyunNesnesi` | Kuş, boru ve zeminin ortak soyut atası: konum, boyut ve `Ciz()` metodu |
| `Kus` | Zıplama, yer çekimi, kanat animasyonu ve çarpışma alanı |
| `BoruCifti` | Üst/alt boru ve aradaki boşluk; kayma, yeniden konumlanma ve çarpışma denetimi |
| `Zemin` | Kayan zemin |
| `ZorlukAyari` | Kolay, Normal ve Zor seviyelerinin ayarları |
| `OyunDurumu` | Hazır, Oynanıyor, Duraklatıldı, Bitti |
| `OyunMotoru` | Oyun kuralları: her adımda hareket, skor, seviye ve çarpışma; değişiklikleri olaylarla bildirir |
| `RekorDeposu` | Rekorların dosyadan okunması ve dosyaya yazılması |
| `OyunAlani` | Oyunu çizen, çift tamponlu özel kontrol |
| `AnaForm` | Klavye ve fare olayları, zamanlayıcı ve bilgi paneli |

## Ekran Görüntüleri

![Oyun sırasında: borular, skor ve bilgi paneli](screenshots/oyun.png)

![Oyun bitti ekranı ve yeni rekor](screenshots/oyun-bitti.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Ses efekti yoktur.
- Oyun penceresi sabit boyutludur, büyütülemez.
- Oyun döngüsü sabit adımlıdır; bilgisayar yavaşlarsa oyun da yavaşlar.
- Rekor dosyası elle bozulursa geçersiz satırlar yok sayılır, rekor 0'dan başlar.
