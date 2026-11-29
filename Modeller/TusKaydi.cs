using System.Text;

namespace KeyEventLogger.Modeller;

/// <summary>
/// Tek bir klavye olayini temsil eden kayit sinifi.
/// Olusturulduktan sonra degerleri degismez (salt okunur property'ler).
/// </summary>
public class TusKaydi
{
    /// <summary>Olayin gerceklestigi an.</summary>
    public DateTime Zaman { get; }

    /// <summary>Olayin turu (basma / birakma / karakter).</summary>
    public OlayTuru Tur { get; }

    /// <summary>Tusun okunabilir adi (ornek: A, Space, F5).</summary>
    public string TusAdi { get; }

    /// <summary>Basili olan yardimci tuslar (Ctrl, Shift, Alt).</summary>
    public Keys Yardimcilar { get; }

    /// <summary>Olayin ait oldugu tus kodu. KeyPress olaylarinda <see cref="Keys.None"/> olur.</summary>
    public Keys TusKodu { get; }

    /// <summary>Yeni bir tus kaydi olusturur.</summary>
    /// <param name="tur">Olay turu.</param>
    /// <param name="tusAdi">Tusun okunabilir adi.</param>
    /// <param name="tusKodu">Tus kodu.</param>
    /// <param name="yardimcilar">Basili yardimci tuslar.</param>
    /// <param name="zaman">Olay zamani. Verilmezse su anki zaman kullanilir.</param>
    public TusKaydi(OlayTuru tur, string tusAdi, Keys tusKodu, Keys yardimcilar, DateTime? zaman = null)
    {
        if (string.IsNullOrWhiteSpace(tusAdi))
        {
            throw new ArgumentException("Tus adi bos olamaz.", nameof(tusAdi));
        }

        Tur = tur;
        TusAdi = tusAdi;
        TusKodu = tusKodu;
        Yardimcilar = yardimcilar;
        Zaman = zaman ?? DateTime.Now;
    }

    /// <summary>Olay turunun Turkce karsiligi.</summary>
    public string TurMetni => Tur switch
    {
        OlayTuru.TusaBasildi => "BASILDI",
        OlayTuru.TusBirakildi => "BIRAKILDI",
        OlayTuru.KarakterUretildi => "KARAKTER",
        _ => "BILINMIYOR"
    };

    /// <summary>Basili yardimci tuslari "Ctrl + Shift" biciminde dondurur.</summary>
    public string YardimcilarMetni
    {
        get
        {
            var parcalar = new List<string>(3);
            if (Yardimcilar.HasFlag(Keys.Control))
            {
                parcalar.Add("Ctrl");
            }

            if (Yardimcilar.HasFlag(Keys.Shift))
            {
                parcalar.Add("Shift");
            }

            if (Yardimcilar.HasFlag(Keys.Alt))
            {
                parcalar.Add("Alt");
            }

            return parcalar.Count == 0 ? "-" : string.Join(" + ", parcalar);
        }
    }

    /// <summary>Zamani milisaniye duyarliginda metne cevirir.</summary>
    public string ZamanMetni => Zaman.ToString("HH:mm:ss.fff");

    /// <summary>Kaydi liste ve dosya icin tek satirlik metne cevirir.</summary>
    public override string ToString()
    {
        var yazi = new StringBuilder();
        yazi.Append(ZamanMetni.PadRight(14));
        yazi.Append(TurMetni.PadRight(12));
        yazi.Append(TusAdi.PadRight(16));
        yazi.Append(YardimcilarMetni);
        return yazi.ToString();
    }
}
