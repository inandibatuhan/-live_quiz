using System.ComponentModel.DataAnnotations;
using live_quiz.Features.Oturum;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Canli.Dtos;

public class SunucuIslemDto
{
    public Guid KullaniciId { get; set; }

    /// <summary>Istemcinin gordugu durum; guncel degilse istek yok sayilir (cift tiklama / yaris).</summary>
    public OturumDurumu? BeklenenDurum { get; set; }
    public int? BeklenenSoruNo { get; set; }
}

public class CevapVerDto
{
    [Required] public string Anahtar { get; set; } = string.Empty;
    public Guid SecenekId { get; set; }
}

/// <summary>Secenek. DogruMu sadece sonuc asamasinda (veya sunucuya) doldurulur.</summary>
public record CanliSecenekDto(Guid Id, string Metin, int Sira, bool? DogruMu, int CevapSayisi);

public record CanliSoruDto(Guid Id, string Metin, int SoruNo, int ToplamSoru, int SureSaniye, int Puan,
    List<CanliSecenekDto> Secenekler);

public record SiralamaDto(int Sira, Guid KatilimciId, string TakmaAd, int Puan);

/// <summary>Sunucunun (quizi yoneten kisinin) ekrani.</summary>
public record SunucuGorunumu(
    Guid OturumId, string Kod, string QuizBaslik, OturumDurumu Durum, PuanlamaTuru PuanlamaTuru,
    IlerlemeTuru IlerlemeTuru, int ToplamSoru, CanliSoruDto? Soru, int KalanMs, int CevapVerenSayisi,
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
