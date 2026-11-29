using System.Runtime.InteropServices;
using KeyEventLogger.Modeller;
using KeyEventLogger.Servisler;

namespace KeyEventLogger;

/// <summary>
/// Uygulamanın ana penceresi. Yalnızca arayüz işlerini ve olay bağlamayı yapar;
/// kayıt mantığı <see cref="KayitYoneticisi"/> sınıfındadır.
/// </summary>
public partial class AnaForm : Form
{
    private readonly KayitYoneticisi _kayitYoneticisi = new();
    private readonly DosyaKaydedici _dosyaKaydedici = new();

    /// <summary>Liste şu anda zaman aralığı filtresiyle mi gösteriliyor?</summary>
    private bool _filtreUygulandi;

    /// <summary>Filtre uygulandığında listede gösterilen kayıtlar.</summary>
    private IReadOnlyList<TusKaydi> _filtreSonucu = Array.Empty<TusKaydi>();

    public AnaForm()
    {
        InitializeComponent();
        OlaylariBagla();
        FiltreVarsayilanlariniAyarla();
        DurumGostergesiniGuncelle();
        IstatistikleriGuncelle();
    }

    /// <summary>Filtre alanlarına makul bir başlangıç aralığı yerleştirir.</summary>
    private void FiltreVarsayilanlariniAyarla()
    {
        DateTime simdi = DateTime.Now;
        dtpBaslangic.Value = simdi;
        dtpBitis.Value = simdi.AddHours(1);
    }

    /// <summary>Denetim olaylarını ilgili metotlara bağlar.</summary>
    private void OlaylariBagla()
    {
        KeyDown += AnaForm_KeyDown;
        KeyUp += AnaForm_KeyUp;

        btnBaslat.Click += BtnBaslat_Click;
        btnDurdur.Click += BtnDurdur_Click;
        btnTemizle.Click += BtnTemizle_Click;
        btnKaydet.Click += BtnKaydet_Click;
        btnFiltrele.Click += BtnFiltrele_Click;
        btnFiltreKaldir.Click += BtnFiltreKaldir_Click;
        mnuSeciliKopyala.Click += MnuSeciliKopyala_Click;
        mnuTumunuKopyala.Click += MnuTumunuKopyala_Click;

        _kayitYoneticisi.KayitEklendi += KayitYoneticisi_KayitEklendi;
        _kayitYoneticisi.DurumDegisti += KayitYoneticisi_DurumDegisti;

        // Düğmeler odağı almasın; böylece Space/Enter tuşları düğmeye basmak
        // yerine formun klavye olaylarına düşer.
        foreach (Control denetim in ustPanel.Controls)
        {
            if (denetim is Button dugme)
            {
                dugme.TabStop = false;
            }
        }
    }

    // ----------------------- Klavye olayları -----------------------

    /// <summary>Formun KeyDown olayı: tuşa basma kaydını oluşturur.</summary>
    private void AnaForm_KeyDown(object? sender, KeyEventArgs e)
    {
        _kayitYoneticisi.Ekle(OlayTuru.TusaBasildi, TusAdiniCoz(e), e.KeyCode, e.Modifiers);
    }

    /// <summary>Formun KeyUp olayı: tuş bırakma kaydını oluşturur.</summary>
    private void AnaForm_KeyUp(object? sender, KeyEventArgs e)
    {
        _kayitYoneticisi.Ekle(OlayTuru.TusBirakildi, TusAdiniCoz(e), e.KeyCode, e.Modifiers);
    }

    /// <summary>Tuş kodunu kullanıcının anlayacağı bir ada çevirir.</summary>
    private static string TusAdiniCoz(KeyEventArgs e) => e.KeyCode switch
    {
        Keys.Space => "Space (Boşluk)",
        Keys.Return => "Enter",
        Keys.Back => "Backspace",
        Keys.Escape => "Esc",
        Keys.ControlKey or Keys.LControlKey or Keys.RControlKey => "Ctrl",
        Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => "Shift",
        Keys.Menu or Keys.LMenu or Keys.RMenu => "Alt",
        Keys.Oemcomma => "Virgül",
        Keys.OemPeriod => "Nokta",
        _ => e.KeyCode.ToString()
    };

