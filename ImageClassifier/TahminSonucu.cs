using Microsoft.ML.Data;

namespace ImageClassifier;

// ML.NET modelinin ürettiği tahmin çıktısı
public class TahminSonucu
{
    // Modelin tahmin ettiği kategori adı
    [ColumnName("PredictedLabelValue")]
    public string TahminEdilenEtiket { get; set; } = string.Empty;

    // Her kategori için modelin ürettiği skor dizisi
    [ColumnName("Score")]
    public float[] Skorlar { get; set; } = Array.Empty<float>();
}
