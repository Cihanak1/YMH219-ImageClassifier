using System.Diagnostics;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace ModelEgitimi;

// Eğitimde kullanılacak görsel verisi modeli
public class GorselVerisi
{
    public byte[] Gorsel { get; set; } = Array.Empty<byte>();
    public string Etiket { get; set; } = string.Empty;
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== ML.NET Görüntü Sınıflandırma Model Eğitimi ===");

        // Proje kök dizinini bul
        string projeKoku = ProjeKokunuBul();
        string veriSetiKlasoru = Path.Combine(projeKoku, "VeriSeti");
        string modelCiktiYolu = Path.Combine(projeKoku, "ImageClassifier", "Model.zip");
        string testListeYolu = Path.Combine(veriSetiKlasoru, "test_dosyalari.txt");

        if (!Directory.Exists(veriSetiKlasoru))
        {
            Console.WriteLine($"HATA: Veri seti klasörü bulunamadı: {veriSetiKlasoru}");
            Console.WriteLine("Lütfen VeriSeti/Kedi ve VeriSeti/Kopek klasörlerini hazırlayın.");
            return;
        }

        // 1. Görselleri yükle (Kedi ve Köpek)
        var kediDosyalari = GorselleriYukle(Path.Combine(veriSetiKlasoru, "Kedi"), "Kedi");
        var kopekDosyalari = GorselleriYukle(Path.Combine(veriSetiKlasoru, "Kopek"), "Köpek");

        Console.WriteLine($"Yüklenen geçerli Kedi görseli : {kediDosyalari.Count}");
        Console.WriteLine($"Yüklenen geçerli Köpek görseli: {kopekDosyalari.Count}");

        if (kediDosyalari.Count < 10 || kopekDosyalari.Count < 10)
        {
            Console.WriteLine("HATA: Eğitim için yeterli görüntü bulunamadı.");
            return;
        }

        // 2. Sabit tohumla (%70 eğitim, %15 doğrulama, %15 test) dengeli ayır
        int sabitTohum = 42;
        var (kediEgitim, kediDogrulama, kediTest) = DengeliAyir(kediDosyalari, sabitTohum);
        var (kopekEgitim, kopekDogrulama, kopekTest) = DengeliAyir(kopekDosyalari, sabitTohum + 1);

        var egitimListesi = new List<(string Yol, GorselVerisi Veri)>();
        egitimListesi.AddRange(kediEgitim);
        egitimListesi.AddRange(kopekEgitim);

        var dogrulamaListesi = new List<(string Yol, GorselVerisi Veri)>();
        dogrulamaListesi.AddRange(kediDogrulama);
        dogrulamaListesi.AddRange(kopekDogrulama);

        var testListesi = new List<(string Yol, GorselVerisi Veri)>();
        testListesi.AddRange(kediTest);
        testListesi.AddRange(kopekTest);

        // Eğitim listesini karıştır
        var rng = new Random(sabitTohum);
        egitimListesi = egitimListesi.OrderBy(_ => rng.Next()).ToList();

        // Test dosyalarının yollarını ayrı kaydet (sadece doğrulama ve ekran görüntüsü testi için)
        File.WriteAllLines(testListeYolu, testListesi.Select(x => $"{x.Veri.Etiket}|{x.Yol}"));

        Console.WriteLine($"Eğitim kümesi    : {egitimListesi.Count} (Kedi: {kediEgitim.Count}, Köpek: {kopekEgitim.Count})");
        Console.WriteLine($"Doğrulama kümesi : {dogrulamaListesi.Count} (Kedi: {kediDogrulama.Count}, Köpek: {kopekDogrulama.Count})");
        Console.WriteLine($"Test kümesi      : {testListesi.Count} (Kedi: {kediTest.Count}, Köpek: {kopekTest.Count})");

        // 3. MLContext ve veri yükleme
        var mlContext = new MLContext(seed: sabitTohum);

        IDataView egitimVerisi = mlContext.Data.LoadFromEnumerable(egitimListesi.Select(x => x.Veri));
        IDataView dogrulamaVerisi = mlContext.Data.LoadFromEnumerable(dogrulamaListesi.Select(x => x.Veri));
        IDataView testVerisi = mlContext.Data.LoadFromEnumerable(testListesi.Select(x => x.Veri));

        // Etiketleri anahtar değerlere dönüştür
        var etiketDonusturucu = mlContext.Transforms.Conversion.MapValueToKey(
            outputColumnName: "LabelAsKey",
            inputColumnName: nameof(GorselVerisi.Etiket)
        );

        var etiketModeli = etiketDonusturucu.Fit(egitimVerisi);
        IDataView hazirDogrulamaVerisi = etiketModeli.Transform(dogrulamaVerisi);

        // 4. ImageClassificationTrainer (MobileNetV2, CPU)
        string geciciCalismaAlani = Path.Combine(Path.GetTempPath(), "MLNET_ImageClassifier_Workspace");
        Directory.CreateDirectory(geciciCalismaAlani);