    /// <summary>Kayıt yöneticisi yeni bir kayıt eklediğinde listeyi günceller.</summary>
    private void KayitYoneticisi_KayitEklendi(object? sender, TusKaydi kayit)
    {
        // Filtre açıkken liste dondurulur; kayıt arka planda eklenmeye devam eder.
        if (!_filtreUygulandi)
        {
            ListeyeEkle(kayit);
        }

        IstatistikleriGuncelle();
    }

    /// <summary>Kayıt açık/kapalı durumu değiştiğinde arayüzü tazeler.</summary>
    private void KayitYoneticisi_DurumDegisti(object? sender, EventArgs e)
    {
        DurumGostergesiniGuncelle();
        IstatistikleriGuncelle();
    }

    /// <summary>Tek bir kaydı ListView'a satır olarak ekler.</summary>
    private void ListeyeEkle(TusKaydi kayit)
    {
        var satir = new ListViewItem(kayit.ZamanMetni);
        satir.SubItems.Add(kayit.TurMetni);
        satir.SubItems.Add(kayit.TusAdi);
        satir.SubItems.Add(kayit.YardimcilarMetni);
        satir.ForeColor = kayit.Tur == OlayTuru.TusaBasildi
            ? Color.FromArgb(20, 90, 40)
            : Color.FromArgb(130, 50, 50);

        lstOlaylar.Items.Add(satir);
        satir.EnsureVisible();
    }

    /// <summary>Listeyi verilen kayıt kümesiyle yeniden doldurur.</summary>
    private void ListeyiYenidenDoldur(IEnumerable<TusKaydi> kayitlar)
    {
        lstOlaylar.BeginUpdate();
        try
        {
            lstOlaylar.Items.Clear();
            foreach (TusKaydi kayit in kayitlar)
            {
                ListeyeEkle(kayit);
            }
        }
        finally
        {
            lstOlaylar.EndUpdate();
        }
    }

    // ----------------------- Düğme olayları -----------------------

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        FiltreyiKaldir();
        _kayitYoneticisi.Baslat();
        DurumYaz("Kayıt başladı. Bu pencere odaktayken bastığınız tuşlar listelenir.");
        lstOlaylar.Focus();
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _kayitYoneticisi.Durdur();
        DurumYaz("Kayıt durduruldu. Liste korunuyor.");
        lstOlaylar.Focus();
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        if (_kayitYoneticisi.ToplamKayitSayisi == 0)
        {
            DurumYaz("Liste zaten boş.");
            return;
        }

        DialogResult cevap = MessageBox.Show(
            "Tüm kayıtlar silinecek. Devam etmek istiyor musunuz?",
            "Listeyi Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (cevap != DialogResult.Yes)
        {
            return;
        }

        _kayitYoneticisi.Temizle();
        _filtreUygulandi = false;
        lstOlaylar.Items.Clear();
        DurumYaz("Liste temizlendi.");
        lstOlaylar.Focus();
    }

