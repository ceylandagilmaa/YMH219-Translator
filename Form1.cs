using System.Text;
using YMH219Translator.Services;

namespace YMH219Translator;

public partial class Form1 : Form
{
    private readonly CeviriServisi _ceviriServisi = new();
    private readonly string _gecmisDosyaYolu = Path.Combine(AppContext.BaseDirectory, "ceviri_gecmisi.txt");

    private ComboBox _cmbKaynakDil = null!;
    private ComboBox _cmbHedefDil = null!;
    private Button _btnDegistir = null!;
    private Button _btnCevir = null!;
    private Button _btnTemizle = null!;
    private Button _btnGecmisKaydet = null!;
    private TextBox _txtKaynakMetin = null!;
    private TextBox _txtHedefMetin = null!;
    private ListBox _lstGecmis = null!;
    private Label _lblDurum = null!;

    private sealed record DilSecenegi(string Ad, string Kod)
    {
        public override string ToString() => $"{Ad} ({Kod})";
    }

    public Form1()
    {
        InitializeComponent();
        ArayuzuKur();
        DilleriYukle();
        GecmisiDosyadanYukle();
    }

    private void ArayuzuKur()
    {
        Text = "YMH 219 - Çok Dilli Sözlük ve Çeviri Uygulaması";
        Size = new Size(880, 620);
        MinimumSize = new Size(760, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);

        Label lblKaynak = new() { Text = "Kaynak Dil:", Location = new Point(20, 18), AutoSize = true };
        _cmbKaynakDil = new ComboBox { Location = new Point(20, 44), Size = new Size(220, 30), DropDownStyle = ComboBoxStyle.DropDownList };

        _btnDegistir = new Button { Text = "⇄ Dilleri Değiştir", Location = new Point(252, 43), Size = new Size(145, 32) };
        _btnDegistir.Click += BtnDegistir_Click;

        Label lblHedef = new() { Text = "Hedef Dil:", Location = new Point(410, 18), AutoSize = true };
        _cmbHedefDil = new ComboBox { Location = new Point(410, 44), Size = new Size(220, 30), DropDownStyle = ComboBoxStyle.DropDownList };

        _btnCevir = new Button { Text = "Çevir", Location = new Point(645, 42), Size = new Size(100, 34), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        _btnCevir.FlatAppearance.BorderSize = 0;
        _btnCevir.Click += BtnCevir_Click;

        _btnTemizle = new Button { Text = "Temizle", Location = new Point(753, 42), Size = new Size(90, 34) };
        _btnTemizle.Click += BtnTemizle_Click;

        Label lblGirdi = new() { Text = "Çevrilecek Metin:", Location = new Point(20, 90), AutoSize = true };
        _txtKaynakMetin = new TextBox { Location = new Point(20, 116), Size = new Size(400, 170), Multiline = true, ScrollBars = ScrollBars.Vertical, PlaceholderText = "Buraya çevirmek istediğiniz metni yazın..." };

        Label lblCikti = new() { Text = "Çeviri Sonucu:", Location = new Point(443, 90), AutoSize = true };
        _txtHedefMetin = new TextBox { Location = new Point(443, 116), Size = new Size(400, 170), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.FromArgb(248, 250, 252) };

        Label lblGecmis = new() { Text = "Çeviri Geçmişi:", Location = new Point(20, 302), AutoSize = true };
        _btnGecmisKaydet = new Button { Text = "Geçmişi Dosyaya Kaydet", Location = new Point(645, 296), Size = new Size(198, 30) };
        _btnGecmisKaydet.Click += BtnGecmisKaydet_Click;

        _lstGecmis = new ListBox { Location = new Point(20, 332), Size = new Size(823, 175), HorizontalScrollbar = true };
        _lstGecmis.DoubleClick += LstGecmis_DoubleClick;

        _lblDurum = new Label { Text = "Hazır.", Location = new Point(20, 520), Size = new Size(823, 35), ForeColor = Color.FromArgb(71, 85, 105) };

        Controls.AddRange(new Control[] { lblKaynak, _cmbKaynakDil, _btnDegistir, lblHedef, _cmbHedefDil, _btnCevir, _btnTemizle, lblGirdi, _txtKaynakMetin, lblCikti, _txtHedefMetin, lblGecmis, _btnGecmisKaydet, _lstGecmis, _lblDurum });
    }

    private void DilleriYukle()
    {
        DilSecenegi[] diller = [ new("Türkçe", "tr"), new("İngilizce", "en"), new("Almanca", "de"), new("Fransızca", "fr"), new("İspanyolca", "es"), new("İtalyanca", "it"), new("Rusça", "ru"), new("Arapça", "ar"), new("Japonca", "ja"), new("Korece", "ko") ];
        _cmbKaynakDil.Items.AddRange(diller);
        _cmbHedefDil.Items.AddRange(diller);
        _cmbKaynakDil.SelectedIndex = 1;
        _cmbHedefDil.SelectedIndex = 0;
    }

    private async void BtnCevir_Click(object? sender, EventArgs e)
    {
        string kaynakMetin = _txtKaynakMetin.Text.Trim();
        if (string.IsNullOrWhiteSpace(kaynakMetin))
        {
            _lblDurum.ForeColor = Color.Crimson;
            _lblDurum.Text = "Uyarı: Lütfen çevrilecek bir metin girin.";
            MessageBox.Show("Lütfen çevrilecek bir metin girin.", "Eksik Girdi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_cmbKaynakDil.SelectedItem is not DilSecenegi kaynakDil || _cmbHedefDil.SelectedItem is not DilSecenegi hedefDil) return;

        SetIslemDurumu(true, "Çeviri yapılıyor, lütfen bekleyin...", Color.FromArgb(37, 99, 235));
        try
        {
            string ceviri = await _ceviriServisi.CevirAsync(kaynakMetin, kaynakDil.Kod, hedefDil.Kod);
            _txtHedefMetin.Text = ceviri;
            _lstGecmis.Items.Insert(0, $"[{DateTime.Now:HH:mm}] ({kaynakDil.Kod} -> {hedefDil.Kod}) {kaynakMetin}  ==>  {ceviri}");
            _lblDurum.ForeColor = Color.SeaGreen;
            _lblDurum.Text = "Çeviri başarıyla tamamlandı.";
        }
        catch (Exception ex)
        {
            _lblDurum.ForeColor = Color.Crimson;
            _lblDurum.Text = $"Hata: {ex.Message}";
            MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetIslemDurumu(false, _lblDurum.Text, _lblDurum.ForeColor);
        }
    }

    private void BtnDegistir_Click(object? sender, EventArgs e)
    {
        (_cmbKaynakDil.SelectedIndex, _cmbHedefDil.SelectedIndex) = (_cmbHedefDil.SelectedIndex, _cmbKaynakDil.SelectedIndex);
        (_txtKaynakMetin.Text, _txtHedefMetin.Text) = (_txtHedefMetin.Text, _txtKaynakMetin.Text);
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        _txtKaynakMetin.Clear();
        _txtHedefMetin.Clear();
        _lblDurum.ForeColor = Color.FromArgb(71, 85, 105);
        _lblDurum.Text = "Alanlar temizlendi.";
    }

    private void LstGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (_lstGecmis.SelectedItem is string seciliSatir)
        {
            _lblDurum.ForeColor = Color.FromArgb(71, 85, 105);
            _lblDurum.Text = seciliSatir;
        }
    }

    private void BtnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_lstGecmis.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            List<string> satirlar = _lstGecmis.Items.Cast<object>().Select(x => x.ToString() ?? "").Reverse().ToList();
            File.WriteAllLines(_gecmisDosyaYolu, satirlar, Encoding.UTF8);
            _lblDurum.ForeColor = Color.SeaGreen;
            _lblDurum.Text = $"Geçmiş kaydedildi: {_gecmisDosyaYolu}";
            MessageBox.Show($"Çeviri geçmişi dosyaya kaydedildi:\n{_gecmisDosyaYolu}", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            _lblDurum.ForeColor = Color.Crimson;
            _lblDurum.Text = $"Geçmiş kaydedilemedi: {ex.Message}";
            MessageBox.Show($"Geçmiş kaydedilirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GecmisiDosyadanYukle()
    {
        try
        {
            if (!File.Exists(_gecmisDosyaYolu)) return;
            foreach (string satir in File.ReadAllLines(_gecmisDosyaYolu, Encoding.UTF8).Reverse())
                if (!string.IsNullOrWhiteSpace(satir)) _lstGecmis.Items.Add(satir);
        }
        catch { }
    }

    private void SetIslemDurumu(bool aktifIslemVar, string durumMesaji, Color renk)
    {
        _btnCevir.Enabled = !aktifIslemVar;
        _btnDegistir.Enabled = !aktifIslemVar;
        _btnTemizle.Enabled = !aktifIslemVar;
        _btnGecmisKaydet.Enabled = !aktifIslemVar;
        Cursor = aktifIslemVar ? Cursors.WaitCursor : Cursors.Default;
        _lblDurum.ForeColor = renk;
        _lblDurum.Text = durumMesaji;
    }
}