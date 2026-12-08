using live_quiz.Features.Quiz;
using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

/// <summary>
/// Coktan secmeli soru is kurallari:
///  - Quiz var olmali
///  - 2-4 secenek, tam olarak 1 dogru
///  - SoruTuru her zaman CoktanSecmeli
///  - Sira = en buyuk sira + 1; secenek siralari 1, 2, 3, 4
/// </summary>
public class SoruServis(ISoruRepository repository, IQuizRepository quizRepository) : ISoruServis
{
    public const int EnAzSecenek = 2;
    public const int EnFazlaSecenek = 4;

    public async Task<SoruSonucu> EkleAsync(Guid quizId, SoruEkleDto dto)
    {
        if (!await quizRepository.VarMiAsync(quizId))
            return SoruSonucu.QuizYok();

        var secenekler = dto.Secenekler ?? [];
        if (secenekler.Count < EnAzSecenek || secenekler.Count > EnFazlaSecenek)
            return SoruSonucu.Hata($"Seçenek sayısı {EnAzSecenek}-{EnFazlaSecenek} arasında olmalıdır.");

        if (secenekler.Count(s => s.DogruMu) != 1)
            return SoruSonucu.Hata("Tam olarak bir doğru seçenek işaretlenmelidir.");

        var soru = new Soru
        {
            QuizId = quizId,
            SoruTuru = SoruTuru.CoktanSecmeli,
            Metin = dto.Metin.Trim(),
            Sira = await repository.EnBuyukSiraAsync(quizId) + 1,
            SureSaniye = dto.SureSaniye,
            Puan = dto.Puan,
            Secenekler = secenekler
                .Select((s, i) => new Secenek { Metin = s.Metin.Trim(), DogruMu = s.DogruMu, Sira = i + 1 })
                .ToList()
        };

        await repository.EkleAsync(soru);
        return SoruSonucu.Tamam(ToDto(soru));
    }

    public async Task<List<SoruDto>?> ListeleAsync(Guid quizId)
    {
        if (!await quizRepository.VarMiAsync(quizId))
            return null;

        var sorular = await repository.QuizeGoreListeleAsync(quizId);
        return sorular.OrderBy(s => s.Sira).Select(ToDto).ToList();
    }

    /// <summary>Entity -> DTO. QuizServis de detay ekraninda kullanir.</summary>
    public static SoruDto ToDto(Soru s) => new(
        s.Id,
        s.SoruTuru,
        s.Metin,
        s.Sira,
        s.SureSaniye,
        s.Puan,
        s.Secenekler.OrderBy(sc => sc.Sira)
            .Select(sc => new SecenekDto(sc.Id, sc.Metin, sc.Sira, sc.DogruMu))
            .ToList());
}
