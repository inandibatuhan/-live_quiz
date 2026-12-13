using live_quiz.Features.Quiz.Dtos;

namespace live_quiz.Features.Quiz;

public interface IQuizServis
{
    /// <summary>Kullanici yoksa null doner.</summary>
    Task<QuizDto?> EkleAsync(QuizEkleDto dto);
    Task<List<QuizDto>> ListeleAsync(Guid kullaniciId);
    Task<QuizDetayDto?> DetayGetirAsync(Guid quizId);

    /// <summary>Baslik, aciklama, varsayilan puanlama ve sureyi gunceller. Quiz yoksa false.</summary>
    Task<bool> GuncelleAsync(Guid quizId, QuizGuncelleDto dto);

    /// <summary>Soft delete. Quiz yoksa false.</summary>
    Task<bool> SilAsync(Guid quizId);
}
