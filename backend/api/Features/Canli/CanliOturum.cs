using live_quiz.Common;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Canli;

/// <summary>Lobi -> Soru -> Sonuc -> Soru ... -> Bitti</summary>
public enum OturumDurumu
{
    Lobi,
    Soru,
    Sonuc,
    Bitti
}

/// <summary>Bir quizin canli oynatilmasi. Katilimcilar 6 haneli kod ile katilir.</summary>
public class CanliOturum : TemelEntity
{
    public Guid QuizId { get; set; }
    public Guid SunucuKullaniciId { get; set; }

    /// <summary>6 haneli katilim kodu (aktif oturumlar arasinda benzersiz).</summary>
    public string Kod { get; set; } = string.Empty;

    public OturumDurumu Durum { get; set; } = OturumDurumu.Lobi;
    public PuanlamaTuru PuanlamaTuru { get; set; }

    /// <summary>Aktif sorunun quizdeki sirasi (1'den baslar); lobide 0.</summary>
    public int AktifSoruNo { get; set; }
    public Guid? AktifSoruId { get; set; }
    public DateTime? SoruBaslangic { get; set; }
    public DateTime? BitisTarihi { get; set; }

    public List<Katilimci> Katilimcilar { get; set; } = [];
}

/// <summary>Oturuma kod ile katilan kisi (uye olmasi gerekmez).</summary>
public class Katilimci : TemelEntity
{
    public Guid OturumId { get; set; }
    public string TakmaAd { get; set; } = string.Empty;

    /// <summary>Tarayici yenilenince ayni katilimci olarak devam etmek icin gizli anahtar.</summary>
    public string Anahtar { get; set; } = string.Empty;

    public int ToplamPuan { get; set; }
    public List<KatilimciCevap> Cevaplar { get; set; } = [];
}

public class KatilimciCevap : TemelEntity
{
    public Guid KatilimciId { get; set; }
    public Guid SoruId { get; set; }
    public Guid SecenekId { get; set; }
    public bool DogruMu { get; set; }
    public int Puan { get; set; }
    public int SureMs { get; set; }
}
