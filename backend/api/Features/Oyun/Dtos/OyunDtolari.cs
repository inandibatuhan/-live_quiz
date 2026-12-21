using System.Text.Json.Serialization;
using live_quiz.Features.Oturum;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oyun.Dtos;

// ---------------- Oyun durumu (GET /durum, baslat, sonraki-soru) ----------------

/// <summary>Ekranda gosterilen sik. DogruMu BILEREK yok: oyuncu dogru cevabi goremesin.</summary>
public record OyunSecenekDto(Guid Id, string Metin, int Sira);

/// <summary>
/// Aktif soru. KalanMs semada yok: telefonun saati bilgisayardan farkli olabilecegi icin
/// geri sayim, sunucunun hesapladigi kalan sureden baslatilir.
/// </summary>
public record AktifSoruDto(
    Guid OturumSorusuId,
    string Metin,
    int SureSaniye,
    int Puan,
    DateTime BaslamaZamani,
    int KalanMs,
    List<OyunSecenekDto> Secenekler);

/// <summary>Oturumun anlik durumu. Host ve oyuncu ekranlari bunu 2 saniyede bir sorgular.</summary>
public record OyunDurumDto(
    Guid OturumId,
    string QuizBasligi,
    OturumDurumu Durum,
    IlerlemeTuru IlerlemeTuru,
    PuanlamaTuru PuanlamaTuru,
    int AktifSoruSirasi,
    int ToplamSoruSayisi,
    AktifSoruDto? AktifSoru,
    int CevapVerenSayisi,
    int ToplamKatilimciSayisi);

// ---------------- Cevaplama (POST /cevapla) ----------------

public class CevapGonderDto
{
    public Guid OturumKatilimcisiId { get; set; }
    public Guid SecenekId { get; set; }
}

public record CevapSonucDto(bool Basarili, string Mesaj, bool? DogruMu = null, int KazanilanPuan = 0, int ToplamPuan = 0)
{
    /// <summary>Basarisizsa controller'in donecegi HTTP kodu (400 / 404 / 409). JSON'a yazilmaz.</summary>
    [JsonIgnore]
    public int HataKodu { get; init; } = 400;

    public static CevapSonucDto Hatali(string mesaj, int hataKodu = 400) => new(false, mesaj) { HataKodu = hataKodu };
}

// ---------------- Sonuclar (GET /sonuclar) ----------------

public record SiralamaItemDto(int Sira, Guid KatilimciId, string TakmaAd, int ToplamPuan, int DogruSayisi);

public record SecenekIstatistikDto(Guid SecenekId, string Metin, bool DogruMu, int SecilmeSayisi, int Yuzde);

public record SoruIstatistikDto(
    int SoruSirasi,
    string Metin,
    int ToplamCevap,
    int DogruSayisi,
    int DogruOraniYuzde,
    List<SecenekIstatistikDto> SecenekDagilimi);

public record OturumSonucDto(
    string QuizBasligi,
    OturumDurumu Durum,
    List<SiralamaItemDto> Siralama,
    List<SoruIstatistikDto> SoruIstatistikleri);