        var egitimAyarlari = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = nameof(GorselVerisi.Gorsel),
            LabelColumnName = "LabelAsKey",
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            Epoch = 30,
            BatchSize = 16,
            LearningRate = 0.01f,
            MetricsCallback = (metrics) =>
            {
                if (metrics.Train != null)
                {
                    Console.WriteLine($"  [Eğitim] Epoch: {metrics.Train.Epoch}, Doğruluk: {metrics.Train.Accuracy:P2}, Kayıp: {metrics.Train.CrossEntropy:F4}");
                }
            },
            ValidationSet = hazirDogrulamaVerisi,
            WorkspacePath = geciciCalismaAlani,
            ReuseTrainSetBottleneckCachedValues = false,
            ReuseValidationSetBottleneckCachedValues = false
        };

        var pipeline = etiketDonusturucu
            .Append(mlContext.MulticlassClassification.Trainers.ImageClassification(egitimAyarlari))
            .Append(mlContext.Transforms.Conversion.MapKeyToValue(
                outputColumnName: "PredictedLabelValue",
                inputColumnName: "PredictedLabel"
            ));

        Console.WriteLine("\nModel eğitimi başlıyor (CPU - MobileNetV2)...");
        var kronometre = Stopwatch.StartNew();

        ITransformer egitilmisModel = pipeline.Fit(egitimVerisi);

        kronometre.Stop();
        Console.WriteLine($"\nEğitim tamamlandı! Süre: {kronometre.Elapsed.TotalSeconds:F2} saniye");

        // 5. Ayrılmış Test Kümesi Üzerinde Değerlendirme
        Console.WriteLine("\nTest kümesi değerlendiriliyor...");
        IDataView testTahminleri = egitilmisModel.Transform(testVerisi);
        var metrikler = mlContext.MulticlassClassification.Evaluate(
            testTahminleri,
            labelColumnName: "LabelAsKey",
            predictedLabelColumnName: "PredictedLabel"
        );

        Console.WriteLine("==========================================");
        Console.WriteLine($"Micro Accuracy : {metrikler.MicroAccuracy:P2} ({metrikler.MicroAccuracy:F4})");
        Console.WriteLine($"Macro Accuracy : {metrikler.MacroAccuracy:P2} ({metrikler.MacroAccuracy:F4})");
        Console.WriteLine($"Log Loss       : {metrikler.LogLoss:F4}");
        Console.WriteLine("==========================================");

        // 6. Modeli kaydet
        mlContext.Model.Save(egitilmisModel, egitimVerisi.Schema, modelCiktiYolu);
        var dosyaBilgisi = new FileInfo(modelCiktiYolu);
        Console.WriteLine($"Model kaydedildi: {modelCiktiYolu}");
        Console.WriteLine($"Model boyutu    : {dosyaBilgisi.Length / (1024.0 * 1024.0):F2} MB ({dosyaBilgisi.Length} byte)");
    }

    // Klasördeki görselleri okur ve GorselVerisi listesi döner
    static List<(string Yol, GorselVerisi Veri)> GorselleriYukle(string klasor, string etiket)
    {
        var sonuc = new List<(string Yol, GorselVerisi Veri)>();
        if (!Directory.Exists(klasor)) return sonuc;

        foreach (string dosya in Directory.GetFiles(klasor, "*.*").OrderBy(f => f))
        {
            string uzanti = Path.GetExtension(dosya).ToLowerInvariant();
            if (uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".png") continue;

            try
            {
                byte[] baytlar = File.ReadAllBytes(dosya);
                if (baytlar.Length < 1024) continue;

                sonuc.Add((dosya, new GorselVerisi
                {
                    Gorsel = baytlar,
                    Etiket = etiket
                }));
            }
            catch
            {
                // Bozuk veya okunamayan dosyayı atla
            }
        }

        return sonuc;
    }

    // Bir kategori listesini sabit tohumla %70 eğitim, %15 doğrulama, %15 test olarak ayırır
    static (List<(string Yol, GorselVerisi Veri)> Egitim,
            List<(string Yol, GorselVerisi Veri)> Dogrulama,
            List<(string Yol, GorselVerisi Veri)> Test) DengeliAyir(List<(string Yol, GorselVerisi Veri)> liste, int tohum)
    {
        var rng = new Random(tohum);
        var karisik = liste.OrderBy(_ => rng.Next()).ToList();

        int egitimSayisi = (int)Math.Round(karisik.Count * 0.70);
        int dogrulamaSayisi = (int)Math.Round(karisik.Count * 0.15);

        var egitim = karisik.Take(egitimSayisi).ToList();
        var dogrulama = karisik.Skip(egitimSayisi).Take(dogrulamaSayisi).ToList();
        var test = karisik.Skip(egitimSayisi + dogrulamaSayisi).ToList();

        return (egitim, dogrulama, test);
    }

    // Çalışma dizininden yukarı çıkarak ImageClassifier.sln bulunan proje kökünü bulur
    static string ProjeKokunuBul()
    {
        DirectoryInfo? dizin = new DirectoryInfo(AppContext.BaseDirectory);
        while (dizin != null)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "ImageClassifier.sln")))
            {
                return dizin.FullName;
            }
            dizin = dizin.Parent;
        }
        return Directory.GetCurrentDirectory();
    }
}
