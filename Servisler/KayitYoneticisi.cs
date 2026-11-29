using KeyEventLogger.Modeller;

namespace KeyEventLogger.Servisler;

/// <summary>
/// Klavye olaylarinin tutuldugu, baslatilip durdurulabilen kayit yoneticisi.
/// Arayuzden tamamen bagimsizdir; form bu sinifi kullanarak is yapar.
/// </summary>
public class KayitYoneticisi
{
    private readonly List<TusKaydi> _kayitlar = new();

    /// <summary>Kayit su anda acik mi?</summary>
    public bool KayitAcik { get; private set; }

    /// <summary>Tutulan kayitlarin salt okunur listesi.</summary>
    public IReadOnlyList<TusKaydi> Kayitlar => _kayitlar;

    /// <summary>Toplam kayit sayisi.</summary>
    public int ToplamKayitSayisi => _kayitlar.Count;

    /// <summary>Sadece tusa basma olaylarinin sayisi (gercek tus vurusu sayisi).</summary>
    public int ToplamTusVurusu => _kayitlar.Count(k => k.Tur == OlayTuru.TusaBasildi);

    /// <summary>Ilk kaydin zamani; kayit yoksa null.</summary>
    public DateTime? IlkKayitZamani => _kayitlar.Count == 0 ? null : _kayitlar[0].Zaman;

    /// <summary>Son kaydin zamani; kayit yoksa null.</summary>
    public DateTime? SonKayitZamani => _kayitlar.Count == 0 ? null : _kayitlar[^1].Zaman;

    /// <summary>Yeni bir kayit eklendiginde tetiklenir.</summary>
    public event EventHandler<TusKaydi>? KayitEklendi;

    /// <summary>Kayit durumu degistiginde tetiklenir.</summary>
    public event EventHandler? DurumDegisti;

    /// <summary>Kaydi baslatir. Zaten acikken cagrilmasi zararsizdir.</summary>
    public void Baslat()
    {
        if (KayitAcik)
        {
            return;
        }

        KayitAcik = true;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Kaydi durdurur. Zaten kapaliyken cagrilmasi zararsizdir.</summary>
    public void Durdur()
    {
        if (!KayitAcik)
        {
            return;
        }

        KayitAcik = false;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Tum kayitlari siler.</summary>
    public void Temizle()
    {
        _kayitlar.Clear();
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Kayit acikken yeni bir olay ekler.
    /// </summary>
    /// <returns>Eklenen kayit; kayit kapaliysa null.</returns>
    public TusKaydi? Ekle(OlayTuru tur, string tusAdi, Keys tusKodu, Keys yardimcilar)
    {
        if (!KayitAcik)
        {
            return null;
        }

        var kayit = new TusKaydi(tur, tusAdi, tusKodu, yardimcilar);
        _kayitlar.Add(kayit);
        KayitEklendi?.Invoke(this, kayit);
        return kayit;
    }

    /// <summary>
    /// En sik basilan tuslari azalan sirada dondurur.
    /// </summary>
    /// <param name="adet">Kac tus dondurulecek.</param>
    public IReadOnlyList<(string TusAdi, int Sayi)> EnSikTuslar(int adet = 5)
    {
        if (adet <= 0)
        {
            return Array.Empty<(string, int)>();
        }

        return _kayitlar
            .Where(k => k.Tur == OlayTuru.TusaBasildi)
            .GroupBy(k => k.TusAdi, StringComparer.OrdinalIgnoreCase)
            .Select(g => (TusAdi: g.Key, Sayi: g.Count()))
            .OrderByDescending(x => x.Sayi)
            .ThenBy(x => x.TusAdi, StringComparer.OrdinalIgnoreCase)
            .Take(adet)
            .ToList();
    }

    /// <summary>
    /// Verilen zaman araligina dusen kayitlari dondurur.
    /// Sinirlar dahildir; ters verilirse otomatik duzeltilir.
    /// </summary>
    public IReadOnlyList<TusKaydi> AraliktakiKayitlar(DateTime baslangic, DateTime bitis)
    {
        if (baslangic > bitis)
        {
            (baslangic, bitis) = (bitis, baslangic);
        }

        return _kayitlar.Where(k => k.Zaman >= baslangic && k.Zaman <= bitis).ToList();
    }

    /// <summary>Istatistikleri tek bir ozet metni olarak dondurur.</summary>
    public string IstatistikOzeti()
    {
        if (_kayitlar.Count == 0)
        {
            return "Henuz kayit yok.";
        }

        var enSik = EnSikTuslar();
        var enSikMetni = enSik.Count == 0
            ? "-"
            : string.Join(", ", enSik.Select(x => $"{x.TusAdi} ({x.Sayi})"));

        return $"Toplam olay: {ToplamKayitSayisi}  |  Tus vurusu: {ToplamTusVurusu}  |  En sik 5: {enSikMetni}";
    }
}
