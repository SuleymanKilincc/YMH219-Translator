using System.Runtime.InteropServices;
using CeviriUygulamasi.Models;
using CeviriUygulamasi.Services;

namespace CeviriUygulamasi
{
    /// <summary>
    /// Ana pencere: dil seçimi, metin girişi, çeviri sonucu ve çeviri geçmişi.
    /// Çeviri işini CeviriServisi, geçmişin saklanmasını GecmisDeposu yapar; form yalnızca ekranı
    /// yönetir ve CeviriHatasi'nı kullanıcıya bildirir. İstek sürerken arayüz donmaz (async/await).
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly CeviriServisi _servis;
        private readonly GecmisDeposu _gecmis = new(Yollar.GecmisYolu);
        private CancellationTokenSource? _iptal;   // sürmekte olan isteği iptal etmek için
        private bool _mesgul;                      // istek sürerken arayüzü kilitlemek için

        public AnaForm() : this(new CeviriServisi())
        {
        }

        /// <summary>Servis dışarıdan verilebilir (test ve ekran görüntüsü için).</summary>
        public AnaForm(CeviriServisi servis)
        {
            _servis = servis;
            InitializeComponent();
        }

        private void AnaForm_Load(object? sender, EventArgs e)
        {
            // Her ComboBox kendi dizisini alır; iki liste birbirinin seçimini etkilemesin.
            cbKaynak.Items.AddRange(DilListesi.Tumu.ToArray<object>());
            cbHedef.Items.AddRange(DilListesi.Tumu.ToArray<object>());
            cbKaynak.SelectedItem = DilListesi.Turkce;
            cbHedef.SelectedItem = DilListesi.Ingilizce;

            SayaciGuncelle();
            GecmisiYukle();
            ListeSutunlariniSigdir();
            lvGecmis.Resize += (_, _) => ListeSutunlariniSigdir();
        }

