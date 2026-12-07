using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ImageClassifier;

public partial class Form1 : Form
{
    // Seçili görselin dosya yolu
    private string? seciliGorselYolu = null;

    public Form1()
    {
        InitializeComponent();

        // Buton olaylarını bağla
        btnGorselSec.Click += btnGorselSec_Click;
        btnTahminEt.Click += btnTahminEt_Click;
        btnTemizle.Click += btnTemizle_Click;
        FormClosing += Form1_FormClosing;
    }

    // Görsel Seç butonuna tıklandığında çalışır
    private void btnGorselSec_Click(object? sender, EventArgs e)
    {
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
            btnTahminEt.Enabled = true;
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

    // Tahmin Et butonuna tıklandığında çalışır (Aşama 2'de ML.NET modeli bağlanacak)
    private void btnTahminEt_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(seciliGorselYolu))
        {
            MessageBox.Show("Lütfen önce bir görsel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("ML.NET modeli henüz eğitilmedi. Tahmin işlemi sonraki aşamada eklenecektir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Temizle butonuna tıklandığında çalışır
    private void btnTemizle_Click(object? sender, EventArgs e)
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
