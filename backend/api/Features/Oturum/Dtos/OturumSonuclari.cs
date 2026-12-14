namespace live_quiz.Features.Oturum.Dtos;

/// <summary>Oturum acma sonucu: ya Oturum dolu ya da Hata. HataKodu HTTP durum kodudur.</summary>
public record OturumSonucu(OturumDto? Oturum, string? Hata = null, int HataKodu = 400)
{
    public bool Basarili => Hata == null;
    public static OturumSonucu Hatali(string mesaj, int kod = 400) => new(null, mesaj, kod);
}

/// <summary>Katilma sonucu: ya Katilim dolu ya da Hata.</summary>
public record KatilimSonucu(KatilimBilgisiDto? Katilim, string? Hata = null, int HataKodu = 400)
{
    public bool Basarili => Hata == null;
    public static KatilimSonucu Hatali(string mesaj, int kod = 400) => new(null, mesaj, kod);
}

/// <summary>Katilan kisiye donen bilgi. Anahtar sadece ona verilir (lobi listesinde gorunmez).</summary>
public record KatilimBilgisiDto(Guid OturumId, Guid KatilimciId, string TakmaAd, bool GeciciMi, string Anahtar);
