using live_quiz.Common;

namespace live_quiz.Features.Oyun;

/// <summary>Bir katilimcinin bir oturum sorusuna verdigi cevap. Ayni soruya ikinci cevap verilemez.</summary>
public class OturumCevabi : TemelEntity
{
    public Guid OturumSorusuId { get; set; }
    public Guid OturumKatilimcisiId { get; set; }

    /// <summary>Coktan secmelide secilen sik. Sik sonradan silinirse bos kalir.</summary>
    public Guid? SecenekId { get; set; }

    /// <summary>Klasik (yazili) soru cevabi; 5. haftaya kadar bos.</summary>
    public string? KlasikCevapMetni { get; set; }

    /// <summary>Soru basladiktan kac milisaniye sonra cevaplandigi. Sunucuda hesaplanir.</summary>
    public int CevapSuresiMs { get; set; }

    public bool? DogruMu { get; set; }

    public DegerlendirmeDurumu DegerlendirmeDurumu { get; set; } = DegerlendirmeDurumu.Gerekmiyor;

    /// <summary>Yapay zeka degerlendirmesi; 5. haftaya kadar bos.</summary>
    public int? YapayZekaPuani { get; set; }
    public string? YapayZekaGeriBildirimi { get; set; }

    public int KazanilanPuan { get; set; }
}
