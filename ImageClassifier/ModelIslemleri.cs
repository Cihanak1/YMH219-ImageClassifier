using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier;

// Model yükleme ve görsel tahmin işlemlerini yöneten sınıf
public class ModelIslemleri
{
    private readonly MLContext mlContext;
    private PredictionEngine<GorselVerisi, TahminSonucu>? tahminMotoru;
    private string[] kategoriAdlari = Array.Empty<string>();
    private readonly object kilit = new object();

    public bool ModelYukluMu => tahminMotoru != null;

    public ModelIslemleri()
    {
        mlContext = new MLContext();
    }

    // Eğitilmiş Model.zip dosyasını yükler ve şemadan kategori isimlerini okur
    public void ModelYukle(string modelYolu)
    {
        if (!File.Exists(modelYolu))
        {
            throw new FileNotFoundException("Model dosyası bulunamadı.", modelYolu);
        }

        ITransformer model = mlContext.Model.Load(modelYolu, out _);
        tahminMotoru = mlContext.Model.CreatePredictionEngine<GorselVerisi, TahminSonucu>(model);

        // Score dizisindeki indekslerin hangi kategoriye ait olduğunu ML.NET şemasından doğrula
        kategoriAdlari = KategoriAdlariniSemadanOku(tahminMotoru.OutputSchema);
    }

    // ML.NET çıktı şemasından sınıf isimlerini doğru sırayla okur
    private string[] KategoriAdlariniSemadanOku(DataViewSchema sema)
    {
        // Önce Score sütunundaki SlotNames bilgisini kontrol et
        var scoreSutunu = sema.GetColumnOrNull("Score");
        if (scoreSutunu.HasValue && scoreSutunu.Value.HasSlotNames())
        {
            VBuffer<ReadOnlyMemory<char>> slotAdlari = default;
            scoreSutunu.Value.GetSlotNames(ref slotAdlari);
            return slotAdlari.DenseValues().Select(v => v.ToString()).ToArray();
        }

        // Alternatif olarak LabelAsKey sütunundaki KeyValues bilgisini kontrol et
        var keySutunu = sema.GetColumnOrNull("LabelAsKey");
        if (keySutunu.HasValue && keySutunu.Value.HasKeyValues())
        {
            VBuffer<ReadOnlyMemory<char>> keyAdlari = default;
            keySutunu.Value.GetKeyValues(ref keyAdlari);
            return keyAdlari.DenseValues().Select(v => v.ToString()).ToArray();
        }

        return Array.Empty<string>();
    }

    // Verilen görsel dosyası için tahmin yapar ve kategori-skor eşleştirmesini döndürür
    public (string Tahmin, float EnYuksekSkor, List<(string Kategori, float Skor)> TumSkorlar) TahminEt(string dosyaYolu)
    {
        if (tahminMotoru == null)
        {
            throw new InvalidOperationException("Model henüz yüklenmedi.");
        }

        if (!File.Exists(dosyaYolu))
        {
            throw new FileNotFoundException("Görsel dosyası bulunamadı.", dosyaYolu);
        }

        byte[] gorselBaytlari = File.ReadAllBytes(dosyaYolu);
        var girdi = new GorselVerisi
        {
            Gorsel = gorselBaytlari,
            Etiket = string.Empty
        };

        TahminSonucu sonuc;
        lock (kilit)
        {
            sonuc = tahminMotoru.Predict(girdi);
        }

        var tumSkorlar = new List<(string Kategori, float Skor)>();
        float enYuksekSkor = 0f;

        if (sonuc.Skorlar != null && sonuc.Skorlar.Length > 0)
        {
            for (int i = 0; i < sonuc.Skorlar.Length; i++)
            {
                string ad = i < kategoriAdlari.Length ? kategoriAdlari[i] : $"Kategori {i + 1}";
                tumSkorlar.Add((ad, sonuc.Skorlar[i]));
            }

            // Skorları yüksekten düşüğe sırala
            tumSkorlar = tumSkorlar.OrderByDescending(x => x.Skor).ToList();
            enYuksekSkor = tumSkorlar[0].Skor;
        }

        return (sonuc.TahminEdilenEtiket, enYuksekSkor, tumSkorlar);
    }
}