    private void BtnFiltrele_Click(object? sender, EventArgs e)
    {
        if (_kayitYoneticisi.ToplamKayitSayisi == 0)
        {
            MessageBox.Show(
                "Filtrelenecek kayıt yok. Önce kaydı başlatıp birkaç tuşa basın.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        DateTime bugun = DateTime.Today;
        DateTime baslangic = bugun.Add(dtpBaslangic.Value.TimeOfDay);
        DateTime bitis = bugun.Add(dtpBitis.Value.TimeOfDay).AddMilliseconds(999);

        IReadOnlyList<TusKaydi> sonuc = _kayitYoneticisi.AraliktakiKayitlar(baslangic, bitis);
        ListeyiYenidenDoldur(sonuc);
        _filtreUygulandi = true;
        _filtreSonucu = sonuc;

        DurumYaz(sonuc.Count == 0
            ? "Seçilen aralıkta kayıt bulunamadı."
            : $"Filtre uygulandı: {baslangic:HH:mm:ss} - {bitis:HH:mm:ss} arasında {sonuc.Count} kayıt.");
        lstOlaylar.Focus();
    }

    private void BtnFiltreKaldir_Click(object? sender, EventArgs e)
    {
        FiltreyiKaldir();
        DurumYaz("Filtre kaldırıldı, tüm kayıtlar gösteriliyor.");
        lstOlaylar.Focus();
    }

    /// <summary>Filtreyi kaldırıp tüm kayıtları listeye geri yükler.</summary>
    private void FiltreyiKaldir()
    {
        if (!_filtreUygulandi)
        {
            return;
        }

        _filtreUygulandi = false;
        _filtreSonucu = Array.Empty<TusKaydi>();
        ListeyiYenidenDoldur(_kayitYoneticisi.Kayitlar);
    }

    /// <summary>Listede o an gösterilen kayıtları döndürür.</summary>
    private IReadOnlyList<TusKaydi> GosterilenKayitlar()
    {
        return _filtreUygulandi ? _filtreSonucu : _kayitYoneticisi.Kayitlar;
    }

    /// <summary>Listedeki kayıtları kullanıcının seçtiği .txt dosyasına yazar.</summary>
    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        IReadOnlyList<TusKaydi> kaydedilecek = GosterilenKayitlar();
        if (kaydedilecek.Count == 0)
        {
            MessageBox.Show(
                "Kaydedilecek kayıt yok. Önce kaydı başlatıp birkaç tuşa basın.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Title = "Tuş kayıtlarını kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*",
            FileName = DosyaKaydedici.VarsayilanDosyaAdi(),
            AddExtension = true,
            DefaultExt = "txt",
            OverwritePrompt = true
        };

        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            DurumYaz("Kaydetme iptal edildi.");
            return;
        }

        try
        {
            int yazilan = _dosyaKaydedici.Kaydet(
                pencere.FileName,
                kaydedilecek,
                _kayitYoneticisi.IstatistikOzeti());

            // Not: Tam dosya yolu gösterilmez. Yol, Windows kullanıcı adını ve
            // klasör yapısını içerdiği için ekran görüntüsü paylaşıldığında
            // gereksiz kişisel bilgi sızdırır. Kullanıcı klasörü zaten kendisi seçti.
            string dosyaAdi = Path.GetFileName(pencere.FileName);
            DurumYaz($"{yazilan} kayıt dosyaya yazıldı: {dosyaAdi}");
            MessageBox.Show(
                $"{yazilan} kayıt başarıyla kaydedildi.\n\nDosya: {dosyaAdi}",
                "Kaydetme tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException hata)
        {
            HataGoster("Bu konuma yazma izniniz yok. Farklı bir klasör seçin.", hata);
        }
        catch (DirectoryNotFoundException hata)
        {
            HataGoster("Seçilen klasör bulunamadı.", hata);
        }
        catch (IOException hata)
        {
            HataGoster("Dosya yazılırken bir giriş/çıkış hatası oluştu.", hata);
        }
        catch (Exception hata)
        {
            // Beklenmeyen bir durumda da uygulama çökmesin.
            HataGoster("Beklenmeyen bir hata oluştu.", hata);
        }
    }

    /// <summary>Seçili satırları panoya kopyalar.</summary>
    private void MnuSeciliKopyala_Click(object? sender, EventArgs e)
    {
        if (lstOlaylar.SelectedItems.Count == 0)
        {
            DurumYaz("Kopyalanacak satır seçilmedi.");
            return;
        }

        var satirlar = lstOlaylar.SelectedItems
            .Cast<ListViewItem>()
            .Select(SatiriMetneCevir);

        PanoyaYaz(satirlar, lstOlaylar.SelectedItems.Count);
    }

    /// <summary>Listede görünen tüm satırları panoya kopyalar.</summary>
    private void MnuTumunuKopyala_Click(object? sender, EventArgs e)
    {
        if (lstOlaylar.Items.Count == 0)
        {
            DurumYaz("Liste boş, kopyalanacak satır yok.");
            return;
        }

        var satirlar = lstOlaylar.Items
            .Cast<ListViewItem>()
            .Select(SatiriMetneCevir);

        PanoyaYaz(satirlar, lstOlaylar.Items.Count);
    }

    /// <summary>Bir ListView satırını sekmeyle ayrılmış metne çevirir.</summary>
    private static string SatiriMetneCevir(ListViewItem satir)
    {
        return string.Join("\t", satir.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(a => a.Text));
    }

    /// <summary>Verilen satırları panoya yazar; pano meşgulse kullanıcıyı bilgilendirir.</summary>
    private void PanoyaYaz(IEnumerable<string> satirlar, int adet)
    {
        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, satirlar));
            DurumYaz($"{adet} satır panoya kopyalandı.");
        }
        catch (ExternalException hata)
        {
            // Pano başka bir uygulama tarafından kilitlenmiş olabilir.
            HataGoster("Pano şu anda başka bir uygulama tarafından kullanılıyor.", hata);
        }
    }

