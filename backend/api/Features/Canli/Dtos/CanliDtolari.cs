using System.ComponentModel.DataAnnotations;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Canli.Dtos;

public class OturumBaslatDto
{
    public Guid QuizId { get; set; }
    public Guid KullaniciId { get; set; }
}

public class SunucuIslemDto
{
    public Guid KullaniciId { get; set; }

    /// <summary>Istemcinin gordugu durum; guncel degilse istek yok sayilir (cift tiklama / yaris).</summary>
    public OturumDurumu? BeklenenDurum { get; set; }
    public int? BeklenenSoruNo { get; set; }
}

public class KatilDto
{
    [Required(ErrorMessage = "Oyun kodu zorunludur.")]
    [RegularExpression(@"^\s*\d{6}\s*$", ErrorMessage = "Oyun kodu 6 haneli olmalıdır.")]
    public string Kod { get; set; } = string.Empty;

    [Required(ErrorMessage = "Takma ad zorunludur.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Takma ad 2-20 karakter olmalıdır.")]
    public string TakmaAd { get; set; } = string.Empty;
}

public class CevapVerDto
{
    [Required] public string Anahtar { get; set; } = string.Empty;
    public Guid SecenekId { get; set; }
}

public record OturumBaslatSonucu(Guid OturumId, string Kod);
public record KatilSonucu(Guid OturumId, Guid KatilimciId, string Anahtar, string TakmaAd);

/// <summary>Secenek. DogruMu sadece sonuc asamasinda (veya sunucuya) doldurulur.</summary>
public record CanliSecenekDto(Guid Id, string Metin, int Sira, bool? DogruMu, int CevapSayisi);

public record CanliSoruDto(Guid Id, string Metin, int SoruNo, int ToplamSoru, int SureSaniye, int Puan,
    List<CanliSecenekDto> Secenekler);

public record SiralamaDto(int Sira, Guid KatilimciId, string TakmaAd, int Puan);

/// <summary>Sunucunun (quizi yoneten kisinin) ekrani.</summary>
public record SunucuGorunumu(
    Guid OturumId, string Kod, string QuizBaslik, OturumDurumu Durum, PuanlamaTuru PuanlamaTuru,
    int ToplamSoru, CanliSoruDto? Soru, int KalanMs, int CevapVerenSayisi,
    List<SiralamaDto> Siralama);

public record OyuncuCevabi(Guid SecenekId, bool DogruMu, int Puan);

/// <summary>Katilimcinin ekrani.</summary>
public record OyuncuGorunumu(
    Guid OturumId, string QuizBaslik, string TakmaAd, OturumDurumu Durum, PuanlamaTuru PuanlamaTuru,
    CanliSoruDto? Soru, int KalanMs, OyuncuCevabi? Cevabim, int ToplamPuan, int Sirasi, int KatilimciSayisi,
    List<SiralamaDto> Siralama);

/// <summary>Servis islem sonucu: Basarili degilse Kod ile HTTP durumu secilir.</summary>
public record CanliSonuc<T>(T? Veri, string? Hata = null, int HataKodu = 400)
{
    public bool Basarili => Hata == null;
    public static CanliSonuc<T> Tamam(T veri) => new(veri);
    public static CanliSonuc<T> Hatali(string mesaj, int kod = 400) => new(default, mesaj, kod);
}
