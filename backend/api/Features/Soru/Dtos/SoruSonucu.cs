namespace live_quiz.Features.Soru.Dtos;

/// <summary>
/// Soru ekleme/guncelleme sonucu. Controller bunu HTTP cevabina cevirir:
/// Basarili -> 201/200, QuizBulunamadi (quiz veya soru yok) -> 404, diger hatalar -> 400.
/// </summary>
public record SoruSonucu(bool Basarili, string Mesaj, SoruDto? Soru = null, bool QuizBulunamadi = false)
{
    public static SoruSonucu Tamam(SoruDto soru, string mesaj = "Soru eklendi") => new(true, mesaj, soru);
    public static SoruSonucu Hata(string mesaj) => new(false, mesaj);
    public static SoruSonucu QuizYok() => new(false, "Quiz bulunamadı.", QuizBulunamadi: true);
    public static SoruSonucu SoruYok() => new(false, "Soru bulunamadı.", QuizBulunamadi: true);
}

/// <summary>Soru Deposu satiri.</summary>
public record SoruDeposuDto(Guid QuizId, string QuizBaslik, SoruDto Soru);

/// <summary>Soru Deposu'nda secilen sorular icin toplu islem</summary>
public class TopluSoruDto
{
    public Guid KullaniciId { get; set; }
    public List<Guid> SoruIdleri { get; set; } = [];
    /// <summary>Tasi: hedef klasor (bos = klasorsuz). Kopyala: kullanilmaz.</summary>
    public Guid? KlasorId { get; set; }
    /// <summary>Kopyala: hedef quiz</summary>
    public Guid? HedefQuizId { get; set; }
}

public record TopluSonuc(int Etkilenen, string Mesaj);

public class SoruKopyalaDto
{
    public Guid KaynakSoruId { get; set; }
}
