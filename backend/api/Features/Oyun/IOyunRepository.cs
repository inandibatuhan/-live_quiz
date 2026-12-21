namespace live_quiz.Features.Oyun;

/// <summary>
/// Oyunun veritabani islemleri. "Ekle" metotlari sadece ekler; hepsi en sonda
/// KaydetAsync ile TEK seferde yazilir (yarim kayit olusmaz).
/// </summary>
public interface IOyunRepository
{
    /// <summary>Quiz + Sorular + Secenekler + Katilimcilar dahil getirir.</summary>
    Task<Oturum.Oturum?> DetayliGetirAsync(Guid oturumId);

    Task OturumSorusuEkleAsync(OturumSorusu oturumSorusu);

    /// <summary>Henuz bitmemis (BitisZamani bos) soruyu; sorusu, siklari ve cevaplariyla getirir.</summary>
    Task<OturumSorusu?> AktifSoruyuGetirAsync(Guid oturumId);

    Task<bool> CevapVerdiMiAsync(Guid oturumSorusuId, Guid katilimciId);
    Task CevapEkleAsync(OturumCevabi cevap);

    /// <summary>Oturumda sorulan tum sorular (sirasiyla), siklari ve cevaplariyla.</summary>
    Task<List<OturumSorusu>> OturumSorulariniCevaplarlaGetirAsync(Guid oturumId);

    Task KaydetAsync();
}
