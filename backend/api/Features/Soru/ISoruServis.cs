using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

public interface ISoruServis
{
    Task<SoruSonucu> EkleAsync(Guid quizId, SoruEkleDto dto);

    /// <summary>Quiz yoksa null doner.</summary>
    Task<List<SoruDto>?> ListeleAsync(Guid quizId);
}
