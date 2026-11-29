using System.Text;
using KeyEventLogger.Modeller;

namespace KeyEventLogger.Servisler;

/// <summary>
/// Tuş kayıtlarını düz metin dosyasına yazan yardımcı sınıf.
/// Dosya işlemleri sırasında oluşan hatalar çağırana bildirilir.
/// </summary>
public class DosyaKaydedici
{
    /// <summary>Dosyanın başına yazılacak başlık satırları.</summary>
    private const string Ayirac = "--------------------------------------------------------------";

    /// <summary>
    /// Verilen kayıtları hedef dosyaya yazar.
    /// </summary>
    /// <param name="dosyaYolu">Yazılacak .txt dosyasının tam yolu.</param>
    /// <param name="kayitlar">Dosyaya yazılacak kayıtlar.</param>
    /// <param name="istatistikOzeti">Dosyanın sonuna eklenecek istatistik satırı.</param>
    /// <returns>Dosyaya yazılan kayıt sayısı.</returns>
    /// <exception cref="ArgumentException">Dosya yolu boşsa.</exception>
    /// <exception cref="IOException">Dosya yazılamazsa.</exception>
    public int Kaydet(string dosyaYolu, IEnumerable<TusKaydi> kayitlar, string istatistikOzeti)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));
        }

        ArgumentNullException.ThrowIfNull(kayitlar);

        var liste = kayitlar.ToList();

        // using bloğu StreamWriter'ı her durumda kapatır (kaynak yönetimi).
        using var yazici = new StreamWriter(dosyaYolu, append: false, Encoding.UTF8);

        yazici.WriteLine("YMH219 - Klavye Olay Kaydedici");
        yazici.WriteLine($"Oluşturulma zamanı : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        yazici.WriteLine($"Kayıt sayısı       : {liste.Count}");
        yazici.WriteLine(Ayirac);
        yazici.WriteLine("Zaman         Olay        Tuş             Yardımcı Tuşlar");
        yazici.WriteLine(Ayirac);

        foreach (TusKaydi kayit in liste)
        {
            yazici.WriteLine(kayit.ToString());
        }

        yazici.WriteLine(Ayirac);
        yazici.WriteLine(istatistikOzeti);

        return liste.Count;
    }

    /// <summary>Kaydetme penceresi için varsayılan dosya adını üretir.</summary>
    public static string VarsayilanDosyaAdi()
    {
        return $"tus-kayitlari-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
    }
}
