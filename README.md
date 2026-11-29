# YMH219 - Klavye Olay Kaydedici (KeyEventLogger)

Windows Forms ile yazılmış **eğitsel** bir klavye olayı kaydedicisidir. Uygulama,
**yalnızca kendi penceresi odaktayken** basılan tuşları zaman damgasıyla listeler,
istatistiklerini çıkarır ve istenirse bir `.txt` dosyasına yazar.

Ders: YMH219 Nesne Tabanlı Programlama — `KeyDown` / `KeyUp` olayları, `KeyPreview`,
koleksiyonlar ve dosya işlemleri konularının uygulamasıdır.

## ⚠️ Güvenlik sınırı (önemli)

Bu proje bir "keylogger" **değildir** ve kasıtlı olarak öyle olamayacak şekilde yazılmıştır:

| Yapılan | Yapılmayan |
| --- | --- |
| Formun kendi `KeyDown` / `KeyUp` olayları (`KeyPreview = true`) | Global klavye hook'u (`SetWindowsHookEx`) **yok** |
| Kayıt yalnızca kullanıcı "Kaydı Başlat" dediğinde başlar | Arka planda / gizli çalışma **yok** |
| Veriler sadece bellekte tutulur, kullanıcı isterse dosyaya yazılır | Ağ üzerinden gönderim **yok** |
| Pencere kapandığında her şey silinir | Otomatik başlatma (registry / startup) **yok** |

Yani uygulama başka programlarda yazdıklarınızı **göremez**. Pencere odağı
başka bir uygulamaya geçtiği anda kayıt fiilen durur.

## Kullanılan teknolojiler

| Teknoloji | Sürüm / Not |
| --- | --- |
| C# | 12 (`net8.0` dil sürümü) |
| .NET | 8.0 (`net8.0-windows`) |
| Windows Forms | `UseWindowsForms=true` |
| Nullable referans tipleri | Açık (`<Nullable>enable</Nullable>`) |
| NuGet paketi | **Yok** — yalnızca .NET temel kütüphaneleri |

## Kurulum ve çalıştırma

### `dotnet` komut satırı ile

```bash
git clone https://github.com/yunusemec/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet build
dotnet run
```

### Visual Studio ile

1. Visual Studio 2022 (17.8+) ile `KeyEventLogger.csproj` dosyasını açın.
2. ".NET Masaüstü Geliştirme" iş yükünün kurulu olduğundan emin olun.
3. `F5` ile çalıştırın.

> Gereksinim: .NET 8 SDK (veya çalıştırmak için .NET 8 Desktop Runtime).

## Temel özellikler

**Asgari gereksinimler**

- `KeyPreview = true` ile formun `KeyDown` ve `KeyUp` olaylarının yakalanması
- Her olay için **zaman (HH:mm:ss.fff)**, **olay türü**, **tuş adı** ve **yardımcı tuşlar** (Ctrl / Shift / Alt)
- **Kaydı Başlat / Kaydı Durdur / Listeyi Temizle / .txt Dosyasına Kaydet** düğmeleri
- Yeşil **KAYIT AÇIK** – gri **KAYIT KAPALI** durum göstergesi ve alt durum şeridi
- `SaveFileDialog` + `StreamWriter` ile dosyaya yazma, `IOException` ve izin hatalarının yakalanması

**İsteğe bağlı olarak eklenenler**

- Toplam olay sayısı, toplam tuş vuruşu ve **en sık basılan 5 tuş** istatistiği
- **Zaman aralığı filtresi**: iki saat alanı arasına düşen kayıtları listeleme ve filtreyi kaldırma
- Filtre uygulanmışken kaydetme yapılırsa yalnızca **görünen** kayıtlar dosyaya yazılır
- Tuşa basma / bırakma olaylarının listede farklı renklerle gösterilmesi
- Listeye sağ tıklayarak seçili satırları veya tüm listeyi **panoya kopyalama**
- `Program.cs` içinde `ThreadException` / `UnhandledException` koruması — beklenmedik bir
  hatada uygulama çökmek yerine uyarı penceresi gösterir

## Sınıf yapısı

