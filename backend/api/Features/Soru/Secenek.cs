using live_quiz.Common;

namespace live_quiz.Features.Soru;

/// <summary>Coktan secmeli sorunun bir secenegi.</summary>
public class Secenek : TemelEntity
{
    public Guid SoruId { get; set; }

    /// <summary>Semada nullable (sadece gorselli secenek olabilir); bu hafta zorunlu tutuluyor.</summary>
    public string? Metin { get; set; }

    /// <summary>Dosya tablosu sonraki haftalarda gelecek; simdilik FK yok.</summary>
    public Guid? GorselId { get; set; }

    public int Sira { get; set; }
    public bool DogruMu { get; set; }
}
