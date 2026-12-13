using live_quiz.Common;

namespace live_quiz.Features.Soru;

/// <summary>Bir quizin sorusu. Soru 1 -- N Secenek.</summary>
public class Soru : TemelEntity
{
    public Guid QuizId { get; set; }
    public SoruTuru SoruTuru { get; set; } = SoruTuru.CoktanSecmeli;

    /// <summary>Soru metni (ileride Markdown + gorsel token'lari icerebilecek).</summary>
    public string Metin { get; set; } = string.Empty;

    /// <summary>Quiz icindeki sira (1, 2, 3...). Istemciden alinmaz, servis atar.</summary>
    public int Sira { get; set; }

    public int SureSaniye { get; set; }
    public int Puan { get; set; }

    /// <summary>Klasik sorular icin AI rubrigi; bu hafta bos.</summary>
    public string? KlasikCevap { get; set; }

    public bool YapayZekaIleMi { get; set; }

    /// <summary>KaynakBelge tablosu sonraki haftalarda gelecek; simdilik FK yok.</summary>
    public Guid? KaynakBelgeId { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    /// <summary>Soru Deposu klasoru (bos = klasorsuz).</summary>
    public Guid? KlasorId { get; set; }

    public List<Secenek> Secenekler { get; set; } = [];
}
