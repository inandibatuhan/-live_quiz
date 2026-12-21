using live_quiz.Common;

namespace live_quiz.Features.Oyun;

/// <summary>
/// Oturumda sorulan bir soru. Host bir soruya gecince bir kayit acilir.
/// Oturum 1 -- N OturumSorusu, OturumSorusu 1 -- N OturumCevabi.
/// </summary>
public class OturumSorusu : TemelEntity
{
    public Guid OturumId { get; set; }

    public Guid SoruId { get; set; }
    public Soru.Soru? Soru { get; set; }

    /// <summary>Oturum icindeki sirasi (1, 2, 3...).</summary>
    public int Sira { get; set; }

    /// <summary>Sorudan kopyalanir: oyun sirasinda soru duzenlense bile bu oyunun puani degismez.</summary>
    public int Puan { get; set; }

    /// <summary>Sorudan kopyalanir.</summary>
    public int SureSaniye { get; set; }

    /// <summary>Sorunun ekrana geldigi an. Cevap suresi buna gore hesaplanir.</summary>
    public DateTime BaslamaZamani { get; set; }

    /// <summary>Host sonraki soruya gecince dolar; bos ise soru hala aktif.</summary>
    public DateTime? BitisZamani { get; set; }

    public List<OturumCevabi> Cevaplar { get; set; } = [];
}
