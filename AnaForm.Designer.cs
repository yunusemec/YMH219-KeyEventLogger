namespace KeyEventLogger;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel ustPanel = null!;
    private Button btnBaslat = null!;
    private Button btnDurdur = null!;
    private Button btnTemizle = null!;
    private Button btnKaydet = null!;
    private Label lblKayitDurumu = null!;
    private Label lblFiltreBaslik = null!;
    private DateTimePicker dtpBaslangic = null!;
    private Label lblFiltreAra = null!;
    private DateTimePicker dtpBitis = null!;
    private Button btnFiltrele = null!;
    private Button btnFiltreKaldir = null!;

    private Panel icerikPanel = null!;
    private ListView lstOlaylar = null!;
    private ColumnHeader colZaman = null!;
    private ColumnHeader colOlay = null!;
    private ColumnHeader colTus = null!;
    private ColumnHeader colYardimci = null!;

    private GroupBox grpIstatistik = null!;
    private Label lblToplamOlay = null!;
    private Label lblTusVurusu = null!;
    private Label lblEnSikBaslik = null!;
    private ListBox lstEnSikTuslar = null!;
    private Label lblGuvenlikNotu = null!;

    private StatusStrip durumSeridi = null!;
    private ToolStripStatusLabel durumEtiketi = null!;
    private ToolStripStatusLabel sayiEtiketi = null!;

    private ContextMenuStrip listeMenusu = null!;
    private ToolStripMenuItem mnuSeciliKopyala = null!;
    private ToolStripMenuItem mnuTumunuKopyala = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        ustPanel = new Panel();
        btnBaslat = new Button();
        btnDurdur = new Button();
        btnTemizle = new Button();
        btnKaydet = new Button();
        lblKayitDurumu = new Label();
        lblFiltreBaslik = new Label();
        dtpBaslangic = new DateTimePicker();
        lblFiltreAra = new Label();
        dtpBitis = new DateTimePicker();
        btnFiltrele = new Button();
        btnFiltreKaldir = new Button();
        icerikPanel = new Panel();
        lstOlaylar = new ListView();
        colZaman = new ColumnHeader();
        colOlay = new ColumnHeader();
        colTus = new ColumnHeader();
        colYardimci = new ColumnHeader();
        grpIstatistik = new GroupBox();
        lblToplamOlay = new Label();
        lblTusVurusu = new Label();
        lblEnSikBaslik = new Label();
        lstEnSikTuslar = new ListBox();
        lblGuvenlikNotu = new Label();
        durumSeridi = new StatusStrip();
        durumEtiketi = new ToolStripStatusLabel();
        sayiEtiketi = new ToolStripStatusLabel();
        listeMenusu = new ContextMenuStrip(components);
        mnuSeciliKopyala = new ToolStripMenuItem();
        mnuTumunuKopyala = new ToolStripMenuItem();

        SuspendLayout();

        // ---------- Üst panel: düğmeler ve filtre ----------
        ustPanel.Dock = DockStyle.Top;
        ustPanel.Height = 108;
        ustPanel.BackColor = Color.FromArgb(240, 242, 245);

        btnBaslat.Text = "Kaydı Başlat";
        btnBaslat.Location = new Point(12, 12);
        btnBaslat.Size = new Size(120, 34);
        btnBaslat.BackColor = Color.FromArgb(214, 240, 219);
        btnBaslat.FlatStyle = FlatStyle.System;

        btnDurdur.Text = "Kaydı Durdur";
        btnDurdur.Location = new Point(140, 12);
        btnDurdur.Size = new Size(120, 34);
        btnDurdur.BackColor = Color.FromArgb(250, 224, 224);
        btnDurdur.FlatStyle = FlatStyle.System;

        btnTemizle.Text = "Listeyi Temizle";
        btnTemizle.Location = new Point(268, 12);
        btnTemizle.Size = new Size(120, 34);
        btnTemizle.FlatStyle = FlatStyle.System;

        btnKaydet.Text = ".txt Dosyasına Kaydet";
        btnKaydet.Location = new Point(396, 12);
        btnKaydet.Size = new Size(170, 34);
        btnKaydet.FlatStyle = FlatStyle.System;

        lblKayitDurumu.Text = "KAYIT KAPALI";
        lblKayitDurumu.Location = new Point(584, 12);
        lblKayitDurumu.Size = new Size(200, 34);
        lblKayitDurumu.TextAlign = ContentAlignment.MiddleCenter;
        lblKayitDurumu.BackColor = Color.Gainsboro;
        lblKayitDurumu.ForeColor = Color.FromArgb(70, 70, 70);
        lblKayitDurumu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblKayitDurumu.BorderStyle = BorderStyle.FixedSingle;

        lblFiltreBaslik.Text = "Zaman aralığı filtresi:";
        lblFiltreBaslik.Location = new Point(12, 62);
        lblFiltreBaslik.Size = new Size(140, 26);
        lblFiltreBaslik.TextAlign = ContentAlignment.MiddleLeft;

        dtpBaslangic.Format = DateTimePickerFormat.Custom;
        dtpBaslangic.CustomFormat = "HH:mm:ss";
        dtpBaslangic.ShowUpDown = true;
        dtpBaslangic.Location = new Point(158, 62);
        dtpBaslangic.Size = new Size(100, 25);

        lblFiltreAra.Text = "ile";
        lblFiltreAra.Location = new Point(264, 62);
        lblFiltreAra.Size = new Size(26, 26);
        lblFiltreAra.TextAlign = ContentAlignment.MiddleCenter;

        dtpBitis.Format = DateTimePickerFormat.Custom;
        dtpBitis.CustomFormat = "HH:mm:ss";
        dtpBitis.ShowUpDown = true;
        dtpBitis.Location = new Point(294, 62);
        dtpBitis.Size = new Size(100, 25);

        btnFiltrele.Text = "Filtrele";
        btnFiltrele.Location = new Point(402, 60);
        btnFiltrele.Size = new Size(90, 29);
        btnFiltrele.FlatStyle = FlatStyle.System;

        btnFiltreKaldir.Text = "Filtreyi Kaldır";
        btnFiltreKaldir.Location = new Point(498, 60);
        btnFiltreKaldir.Size = new Size(110, 29);
        btnFiltreKaldir.FlatStyle = FlatStyle.System;

        ustPanel.Controls.Add(btnBaslat);
        ustPanel.Controls.Add(btnDurdur);
        ustPanel.Controls.Add(btnTemizle);
        ustPanel.Controls.Add(btnKaydet);
        ustPanel.Controls.Add(lblKayitDurumu);
        ustPanel.Controls.Add(lblFiltreBaslik);
        ustPanel.Controls.Add(dtpBaslangic);
        ustPanel.Controls.Add(lblFiltreAra);
        ustPanel.Controls.Add(dtpBitis);
        ustPanel.Controls.Add(btnFiltrele);
        ustPanel.Controls.Add(btnFiltreKaldir);

        // ---------- Olay listesi ----------
        colZaman.Text = "Zaman";
        colZaman.Width = 150;
        colOlay.Text = "Olay Türü";
        colOlay.Width = 120;
        colTus.Text = "Tuş";
        colTus.Width = 170;
        colYardimci.Text = "Yardımcı Tuşlar";
        colYardimci.Width = 200;

        lstOlaylar.Dock = DockStyle.Fill;
        lstOlaylar.View = View.Details;
        lstOlaylar.FullRowSelect = true;
        lstOlaylar.GridLines = true;
        lstOlaylar.HideSelection = false;
        lstOlaylar.Font = new Font("Consolas", 9.75F);
        lstOlaylar.Columns.AddRange(new[] { colZaman, colOlay, colTus, colYardimci });

        mnuSeciliKopyala.Text = "Seçili satırları panoya kopyala";
        mnuTumunuKopyala.Text = "Listedeki tüm satırları panoya kopyala";
        listeMenusu.Items.AddRange(new ToolStripItem[] { mnuSeciliKopyala, mnuTumunuKopyala });
        lstOlaylar.ContextMenuStrip = listeMenusu;

        // ---------- İstatistik paneli ----------
        grpIstatistik.Text = "İstatistikler";
        grpIstatistik.Dock = DockStyle.Right;
        grpIstatistik.Width = 300;

        lblToplamOlay.Text = "Toplam olay: 0";
        lblToplamOlay.Location = new Point(14, 32);
        lblToplamOlay.Size = new Size(270, 22);

        lblTusVurusu.Text = "Tuş vuruşu (basma): 0";
        lblTusVurusu.Location = new Point(14, 58);
        lblTusVurusu.Size = new Size(270, 22);

        lblEnSikBaslik.Text = "En sık basılan 5 tuş:";
        lblEnSikBaslik.Location = new Point(14, 92);
        lblEnSikBaslik.Size = new Size(270, 22);
        lblEnSikBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        lstEnSikTuslar.Location = new Point(14, 118);
        lstEnSikTuslar.Size = new Size(270, 124);
        lstEnSikTuslar.Font = new Font("Consolas", 9.75F);
        lstEnSikTuslar.IntegralHeight = false;

        lblGuvenlikNotu.Text = "Güvenlik sınırı: Bu uygulama yalnızca kendi penceresi "
            + "odaktayken klavye olaylarını kaydeder. Global hook, arka planda "
            + "çalışma, otomatik başlatma ve ağ gönderimi yoktur.";
        lblGuvenlikNotu.Location = new Point(14, 256);
        lblGuvenlikNotu.Size = new Size(270, 96);
        lblGuvenlikNotu.ForeColor = Color.FromArgb(140, 80, 0);

        grpIstatistik.Controls.Add(lblToplamOlay);
        grpIstatistik.Controls.Add(lblTusVurusu);
        grpIstatistik.Controls.Add(lblEnSikBaslik);
        grpIstatistik.Controls.Add(lstEnSikTuslar);
        grpIstatistik.Controls.Add(lblGuvenlikNotu);

        // ---------- İçerik paneli ----------
        icerikPanel.Dock = DockStyle.Fill;
        icerikPanel.Padding = new Padding(10, 8, 10, 8);
        icerikPanel.Controls.Add(lstOlaylar);
        icerikPanel.Controls.Add(grpIstatistik);

        // ---------- Durum şeridi ----------
        durumEtiketi.Text = "Hazır. Kaydı başlatmak için üstteki düğmeyi kullanın.";
        durumEtiketi.Spring = true;
        durumEtiketi.TextAlign = ContentAlignment.MiddleLeft;

        sayiEtiketi.Text = "Kayıt: 0";
        sayiEtiketi.BorderSides = ToolStripStatusLabelBorderSides.Left;

        durumSeridi.Items.AddRange(new ToolStripItem[] { durumEtiketi, sayiEtiketi });

        // ---------- Form ----------
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 600);
        MinimumSize = new Size(840, 500);
        KeyPreview = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Klavye Olay Kaydedici (Eğitsel)";
        Controls.Add(icerikPanel);
        Controls.Add(ustPanel);
        Controls.Add(durumSeridi);
        ResumeLayout(false);
    }
}