    /// <summary>Kullanıcıya anlaşılır bir hata mesajı gösterir ve durum şeridine yazar.</summary>
    private void HataGoster(string mesaj, Exception hata)
    {
        DurumYaz($"Hata: {mesaj}");
        MessageBox.Show(
            $"{mesaj}\n\nTeknik ayrıntı: {hata.Message}",
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    // ----------------------- Arayüz güncelleme -----------------------

    /// <summary>Kayıt açık/kapalı göstergesini ve düğmelerin durumunu günceller.</summary>
    private void DurumGostergesiniGuncelle()
    {
        if (_kayitYoneticisi.KayitAcik)
        {
            lblKayitDurumu.Text = "KAYIT AÇIK";
            lblKayitDurumu.BackColor = Color.FromArgb(46, 160, 67);
            lblKayitDurumu.ForeColor = Color.White;
        }
        else
        {
            lblKayitDurumu.Text = "KAYIT KAPALI";
            lblKayitDurumu.BackColor = Color.Gainsboro;
            lblKayitDurumu.ForeColor = Color.FromArgb(70, 70, 70);
        }

        btnBaslat.Enabled = !_kayitYoneticisi.KayitAcik;
        btnDurdur.Enabled = _kayitYoneticisi.KayitAcik;
        sayiEtiketi.Text = $"Kayıt: {_kayitYoneticisi.ToplamKayitSayisi}";
    }

    /// <summary>İstatistik panelini tazeler.</summary>
    private void IstatistikleriGuncelle()
    {
        lblToplamOlay.Text = $"Toplam olay: {_kayitYoneticisi.ToplamKayitSayisi}";
        lblTusVurusu.Text = $"Tuş vuruşu (basma): {_kayitYoneticisi.ToplamTusVurusu}";
        sayiEtiketi.Text = $"Kayıt: {_kayitYoneticisi.ToplamKayitSayisi}";

        lstEnSikTuslar.BeginUpdate();
        try
        {
            lstEnSikTuslar.Items.Clear();
            IReadOnlyList<(string TusAdi, int Sayi)> enSik = _kayitYoneticisi.EnSikTuslar();
            if (enSik.Count == 0)
            {
                lstEnSikTuslar.Items.Add("(henüz veri yok)");
                return;
            }

            int sira = 1;
            foreach ((string tusAdi, int sayi) in enSik)
            {
                lstEnSikTuslar.Items.Add($"{sira++}. {tusAdi,-18} {sayi,3} kez");
            }
        }
        finally
        {
            lstEnSikTuslar.EndUpdate();
        }
    }

    /// <summary>Durum şeridine mesaj yazar.</summary>
    private void DurumYaz(string mesaj)
    {
        durumEtiketi.Text = mesaj;
    }
}
