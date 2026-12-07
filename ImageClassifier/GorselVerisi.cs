namespace ImageClassifier;

// ML.NET modeline girdi olarak verilen görsel verisi
public class GorselVerisi
{
    // Görselin ham bayt verisi
    public byte[] Gorsel { get; set; } = Array.Empty<byte>();

    // Gerçek kategori etiketi (Kedi veya Köpek)
    public string Etiket { get; set; } = string.Empty;
}