| Sınıf | Sorumluluk |
| --- | --- |
| `Modeller.OlayTuru` | Olay türünü belirten `enum`: `TusaBasildi`, `TusBirakildi`, `KarakterUretildi` |
| `Modeller.TusKaydi` | Tek bir klavye olayını temsil eden model. Salt okunur property'ler, hesaplanmış `TurMetni` / `YardimcilarMetni` / `ZamanMetni` property'leri ve `ToString()` ezmesi |
| `Servisler.KayitYoneticisi` | Kayıt mantığının tamamı: `Baslat` / `Durdur` / `Temizle` / `Ekle`, `EnSikTuslar`, `AraliktakiKayitlar`, `IstatistikOzeti`. `KayitEklendi` ve `DurumDegisti` olaylarını yayınlar |
| `Servisler.DosyaKaydedici` | Kayıtları başlık + istatistik özetiyle birlikte `.txt` dosyasına yazar (`StreamWriter`, `using`) |
| `AnaForm` | Yalnızca arayüz: denetimleri oluşturur, olayları bağlar, listeyi ve istatistik panelini günceller, hata mesajlarını gösterir |
| `Program` | Giriş noktası ve genel hata yakalayıcı |

Mantığın tamamı `Servisler` katmanındadır; `AnaForm` iş kuralı içermez. Böylece
`KayitYoneticisi` arayüzden bağımsız olarak test edilebilir.

## Ekran görüntüleri

**Açılış ekranı — kayıt kapalı**

![Ana ekran](screenshots/01-ana-ekran.png)

**Kayıt açıkken — olaylar ve istatistikler anlık güncelleniyor**

![Kayıt açık](screenshots/02-kayit-acik.png)

**Kayıt durdurulduktan sonra istatistik paneli**

![Kayıt durduruldu](screenshots/03-kayit-durduruldu-istatistik.png)

**Zaman aralığı filtresi uygulanmış hâli (160 kaydın 48 tanesi)**

![Zaman filtresi](screenshots/04-zaman-araligi-filtresi.png)

**`.txt` dosyasına kaydetme penceresi**

![Kaydetme penceresi](screenshots/05-txt-kaydetme-penceresi.png)

**Kaydetme tamamlandı bilgisi**

![Kaydetme tamamlandı](screenshots/06-kaydetme-tamamlandi.png)

### Oluşan dosyadan bir kesit

```
YMH219 - Klavye Olay Kaydedici
Oluşturulma zamanı : 29.11.2026 18:21:11
Kayıt sayısı       : 160
--------------------------------------------------------------
Zaman         Olay        Tuş             Yardımcı Tuşlar
--------------------------------------------------------------
18:21:09.555  BASILDI     Ctrl            Ctrl
18:21:09.573  BASILDI     Shift           Ctrl + Shift
18:21:09.595  BASILDI     Z               Ctrl + Shift
18:21:09.618  BIRAKILDI   Z               Ctrl + Shift
--------------------------------------------------------------
Toplam olay: 160  |  Tuş vuruşu: 80  |  En sık 5: A (12), Up (10), ...
```

## Bilinen sınırlamalar / geliştirme notları

- Uygulama **arka plandaki tuşları göremez**; bu bilinçli bir tasarım kararıdır (bkz. Güvenlik sınırı).
- `KeyPress` olayı (karakter üretimi) modelde `OlayTuru.KarakterUretildi` olarak tanımlıdır
  fakat arayüzde kullanılmamaktadır; `KeyDown`/`KeyUp` çifti ödevin istediği bilgiyi zaten verir.
- Zaman aralığı filtresi yalnızca **saat-dakika-saniye** üzerinden çalışır; aynı gün içinde
  kullanılacak şekilde tasarlanmıştır (uygulama kapanınca kayıtlar silindiği için yeterlidir).
- Kayıtlar bellekte `List<TusKaydi>` içinde tutulur. Çok uzun oturumlarda (yüz binlerce olay)
  bellek kullanımı artar; gerekirse halka tampon (ring buffer) ile sınırlandırılabilir.
- Türkçe Q klavyede bazı tuşlar `Keys` numaralandırmasında İngilizce adıyla görünür
  (ör. `Oem1`). Sık kullanılanlar `TusAdiniCoz` metodunda Türkçeleştirilmiştir.

## Öğrenci

**Yunus Emeç** — **235541044** — YMH219 Nesne Tabanlı Programlama
