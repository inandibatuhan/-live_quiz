namespace live_quiz.Features.Soru.Dtos;

/// <summary>
/// Soru ekleme sonucu. Controller bunu HTTP cevabina cevirir:
/// Basarili -> 201, QuizBulunamadi -> 404, diger hatalar -> 400.
/// </summary>
public record SoruSonucu(bool Basarili, string Mesaj, SoruDto? Soru = null, bool QuizBulunamadi = false)
{
    public static SoruSonucu Tamam(SoruDto soru) => new(true, "Soru eklendi", soru);
    public static SoruSonucu Hata(string mesaj) => new(false, mesaj);
    public static SoruSonucu QuizYok() => new(false, "Quiz bulunamadı.", QuizBulunamadi: true);
}
