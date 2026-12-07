using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageClassifier;

public partial class Form1 : Form
{
    // Seçili görselin dosya yolu
    private string? seciliGorselYolu = null;

    // ML.NET model işlemlerini yürüten nesne
    private readonly ModelIslemleri modelIslemleri = new ModelIslemleri();

    // Aynı anda birden fazla tahmin başlatılmasını önleyen bayrak
    private bool tahminYapiliyor = false;

    // Model dosyasının yolu (uygulamanın çalıştığı klasördeki Model.zip)
    public string ModelYolu { get; set; } = Path.Combine(AppContext.BaseDirectory, "Model.zip");

    public Form1()
    {
        InitializeComponent();

        // Buton olaylarını bağla
        btnGorselSec.Click += btnGorselSec_Click;
        btnTahminEt.Click += btnTahminEt_Click;
        btnTemizle.Click += btnTemizle_Click;
        FormClosing += Form1_FormClosing;
        Load += Form1_Load;
    }

    // Form açıldığında eğitilmiş modeli otomatik yükle
    private void Form1_Load(object? sender, EventArgs e)
    {
        ModeliYukle();
    }

    // Model.zip dosyasını yükler; bulunamazsa veya hata oluşursa kullanıcıyı bilgilendirir
    public bool ModeliYukle()
    {
        if (!File.Exists(ModelYolu))
        {
            btnTahminEt.Enabled = false;
            tsslDurum.Text = "Model dosyası bulunamadı.";
            MessageBox.Show(
                "Eğitilmiş model dosyası (Model.zip) bulunamadı.\nLütfen önce modeli eğitin veya Model.zip dosyasını uygulama klasörüne yerleştirin.",
                "Model Bulunamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return false;
        }

        try
        {
            modelIslemleri.ModelYukle(ModelYolu);
            tsslDurum.Text = "Model yüklendi. Tahmin için görsel seçebilirsiniz.";
            btnTahminEt.Enabled = !string.IsNullOrWhiteSpace(seciliGorselYolu);
            return true;
        }
        catch (Exception ex)
        {
            btnTahminEt.Enabled = false;
            tsslDurum.Text = "Model yüklenemedi.";
            MessageBox.Show(
                "Model dosyası yüklenirken hata oluştu:\n" + ex.Message,
                "Model Yükleme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return false;
        }
    }

    // Görsel Seç butonuna tıklandığında çalışır
    private void btnGorselSec_Click(object? sender, EventArgs e)
    {
        if (tahminYapiliyor) return;

        using OpenFileDialog ofd = new OpenFileDialog();
        ofd.Title = "Bir Görsel Seçin";
        ofd.Filter = "Görsel Dosyaları (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            GorselYukle(ofd.FileName);
        }
    }

    // Verilen dosya yolundaki görseli dosyayı kilitlemeden PictureBox'a yükler
    public bool GorselYukle(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
        {
            MessageBox.Show("Seçilen görsel dosyası bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        string uzanti = Path.GetExtension(dosyaYolu).ToLowerInvariant();
        if (uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".png")
        {
            MessageBox.Show("Desteklenmeyen dosya türü. Lütfen JPG, JPEG veya PNG dosyası seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        try
        {
            // Dosyanın diskte kilitli kalmaması için bayt dizisinden bellek akışıyla oku
            byte[] gorselBaytlari = File.ReadAllBytes(dosyaYolu);
            using MemoryStream ms = new MemoryStream(gorselBaytlari);
            using Image geciciGorsel = Image.FromStream(ms);
            Bitmap kopyaGorsel = new Bitmap(geciciGorsel);

            // Eski görseli bellekten temizle
            if (pbGorsel.Image != null)
            {
                Image eski = pbGorsel.Image;
                pbGorsel.Image = null;
                eski.Dispose();
            }

            pbGorsel.Image = kopyaGorsel;
            seciliGorselYolu = dosyaYolu;
            lblDosyaAdi.Text = "Seçilen Dosya: " + Path.GetFileName(dosyaYolu);
            SonuclariSifirla();
            btnTahminEt.Enabled = modelIslemleri.ModelYukluMu;
            tsslDurum.Text = "Görsel yüklendi.";
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Görsel yüklenirken hata oluştu. Dosya bozuk veya geçersiz olabilir.\n" + ex.Message, "Görsel Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            tsslDurum.Text = "Geçersiz veya bozuk görsel.";
            return false;
        }
    }

    // Tahmin Et butonuna tıklandığında çalışır
    private async void btnTahminEt_Click(object? sender, EventArgs e)
    {
        await TahminYapAsync();
    }

    // Seçili görsel için ML.NET modelinden asenkron tahmin alır
    public async Task<bool> TahminYapAsync()
    {
        if (tahminYapiliyor)
        {
            return false;
        }

        if (!modelIslemleri.ModelYukluMu)
        {
            MessageBox.Show("Model yüklü olmadığı için tahmin yapılamıyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(seciliGorselYolu))
        {
            MessageBox.Show("Lütfen önce bir görsel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!File.Exists(seciliGorselYolu))
        {
            MessageBox.Show("Görsel dosyası artık mevcut değil.", "Dosya Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        tahminYapiliyor = true;
        btnTahminEt.Enabled = false;
        btnGorselSec.Enabled = false;
        btnTemizle.Enabled = false;
        tsslDurum.Text = "Tahmin yapılıyor...";

        try
        {
            string yol = seciliGorselYolu;
            var sonuc = await Task.Run(() => modelIslemleri.TahminEt(yol));

            // Yüzdelik skor (0-100 aralığına sınırla)
            float yuzde = Math.Clamp(sonuc.EnYuksekSkor * 100f, 0f, 100f);

            lblTahmin.Text = $"Tahmin: {sonuc.Tahmin}";
            lblGuvenSkoru.Text = $"Model Güven Skoru: %{yuzde:F1}";
            prgGuven.Value = (int)Math.Round(yuzde);

            lstSonuclar.Items.Clear();
            foreach (var item in sonuc.TumSkorlar)
            {
                float kategoriYuzde = Math.Clamp(item.Skor * 100f, 0f, 100f);
                lstSonuclar.Items.Add($"{item.Kategori} — Model Skoru: %{kategoriYuzde:F1}");
            }

            tsslDurum.Text = "Tahmin tamamlandı.";
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Tahmin sırasında bir hata oluştu:\n" + ex.Message, "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            tsslDurum.Text = "Tahmin başarısız oldu.";
            return false;
        }
        finally
        {
            tahminYapiliyor = false;
            btnGorselSec.Enabled = true;
            btnTemizle.Enabled = true;
            btnTahminEt.Enabled = modelIslemleri.ModelYukluMu && !string.IsNullOrWhiteSpace(seciliGorselYolu);
        }
    }

    // Temizle butonuna tıklandığında çalışır
    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        if (tahminYapiliyor) return;
        Temizle();
    }

    // Görseli ve tüm sonuç alanlarını sıfırlar
    public void Temizle()
    {
        if (pbGorsel.Image != null)
        {
            Image eski = pbGorsel.Image;
            pbGorsel.Image = null;
            eski.Dispose();
        }

        seciliGorselYolu = null;
        lblDosyaAdi.Text = "Seçilen Dosya: -";
        SonuclariSifirla();
        btnTahminEt.Enabled = false;
        tsslDurum.Text = "Temizlendi.";
    }

    // Tahmin etiketlerini ve skor listesini sıfırlar
    private void SonuclariSifirla()
    {
        lblTahmin.Text = "Tahmin: -";
        lblGuvenSkoru.Text = "Model Güven Skoru: -";
        prgGuven.Value = 0;
        lstSonuclar.Items.Clear();
    }

    // Form kapanırken yüklü görseli bellekten temizle
    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (pbGorsel.Image != null)
        {
            pbGorsel.Image.Dispose();
            pbGorsel.Image = null;
        }
    }
}