        private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _iptal?.Cancel();   // açık istek varsa vazgeç
            _servis.Dispose();
        }

        // ---------------------------------------------------------------
        // Çeviri
        // ---------------------------------------------------------------

        private async void btnCevir_Click(object? sender, EventArgs e) => await CevirAsync();

        private async void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CevirAsync();
            }
        }

        /// <summary>
        /// İsteği arka planda bekler; bu sırada arayüz iş parçacığı serbesttir (pencere donmaz, İptal çalışır).
        /// Her hata türü yakalanır, uygulama kapanmaz.
        /// </summary>
        private async Task CevirAsync()
        {
            if (_mesgul)
                return;

            HatayiGizle();
            using var iptal = new CancellationTokenSource();
            _iptal = iptal;
            MesguleGec(true);
            DurumYaz("Çevriliyor...");

            try
            {
                var sonuc = await _servis.CevirAsync(
                    txtKaynak.Text, (Dil?)cbKaynak.SelectedItem!, (Dil?)cbHedef.SelectedItem!, iptal.Token);

                txtSonuc.Text = sonuc.CeviriMetni;
                lblSure.Text = $"{sonuc.Sure.TotalSeconds:0.0} sn";
                GecmiseEkle(sonuc);
                DurumYaz("Çeviri tamamlandı.");
            }
            catch (OperationCanceledException)
            {
                DurumYaz("Çeviri iptal edildi.");
            }
            catch (CeviriHatasi ex)
            {
                HataGoster(ex.Message);
            }
            catch (Exception ex)
            {
                // Beklenmeyen bir durum bile uygulamayı kapatmamalı.
                HataGoster("Beklenmeyen bir hata oluştu: " + ex.Message);
            }
            finally
            {
                _iptal = null;
                MesguleGec(false);
            }
        }

        private void btnIptal_Click(object? sender, EventArgs e) => _iptal?.Cancel();

        private void btnDegistir_Click(object? sender, EventArgs e)
        {
            // Dilleri yer değiştir; çeviri varsa çeviriyi yeni kaynak metin yap.
            (cbKaynak.SelectedItem, cbHedef.SelectedItem) = (cbHedef.SelectedItem, cbKaynak.SelectedItem);
            if (txtSonuc.Text.Length > 0)
            {
                txtKaynak.Text = txtSonuc.Text;
                txtSonuc.Clear();
                lblSure.Text = "";
            }
            HatayiGizle();
        }

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (txtSonuc.Text.Length == 0)
            {
                DurumYaz("Kopyalanacak bir çeviri yok.");
                return;
            }

            try
            {
                Clipboard.SetText(txtSonuc.Text);
                DurumYaz("Çeviri panoya kopyalandı.");
            }
            catch (ExternalException)
            {
                HataGoster("Pano şu anda başka bir uygulama tarafından kullanılıyor; tekrar deneyin.");
            }
        }

        private void txtKaynak_TextChanged(object? sender, EventArgs e) => SayaciGuncelle();

        private void SayaciGuncelle()
        {
            var n = txtKaynak.Text.Trim().Length;
            lblSayac.Text = $"{n} / {CeviriServisi.EnFazlaKarakter}";
            lblSayac.ForeColor = n > CeviriServisi.EnFazlaKarakter ? Color.Firebrick : SystemColors.ControlText;
        }

        // ---------------------------------------------------------------
        // Çeviri geçmişi
        // ---------------------------------------------------------------

        private void GecmisiYukle()
        {
            try
            {
                _gecmis.Yukle();
            }
            catch (CeviriHatasi ex)
            {
                DurumYaz(ex.Message, hata: true);
            }
            ListeyiYenile();
        }

        private void GecmiseEkle(CeviriSonucu sonuc)
        {
            _gecmis.Ekle(sonuc);
            try
            {
                _gecmis.Kaydet();
            }
            catch (CeviriHatasi ex)
            {
                DurumYaz(ex.Message, hata: true);
            }
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            lvGecmis.BeginUpdate();
            lvGecmis.Items.Clear();
            foreach (var k in _gecmis.Kayitlar)
            {
                var satir = new ListViewItem(k.Zaman.ToString("dd.MM HH:mm:ss"));
                satir.SubItems.Add($"{k.KaynakDil.Ad} → {k.HedefDil.Ad}");
                satir.SubItems.Add(TekSatir(k.KaynakMetin));
                satir.SubItems.Add(TekSatir(k.CeviriMetni));
                satir.Tag = k;
                lvGecmis.Items.Add(satir);
            }
            lvGecmis.EndUpdate();
        }

        private static string TekSatir(string metin) => metin.ReplaceLineEndings(" ");

        private void lvGecmis_DoubleClick(object? sender, EventArgs e)
        {
            if (_mesgul || lvGecmis.SelectedItems.Count == 0 || lvGecmis.SelectedItems[0].Tag is not CeviriSonucu k)
                return;

            cbKaynak.SelectedItem = DilListesi.Bul(k.KaynakDil.Kod);
            cbHedef.SelectedItem = DilListesi.Bul(k.HedefDil.Kod);
            txtKaynak.Text = k.KaynakMetin;
            txtSonuc.Text = k.CeviriMetni;
            lblSure.Text = $"{k.Sure.TotalSeconds:0.0} sn";
            HatayiGizle();
            DurumYaz("Geçmişten geri yüklendi.");
        }

        private void btnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Kayitlar.Count == 0)
            {
                DurumYaz("Kaydedilecek bir çeviri geçmişi yok.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Çeviri geçmişini kaydet",
                Filter = "CSV dosyası (*.csv)|*.csv",
                FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _gecmis.CsvOlarakKaydet(dialog.FileName);
                DurumYaz($"{_gecmis.Kayitlar.Count} kayıt dosyaya yazıldı: {Path.GetFileName(dialog.FileName)}");
            }
            catch (CeviriHatasi ex)
            {
                HataGoster(ex.Message);
            }
        }

        private void btnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Kayitlar.Count == 0)
                return;

            var cevap = MessageBox.Show(this, "Tüm çeviri geçmişi silinsin mi?", "Geçmişi temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            _gecmis.Temizle();
            try
            {
                _gecmis.Kaydet();
            }
            catch (CeviriHatasi ex)
            {
                DurumYaz(ex.Message, hata: true);
            }
            ListeyiYenile();
            DurumYaz("Geçmiş temizlendi.");
        }

        /// <summary>Metin ve çeviri sütunlarını kalan genişliğe eşit paylaştırır.</summary>
        private void ListeSutunlariniSigdir()
        {
            var kalan = lvGecmis.ClientSize.Width - chZaman.Width - chDiller.Width - 4;
            if (kalan < 200)
                return;
            chMetin.Width = kalan / 2;
            chCeviri.Width = kalan - kalan / 2;
        }

        // ---------------------------------------------------------------
        // Kullanıcı geri bildirimi
        // ---------------------------------------------------------------

        /// <summary>İstek sürerken girdileri kilitler, ilerleme göstergesini ve İptal'i açar.</summary>
        private void MesguleGec(bool mesgul)
        {
            _mesgul = mesgul;
            btnCevir.Enabled = !mesgul;
            btnIptal.Enabled = mesgul;
            btnDegistir.Enabled = !mesgul;
            cbKaynak.Enabled = !mesgul;
            cbHedef.Enabled = !mesgul;
            txtKaynak.ReadOnly = mesgul;
            ilerleme.Visible = mesgul;
        }

        private void DurumYaz(string mesaj, bool hata = false)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
        }

        /// <summary>Hata mesajını pencerenin içinde kırmızı bir şeritte gösterir (pencere kilitlenmez).</summary>
        private void HataGoster(string mesaj)
        {
            lblHata.Text = "⚠  " + mesaj;
            lblHata.Visible = true;
            DurumYaz("Çeviri yapılamadı.", hata: true);
        }

        private void HatayiGizle() => lblHata.Visible = false;
    }
}
