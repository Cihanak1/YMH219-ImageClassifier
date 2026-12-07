# ML.NET ile Görüntü Sınıflandırma

## Projenin Amacı
Bu proje, YMH219 Nesne Tabanlı Programlama dersi kapsamında C#, Windows Forms ve ML.NET kullanarak kedi ve köpek fotoğraflarını sınıflandıran bir masaüstü uygulaması geliştirmek amacıyla hazırlanmıştır. Uygulamada makine öğrenmesi modelinin hazırlanması, kaydedilmesi ve bir Windows Forms arayüzüne entegre edilmesi temel ve anlaşılır bir yapıyla uygulanmıştır.

## Kullanılan Teknolojiler ve NuGet Paketleri
- C#
- .NET 8 (`net8.0-windows`, `x64`)
- Windows Forms
- `Microsoft.ML` (3.0.1)
- `Microsoft.ML.Vision` (3.0.1)
- `Microsoft.ML.ImageAnalytics` (3.0.1)
- `SciSharp.TensorFlow.Redist` (2.3.1)

## Veri Seti
Model eğitiminde Microsoft'un herkese açık **Cats and Dogs** veri seti kullanılmıştır.
- Resmi kaynak: https://www.microsoft.com/en-us/download/details.aspx?id=54765
- Alternatif kaynak: https://huggingface.co/datasets/microsoft/cats_vs_dogs

Veri hazırlama aşamasında bozuk veya okunamayan dosyalar elenmiş, her iki kategoriden 300'er adet olmak üzere toplam **600 geçerli görüntü** (300 Kedi, 300 Köpek) kullanılmıştır. Ham veri seti dosya boyutu nedeniyle GitHub deposuna eklenmemiştir.

## Model Eğitimi
Model, çözüm içerisinde yer alan `ModelEgitimi` konsol uygulaması ile transfer öğrenme (Transfer Learning) yöntemi kullanılarak eğitilmiştir.

- **Eğitim Ortamı:** CPU (`13th Gen Intel(R) Core(TM) i7-13620H`), GPU kullanılmamıştır.
- **Mimari:** `ImageClassificationTrainer` (`MobileNetV2`)
- **Kategori Sayısı:** 2 (Kedi, Köpek)
- **Veri Bölünmesi (Sabit tohum = 42, dengeli):**
  - Eğitim kümesi (%70): 420 görüntü (210 Kedi, 210 Köpek)
  - Doğrulama kümesi (%15): 90 görüntü (45 Kedi, 45 Köpek)
  - Test kümesi (%15): 90 görüntü (45 Kedi, 45 Köpek)
- **Gerçek Eğitim Süresi:** 10,74 saniye
- **Test Kümesi Sonuçları (90 ayrılmış görüntü):**
  - Micro Accuracy: %93,33 (0,9333)
  - Macro Accuracy: %93,33 (0,9333)
  - Log Loss: 0,1257
- **Model Dosyası:** `ImageClassifier/Model.zip` (21,75 MB)

**Eğitim ve Tahmin Arasındaki Fark:**
Eğitim aşaması (`ModelEgitimi` projesi), etiketli kedi ve köpek fotoğraflarından desenleri öğrenerek tek seferde `Model.zip` dosyasını oluşturur. Tahmin aşaması (`ImageClassifier` Windows Forms uygulaması) ise yeniden eğitim yapmadan bu kayıtlı `Model.zip` dosyasını yükler ve kullanıcının seçtiği yeni bir fotoğraf için hızlıca kategori tahmini üretir.

## Uygulamanın Özellikleri
- JPG, JPEG ve PNG formatındaki görselleri `OpenFileDialog` ile seçme ve `PictureBox` (`Zoom`) üzerinde görüntüleme.
- Uygulama açılışında `Model.zip` dosyasını otomatik yükleme.
- Seçilen görsel için ML.NET modeli ile asenkron tahmin alma (arayüz donmaz).
- Tahmin edilen kategori, model güven skoru (`ProgressBar` ile) ve her iki kategorinin skorlarını ayrı ayrı listeleme.
- Görsel ve tahmin sonuçlarını temizleme (`PictureBox` belleği güvenli şekilde `Dispose` edilir).
- Eksik model dosyası, bozuk görsel veya desteklenmeyen dosya türleri için `try-catch` tabanlı hata yönetimi.

## Kurulum ve Çalıştırma
Eğitilmiş `Model.zip` dosyası depoda yer aldığı için yeniden model eğitimi yapmadan uygulamayı doğrudan çalıştırabilirsiniz. Bilgisayarınızda .NET 8 SDK (Windows x64) yüklü olmalıdır.

### Visual Studio ile Çalıştırma
1. `ImageClassifier.sln` dosyasını Visual Studio ile açın.
2. Başlangıç projesi olarak `ImageClassifier` projesini seçin.
3. `F5` tuşuna basarak uygulamayı başlatın.

### Terminal ile Çalıştırma
Proje kök dizininde aşağıdaki komutu çalıştırabilirsiniz:

```bash
dotnet run --project ImageClassifier/ImageClassifier.csproj
```

### Modeli Yeniden Eğitmek İsterseniz
1. Microsoft Cats and Dogs veri setindeki görselleri proje kökünde `VeriSeti/Kedi` ve `VeriSeti/Kopek` klasörlerine yerleştirin.
2. Terminalde aşağıdaki komutu çalıştırarak yeni `ImageClassifier/Model.zip` dosyasını oluşturun:

```bash
dotnet run --project ModelEgitimi/ModelEgitimi.csproj -c Release
```

## Ekran Görüntüleri

![Kedi Tahmini](screenshots/ekran1.png)

![Köpek Tahmini](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
- Model yalnızca kedi ve köpek kategorileriyle eğitilmiştir.
- Başka nesneler gösterildiğinde de bu iki kategoriden birini tahmin edebilir.
- Modelin güven skoru her zaman doğru tahmin anlamına gelmez.
- Veri seti ve eğitim süresi sınırlıdır.
- Uygulama Windows üzerinde çalışmaktadır.

## Öğrenci Bilgileri
- **Ad Soyad:** Cihan Akalın
- **Öğrenci Numarası:** 250541107
- **Ders:** YMH219 Nesne Tabanlı Programlama
